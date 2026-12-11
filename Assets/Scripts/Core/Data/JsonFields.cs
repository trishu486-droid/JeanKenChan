using System;
using System.Collections.Generic;
using JeanKenChan.Core.Data.Json;

namespace JeanKenChan.Core.Data
{
    /// <summary>
    /// JSON から値を取り出すときの定型処理。
    /// データ不備は必ず <see cref="DataLoadException"/> にして、どのファイルのどのキーかを示す。
    /// </summary>
    public static class JsonFields
    {
        public static JsonValue RequiredMember(JsonValue owner, string name, string path)
        {
            var value = Require(owner, path)[name];
            if (value == null || value.IsNull)
            {
                throw new DataLoadException("必須の項目 \"" + name + "\" がありません。", path);
            }

            return value;
        }

        public static string RequiredString(JsonValue owner, string name, string path)
        {
            var value = RequiredMember(owner, name, path);
            if (value.Kind != JsonKind.String || value.AsString.Length == 0)
            {
                throw new DataLoadException("\"" + name + "\" は空でない文字列にしてください。", path);
            }

            return value.AsString;
        }

        public static string OptionalString(JsonValue owner, string name, string path, string fallback = null)
        {
            var value = Require(owner, path)[name];
            if (value == null || value.IsNull)
            {
                return fallback;
            }

            if (value.Kind != JsonKind.String)
            {
                throw new DataLoadException("\"" + name + "\" は文字列にしてください。", path);
            }

            return value.AsString;
        }

        public static int RequiredInt(JsonValue owner, string name, string path)
        {
            var value = RequiredMember(owner, name, path);
            if (value.Kind != JsonKind.Number)
            {
                throw new DataLoadException("\"" + name + "\" は数値にしてください。", path);
            }

            return value.AsInt;
        }

        public static int OptionalInt(JsonValue owner, string name, string path, int fallback = 0)
        {
            var value = Require(owner, path)[name];
            if (value == null || value.IsNull)
            {
                return fallback;
            }

            if (value.Kind != JsonKind.Number)
            {
                throw new DataLoadException("\"" + name + "\" は数値にしてください。", path);
            }

            return value.AsInt;
        }

        public static int? OptionalNullableInt(JsonValue owner, string name, string path)
        {
            var value = Require(owner, path)[name];
            if (value == null || value.IsNull)
            {
                return null;
            }

            if (value.Kind != JsonKind.Number)
            {
                throw new DataLoadException("\"" + name + "\" は数値か null にしてください。", path);
            }

            return value.AsInt;
        }

        public static bool OptionalBool(JsonValue owner, string name, string path, bool fallback = false)
        {
            var value = Require(owner, path)[name];
            if (value == null || value.IsNull)
            {
                return fallback;
            }

            if (value.Kind != JsonKind.Bool)
            {
                throw new DataLoadException("\"" + name + "\" は true / false にしてください。", path);
            }

            return value.AsBool;
        }

        /// <summary>文字列の配列。キーが無ければ空配列。</summary>
        public static IReadOnlyList<string> StringList(JsonValue owner, string name, string path)
        {
            var value = Require(owner, path)[name];
            if (value == null || value.IsNull)
            {
                return Array.Empty<string>();
            }

            if (value.Kind != JsonKind.Array)
            {
                throw new DataLoadException("\"" + name + "\" は文字列の配列にしてください。", path);
            }

            var list = new List<string>(value.Count);
            foreach (var item in value.Items)
            {
                if (item.Kind != JsonKind.String)
                {
                    throw new DataLoadException("\"" + name + "\" の要素は文字列にしてください。", path);
                }

                list.Add(item.AsString);
            }

            return list;
        }

        /// <summary>「キー → 文字列」のオブジェクト。キーが無ければ空。</summary>
        public static IReadOnlyDictionary<string, string> StringMap(JsonValue owner, string name, string path)
        {
            var value = Require(owner, path)[name];
            var map = new Dictionary<string, string>(StringComparer.Ordinal);
            if (value == null || value.IsNull)
            {
                return map;
            }

            if (value.Kind != JsonKind.Object)
            {
                throw new DataLoadException("\"" + name + "\" は「キー: 文字列」の形にしてください。", path);
            }

            foreach (var pair in value.Members)
            {
                if (pair.Value.Kind != JsonKind.String)
                {
                    throw new DataLoadException(
                        "\"" + name + "\" の \"" + pair.Key + "\" は文字列にしてください。", path);
                }

                map[pair.Key] = pair.Value.AsString;
            }

            return map;
        }

        /// <summary>「キー → 整数」のオブジェクト。キーが無ければ空。</summary>
        public static IReadOnlyDictionary<string, int> IntMap(JsonValue owner, string name, string path)
        {
            var value = Require(owner, path)[name];
            var map = new Dictionary<string, int>(StringComparer.Ordinal);
            if (value == null || value.IsNull)
            {
                return map;
            }

            if (value.Kind != JsonKind.Object)
            {
                throw new DataLoadException("\"" + name + "\" は「キー: 数値」の形にしてください。", path);
            }

            foreach (var pair in value.Members)
            {
                if (pair.Value.Kind != JsonKind.Number)
                {
                    throw new DataLoadException(
                        "\"" + name + "\" の \"" + pair.Key + "\" は数値にしてください。", path);
                }

                map[pair.Key] = pair.Value.AsInt;
            }

            return map;
        }

        public static IReadOnlyList<JsonValue> ArrayMembers(JsonValue owner, string name, string path)
        {
            var value = Require(owner, path)[name];
            if (value == null || value.IsNull)
            {
                return Array.Empty<JsonValue>();
            }

            if (value.Kind != JsonKind.Array)
            {
                throw new DataLoadException("\"" + name + "\" は配列にしてください。", path);
            }

            return value.Items;
        }

        public static JsonValue ObjectMember(JsonValue owner, string name, string path)
        {
            var value = Require(owner, path)[name];
            if (value == null || value.IsNull)
            {
                return null;
            }

            if (value.Kind != JsonKind.Object)
            {
                throw new DataLoadException("\"" + name + "\" はオブジェクトにしてください。", path);
            }

            return value;
        }

        private static JsonValue Require(JsonValue owner, string path)
        {
            if (owner == null || owner.Kind != JsonKind.Object)
            {
                throw new DataLoadException("オブジェクトが必要です。", path);
            }

            return owner;
        }
    }
}
