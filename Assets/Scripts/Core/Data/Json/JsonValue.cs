using System;
using System.Collections.Generic;
using System.Globalization;

namespace JeanKenChan.Core.Data.Json
{
    public enum JsonKind
    {
        Null = 0,
        Bool = 1,
        Number = 2,
        String = 3,
        Array = 4,
        Object = 5,
    }

    /// <summary>
    /// JSON の値。外部ライブラリを増やさずに Unity とテストの両方で同じ挙動にするため、
    /// 自前の最小構成で持つ。
    /// </summary>
    public sealed class JsonValue
    {
        private static readonly IReadOnlyList<JsonValue> EmptyArray = Array.Empty<JsonValue>();
        private static readonly IReadOnlyDictionary<string, JsonValue> EmptyObject =
            new Dictionary<string, JsonValue>();

        private readonly bool _bool;
        private readonly double _number;
        private readonly string _string;
        private readonly List<JsonValue> _array;
        private readonly Dictionary<string, JsonValue> _object;

        public static readonly JsonValue Null = new JsonValue();

        private JsonValue()
        {
            Kind = JsonKind.Null;
        }

        private JsonValue(bool value)
        {
            Kind = JsonKind.Bool;
            _bool = value;
        }

        private JsonValue(double value)
        {
            Kind = JsonKind.Number;
            _number = value;
        }

        private JsonValue(string value)
        {
            Kind = JsonKind.String;
            _string = value;
        }

        private JsonValue(List<JsonValue> value)
        {
            Kind = JsonKind.Array;
            _array = value;
        }

        private JsonValue(Dictionary<string, JsonValue> value)
        {
            Kind = JsonKind.Object;
            _object = value;
        }

        public JsonKind Kind { get; }

        public bool IsNull => Kind == JsonKind.Null;

        public static JsonValue FromBool(bool value)
        {
            return new JsonValue(value);
        }

        public static JsonValue FromNumber(double value)
        {
            return new JsonValue(value);
        }

        public static JsonValue FromString(string value)
        {
            return value == null ? Null : new JsonValue(value);
        }

        public static JsonValue NewArray(List<JsonValue> items)
        {
            return new JsonValue(items ?? new List<JsonValue>());
        }

        public static JsonValue NewObject(Dictionary<string, JsonValue> members)
        {
            return new JsonValue(members ?? new Dictionary<string, JsonValue>(StringComparer.Ordinal));
        }

        public bool AsBool => Kind == JsonKind.Bool
            ? _bool
            : throw new InvalidOperationException("真偽値ではありません: " + Kind);

        public double AsNumber => Kind == JsonKind.Number
            ? _number
            : throw new InvalidOperationException("数値ではありません: " + Kind);

        public int AsInt => (int)Math.Round(AsNumber, MidpointRounding.AwayFromZero);

        public string AsString => Kind == JsonKind.String
            ? _string
            : throw new InvalidOperationException("文字列ではありません: " + Kind);

        public IReadOnlyList<JsonValue> Items => Kind == JsonKind.Array ? _array : EmptyArray;

        public IReadOnlyDictionary<string, JsonValue> Members => Kind == JsonKind.Object ? _object : EmptyObject;

        /// <summary>要素数。配列・オブジェクト以外は 0。</summary>
        public int Count => Kind == JsonKind.Array ? _array.Count : Kind == JsonKind.Object ? _object.Count : 0;

        /// <summary>メンバーを取り出す。無ければ null（JsonValue.Null ではなく参照の null）。</summary>
        public JsonValue this[string name] =>
            Kind == JsonKind.Object && _object.TryGetValue(name, out var value) ? value : null;

        public JsonValue this[int index] => Items[index];

        public bool TryGet(string name, out JsonValue value)
        {
            value = this[name];
            return value != null;
        }

        public override string ToString()
        {
            switch (Kind)
            {
                case JsonKind.Null:
                    return "null";
                case JsonKind.Bool:
                    return _bool ? "true" : "false";
                case JsonKind.Number:
                    return _number.ToString(CultureInfo.InvariantCulture);
                case JsonKind.String:
                    return _string;
                default:
                    return JsonWriter.Write(this);
            }
        }
    }
}
