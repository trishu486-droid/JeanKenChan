using JeanKenChan.Core.Text;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>句読点などが行の頭に来ないようにする（2026-12-08）。句読点のあと1〜2字だけで改行しない（2026-12-09）。</summary>
    public class KinsokuTests
    {
        [Test]
        public void 句読点は前の字とつなぐ()
        {
            Assert.That(Kinsoku.Apply("今日はジムだ。"), Is.EqualTo("今日はジム<nobr>だ。</nobr>"));
            Assert.That(Kinsoku.Apply("あい。"), Is.EqualTo("あ<nobr>い。</nobr>"));
        }

        [Test]
        public void 句読点のあとの3字は切らずに次の行へ送る()
        {
            // 「よし、行\nくぞ」にならず、「よし、\n行くぞ」になる
            Assert.That(Kinsoku.Apply("よし、行くぞ。"), Is.EqualTo("よ<nobr>し、</nobr><nobr>行くぞ。</nobr>"));
            Assert.That(Kinsoku.Apply("今日は、ジムに行って鍛える。"),
                Is.EqualTo("今日<nobr>は、</nobr><nobr>ジムに</nobr><nobr>行っ</nobr>て鍛え<nobr>る。</nobr>"));
        }

        [Test]
        public void 句読点のあとのまとまりは次の句読点を越えない()
        {
            Assert.That(Kinsoku.Apply("あ、い、う"), Is.EqualTo("<nobr>あ、</nobr><nobr>い、</nobr>う"));
            Assert.That(Kinsoku.Apply("「はい」と言った"), Is.EqualTo("<nobr>「は</nobr><nobr>い」</nobr><nobr>と言っ</nobr>た"));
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
        public void 色などのタグは字に数えずに残す()
        {
            Assert.That(Kinsoku.Apply("<b>太字</b>。"), Is.EqualTo("<b>太<nobr>字</b>。</nobr>"));
            Assert.That(Kinsoku.Apply("<color=#f00>赤</color>、よし"), Is.EqualTo("<nobr><color=#f00>赤</color>、</nobr><nobr>よし</nobr>"));
        }

        [Test]
        public void もう通した文と空の文はそのまま()
        {
            var once = Kinsoku.Apply("よし、行くぞ。");
            Assert.That(Kinsoku.Apply(once), Is.EqualTo(once));
            Assert.That(Kinsoku.Apply(string.Empty), Is.EqualTo(string.Empty));
            Assert.That(Kinsoku.Apply(null), Is.Null);
        }

        [Test]
        public void 改行はそのまま残す()
        {
            Assert.That(Kinsoku.Apply("あ。\nい"), Is.EqualTo("<nobr>あ。</nobr>\nい"));
            Assert.That(Kinsoku.Apply("\nあ\n"), Is.EqualTo("\nあ\n"));
        }

        [Test]
        public void 絵文字などの2つで1字の文字はこわさない()
        {
            Assert.That(Kinsoku.Apply("😀。"), Is.EqualTo("<nobr>😀。</nobr>"));
        }
    }
}
