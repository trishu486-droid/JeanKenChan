using JeanKenChan.Core.Text;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>句読点などが行の頭に来ないようにする（2026-12-08）。</summary>
    public class KinsokuTests
    {
        [Test]
        public void 句読点は前の字とつなぐ()
        {
            Assert.That(Kinsoku.Apply("よし、行くぞ。"), Is.EqualTo("よ<nobr>し、</nobr>行く<nobr>ぞ。</nobr>"));
        }

        [Test]
        public void 三点リーダーや小さい字や閉じかっこも前の字とつなぐ()
        {
            Assert.That(Kinsoku.Apply("あ……っ」"), Is.EqualTo("<nobr>あ……っ」</nobr>"));
            Assert.That(Kinsoku.Apply("ちょっと"), Is.EqualTo("<nobr>ちょっ</nobr>と"));
        }

        [Test]
        public void 開きかっこは次の字とつなぐ()
        {
            Assert.That(Kinsoku.Apply("名前は「おかわり」。"), Is.EqualTo("名前は<nobr>「お</nobr>かわ<nobr>り」。</nobr>"));
        }

        [Test]
        public void タグのある文と空の文はそのまま()
        {
            Assert.That(Kinsoku.Apply("<b>太字</b>。"), Is.EqualTo("<b>太字</b>。"));
            Assert.That(Kinsoku.Apply(string.Empty), Is.EqualTo(string.Empty));
            Assert.That(Kinsoku.Apply(null), Is.Null);
        }

        [Test]
        public void 改行はそのまま残す()
        {
            Assert.That(Kinsoku.Apply("あ。\nい"), Is.EqualTo("<nobr>あ。</nobr>\nい"));
        }
    }
}
