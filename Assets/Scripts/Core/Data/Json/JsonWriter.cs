using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace JeanKenChan.Core.Data.Json
{
    /// <summary><see cref="JsonValue"/> を JSON テキストにする。セーブデータの書き出しに使う。</summary>
    public static class JsonWriter
    {
        public static string Write(JsonValue value, bool indent = false)
        {
            var builder = new StringBuilder();
            WriteValue(builder, value ?? JsonValue.Null, indent, 0);
            return builder.ToString();
        }

        private static void WriteValue(StringBuilder builder, JsonValue value, bool indent, int depth)
        {
            switch (value.Kind)
            {
                case JsonKind.Null:
                    builder.Append("null");
                    break;
                case JsonKind.Bool:
                    builder.Append(value.AsBool ? "true" : "false");
                    break;
                case JsonKind.Number:
                    WriteNumber(builder, value.AsNumber);
                    break;
                case JsonKind.String:
                    WriteString(builder, value.AsString);
                    break;
                case JsonKind.Array:
                    WriteArray(builder, value, indent, depth);
                    break;
                case JsonKind.Object:
                    WriteObject(builder, value, indent, depth);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(value), value.Kind, "未知の種類です。");
            }
        }

        private static void WriteNumber(StringBuilder builder, double number)
        {
            if (Math.Abs(number % 1) < double.Epsilon && Math.Abs(number) < 1e15)
            {
                builder.Append(((long)number).ToString(CultureInfo.InvariantCulture));
                return;
            }

            builder.Append(number.ToString("R", CultureInfo.InvariantCulture));
        }

        private static void WriteString(StringBuilder builder, string text)
        {
            builder.Append('"');
            foreach (var c in text)
            {
                switch (c)
                {
                    case '"':
                        builder.Append("\\\"");
                        break;
                    case '\\':
                        builder.Append("\\\\");
                        break;
                    case '\b':
                        builder.Append("\\b");
                        break;
                    case '\f':
                        builder.Append("\\f");
                        break;
                    case '\n':
                        builder.Append("\\n");
                        break;
                    case '\r':
                        builder.Append("\\r");
                        break;
                    case '\t':
                        builder.Append("\\t");
                        break;
                    default:
                        if (c < ' ')
                        {
                            builder.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            builder.Append(c);
                        }

                        break;
                }
            }

            builder.Append('"');
        }

        private static void WriteArray(StringBuilder builder, JsonValue value, bool indent, int depth)
        {
            if (value.Count == 0)
            {
                builder.Append("[]");
                return;
            }

            builder.Append('[');
            var first = true;
            foreach (var item in value.Items)
            {
                if (!first)
                {
                    builder.Append(',');
                }

                first = false;
                NewLine(builder, indent, depth + 1);
                WriteValue(builder, item, indent, depth + 1);
            }

            NewLine(builder, indent, depth);
            builder.Append(']');
        }

        private static void WriteObject(StringBuilder builder, JsonValue value, bool indent, int depth)
        {
            if (value.Count == 0)
            {
                builder.Append("{}");
                return;
            }

            builder.Append('{');
            var first = true;
            foreach (var pair in Ordered(value.Members))
            {
                if (!first)
                {
                    builder.Append(',');
                }

                first = false;
                NewLine(builder, indent, depth + 1);
                WriteString(builder, pair.Key);
                builder.Append(':');
                if (indent)
                {
                    builder.Append(' ');
                }

                WriteValue(builder, pair.Value, indent, depth + 1);
            }

            NewLine(builder, indent, depth);
            builder.Append('}');
        }

        /// <summary>セーブデータの差分を読みやすくするため、キー順を安定させる。</summary>
        private static List<KeyValuePair<string, JsonValue>> Ordered(IReadOnlyDictionary<string, JsonValue> members)
        {
            var list = new List<KeyValuePair<string, JsonValue>>(members.Count);
            foreach (var pair in members)
            {
                list.Add(pair);
            }

            list.Sort((a, b) => string.CompareOrdinal(a.Key, b.Key));
            return list;
        }

        private static void NewLine(StringBuilder builder, bool indent, int depth)
        {
            if (!indent)
            {
                return;
            }

            builder.Append('\n');
            builder.Append(' ', depth * 2);
        }
    }
}
