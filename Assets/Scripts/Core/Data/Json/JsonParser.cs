using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace JeanKenChan.Core.Data.Json
{
    /// <summary>JSON テキストを <see cref="JsonValue"/> に変換する。</summary>
    public sealed class JsonParser
    {
        private readonly string _text;
        private readonly string _source;
        private int _position;
        private int _line = 1;
        private int _lineStart;

        private JsonParser(string text, string source)
        {
            _text = text ?? throw new ArgumentNullException(nameof(text));
            _source = source;
        }

        /// <summary>解析する。<paramref name="source"/> はエラーメッセージに出すファイル名。</summary>
        public static JsonValue Parse(string text, string source = null)
        {
            var parser = new JsonParser(text, source);
            parser.SkipWhitespace();
            var value = parser.ParseValue();
            parser.SkipWhitespace();
            if (!parser.IsAtEnd)
            {
                throw parser.Error("余分な文字があります。");
            }

            return value;
        }

        private bool IsAtEnd => _position >= _text.Length;

        private char Current => _text[_position];

        private JsonValue ParseValue()
        {
            if (IsAtEnd)
            {
                throw Error("値がありません。");
            }

            switch (Current)
            {
                case '{':
                    return ParseObject();
                case '[':
                    return ParseArray();
                case '"':
                    return JsonValue.FromString(ParseString());
                case 't':
                    Expect("true");
                    return JsonValue.FromBool(true);
                case 'f':
                    Expect("false");
                    return JsonValue.FromBool(false);
                case 'n':
                    Expect("null");
                    return JsonValue.Null;
                default:
                    return ParseNumber();
            }
        }

        private JsonValue ParseObject()
        {
            Advance(); // '{'
            var members = new Dictionary<string, JsonValue>(StringComparer.Ordinal);
            SkipWhitespace();
            if (!IsAtEnd && Current == '}')
            {
                Advance();
                return JsonValue.NewObject(members);
            }

            while (true)
            {
                SkipWhitespace();
                if (IsAtEnd || Current != '"')
                {
                    throw Error("キーは文字列で書いてください。");
                }

                var key = ParseString();
                SkipWhitespace();
                if (IsAtEnd || Current != ':')
                {
                    throw Error("キーのあとに ':' がありません。");
                }

                Advance();
                SkipWhitespace();
                members[key] = ParseValue();
                SkipWhitespace();
                if (IsAtEnd)
                {
                    throw Error("'}' で閉じられていません。");
                }

                if (Current == ',')
                {
                    Advance();
                    continue;
                }

                if (Current == '}')
                {
                    Advance();
                    return JsonValue.NewObject(members);
                }

                throw Error("',' または '}' が必要です。");
            }
        }

        private JsonValue ParseArray()
        {
            Advance(); // '['
            var items = new List<JsonValue>();
            SkipWhitespace();
            if (!IsAtEnd && Current == ']')
            {
                Advance();
                return JsonValue.NewArray(items);
            }

            while (true)
            {
                SkipWhitespace();
                items.Add(ParseValue());
                SkipWhitespace();
                if (IsAtEnd)
                {
                    throw Error("']' で閉じられていません。");
                }

                if (Current == ',')
                {
                    Advance();
                    continue;
                }

                if (Current == ']')
                {
                    Advance();
                    return JsonValue.NewArray(items);
                }

                throw Error("',' または ']' が必要です。");
            }
        }

        private string ParseString()
        {
            Advance(); // '"'
            var builder = new StringBuilder();
            while (true)
            {
                if (IsAtEnd)
                {
                    throw Error("文字列が閉じられていません。");
                }

                var c = Current;
                Advance();
                if (c == '"')
                {
                    return builder.ToString();
                }

                if (c != '\\')
                {
                    builder.Append(c);
                    continue;
                }

                if (IsAtEnd)
                {
                    throw Error("エスケープが途中で終わっています。");
                }

                var escape = Current;
                Advance();
                switch (escape)
                {
                    case '"':
                        builder.Append('"');
                        break;
                    case '\\':
                        builder.Append('\\');
                        break;
                    case '/':
                        builder.Append('/');
                        break;
                    case 'b':
                        builder.Append('\b');
                        break;
                    case 'f':
                        builder.Append('\f');
                        break;
                    case 'n':
                        builder.Append('\n');
                        break;
                    case 'r':
                        builder.Append('\r');
                        break;
                    case 't':
                        builder.Append('\t');
                        break;
                    case 'u':
                        builder.Append(ParseUnicodeEscape());
                        break;
                    default:
                        throw Error("使えないエスケープです: \\" + escape);
                }
            }
        }

        private char ParseUnicodeEscape()
        {
            if (_position + 4 > _text.Length)
            {
                throw Error("\\u のあとに4桁の16進数が必要です。");
            }

            var hex = _text.Substring(_position, 4);
            if (!ushort.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var code))
            {
                throw Error("\\u のあとが16進数ではありません: " + hex);
            }

            for (var i = 0; i < 4; i++)
            {
                Advance();
            }

            return (char)code;
        }

        private JsonValue ParseNumber()
        {
            var start = _position;
            if (!IsAtEnd && (Current == '-' || Current == '+'))
            {
                Advance();
            }

            while (!IsAtEnd && (char.IsDigit(Current) || Current == '.' || Current == 'e' || Current == 'E' ||
                                Current == '-' || Current == '+'))
            {
                Advance();
            }

            var literal = _text.Substring(start, _position - start);
            if (!double.TryParse(literal, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
            {
                throw Error("数値として読めません: " + literal);
            }

            return JsonValue.FromNumber(number);
        }

        private void Expect(string literal)
        {
            if (_position + literal.Length > _text.Length ||
                string.CompareOrdinal(_text, _position, literal, 0, literal.Length) != 0)
            {
                throw Error("'" + literal + "' が必要です。");
            }

            for (var i = 0; i < literal.Length; i++)
            {
                Advance();
            }
        }

        private void SkipWhitespace()
        {
            while (!IsAtEnd)
            {
                var c = Current;
                if (c == ' ' || c == '\t' || c == '\r' || c == '\n' || c == '﻿')
                {
                    Advance();
                    continue;
                }

                return;
            }
        }

        private void Advance()
        {
            if (IsAtEnd)
            {
                return;
            }

            if (_text[_position] == '\n')
            {
                _line++;
                _lineStart = _position + 1;
            }

            _position++;
        }

        private JsonParseException Error(string message)
        {
            return new JsonParseException(message, _source, _line, _position - _lineStart + 1);
        }
    }
}
