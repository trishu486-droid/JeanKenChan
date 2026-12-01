using JeanKenChan.Core.Data.Json;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class JsonTests
    {
        [Test]
        public void 入れ子のオブジェクトと配列を読める()
        {
            var json = JsonParser.Parse("{\"a\":1,\"b\":[1,2,{\"c\":true}],\"d\":null}");

            Assert.That(json.Kind, Is.EqualTo(JsonKind.Object));
            Assert.That(json["a"].AsInt, Is.EqualTo(1));
            Assert.That(json["b"].Count, Is.EqualTo(3));
            Assert.That(json["b"][2]["c"].AsBool, Is.True);
            Assert.That(json["d"].IsNull, Is.True);
            Assert.That(json["missing"], Is.Null);
        }

        [Test]
        public void 文字列のエスケープを読める()
        {
            var json = JsonParser.Parse("{\"s\":\"a\\\"b\\\\c\\nd\\u3042\"}");

            Assert.That(json["s"].AsString, Is.EqualTo("a\"b\\c\ndあ"));
        }

        [Test]
        public void 日本語と小数と負の数を読める()
        {
            var json = JsonParser.Parse("{\"名前\":\"主人公\",\"x\":-1.5,\"y\":2e3}");

            Assert.That(json["名前"].AsString, Is.EqualTo("主人公"));
            Assert.That(json["x"].AsNumber, Is.EqualTo(-1.5));
            Assert.That(json["y"].AsInt, Is.EqualTo(2000));
        }

        [Test]
        public void 空の配列とオブジェクトを読める()
        {
            Assert.That(JsonParser.Parse("[]").Count, Is.EqualTo(0));
            Assert.That(JsonParser.Parse("{}").Count, Is.EqualTo(0));
        }

        [TestCase("{\"a\":}")]
        [TestCase("{\"a\" 1}")]
        [TestCase("[1,2")]
        [TestCase("{\"a\":\"abc}")]
        [TestCase("{a:1}")]
        [TestCase("{} extra")]
        public void 壊れたJSONは行番号つきの例外になる(string text)
        {
            var exception = Assert.Throws<JsonParseException>(() => JsonParser.Parse(text, "test.json"));

            Assert.That(exception.Message, Does.Contain("test.json"));
            Assert.That(exception.Message, Does.Contain("行"));
        }

        [Test]
        public void エラーには行番号が入る()
        {
            var exception = Assert.Throws<JsonParseException>(
                () => JsonParser.Parse("{\n  \"a\": 1,\n  \"b\": }\n}", "test.json"));

            Assert.That(exception.Line, Is.EqualTo(3));
        }

        [Test]
        public void 書き出して読み直すと同じ内容になる()
        {
            const string source = "{\"a\":1,\"b\":[true,null,\"x\\n\"],\"c\":{\"d\":-2}}";
            var parsed = JsonParser.Parse(source);

            var written = JsonWriter.Write(parsed);
            var reparsed = JsonParser.Parse(written);

            Assert.That(reparsed["a"].AsInt, Is.EqualTo(1));
            Assert.That(reparsed["b"][2].AsString, Is.EqualTo("x\n"));
            Assert.That(reparsed["c"]["d"].AsInt, Is.EqualTo(-2));
            Assert.That(JsonWriter.Write(reparsed), Is.EqualTo(written));
        }

        [Test]
        public void 整数は小数点なしで書き出す()
        {
            var value = JsonValue.NewObject(new System.Collections.Generic.Dictionary<string, JsonValue>
            {
                { "n", JsonValue.FromNumber(42) },
            });

            Assert.That(JsonWriter.Write(value), Is.EqualTo("{\"n\":42}"));
        }
    }
}
