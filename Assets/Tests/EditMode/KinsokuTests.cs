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

        private static string Plain(string s) => s.Replace("<nobr>", "").Replace("</nobr>", "");

        [Test]
        public void 行数が変わらないなら句読点で改行する()
        {
            // 20字の幅。上から詰めると「グー・チョキ・パー」の途中で切れるが、「。」のところで切っても2行のまま
            var text = "ジャケッチには、入れとけるんだ。グー・チョキ・パー、手ごとにな。";
            var result = Kinsoku.Apply(text, 20.3);
            Assert.That(Plain(result), Is.EqualTo("ジャケッチには、入れとけるんだ。\nグー・チョキ・パー、手ごとにな。"));
        }

        [Test]
        public void 句読点で切ると行数が増えるときは今のままにする()
        {
            // 幅15字だと「。」で切ると3行になってしまう（上から詰めれば2行）。「。」では切らない
            var text = "ジャケッチには、入れとけるんだ。グー・チョキ・パー、手ごとにな。";
            var result = Kinsoku.Apply(text, 15.3);
            Assert.That(Plain(result), Does.Not.Contain("。\n"));
            Assert.That(Plain(result).Split('\n').Length, Is.LessThanOrEqualTo(3));
            // 幅に入る1行の文は何も変えない
            Assert.That(Kinsoku.Apply("よし、行くぞ。", 30), Is.EqualTo(Kinsoku.Apply("よし、行くぞ。")));
        }

        [Test]
        public void 句読点で切れる数が増えないなら何も足さない()
        {
            // 句読点がひとつもない文は、折り返しにまかせる
            var text = "あいうえおかきくけこさしすせそたちつてとなにぬねのはひふへほまみむめも";
            Assert.That(Plain(Kinsoku.Apply(text, 20.3)), Does.Not.Contain("\n"));
        }

        [Test]
        public void 色タグは字に数えず改行をまたいでも残る()
        {
            var text = "<color=#f00>ジャケッチには、入れとけるんだ。</color>グー・チョキ・パー、手ごとにな。";
            var result = Kinsoku.Apply(text, 20.3);
            Assert.That(Plain(result), Is.EqualTo("<color=#f00>ジャケッチには、入れとけるんだ。</color>\nグー・チョキ・パー、手ごとにな。"));
        }

        [Test]
        public void 字の幅を測る関数を渡せる()
        {
            var text = "ジャケッチには、入れとけるんだ。グー・チョキ・パー、手ごとにな。";
            // 1字10pxで、幅200px
            var result = Kinsoku.Apply(text, 200.3 + 0.0, s => s.Length * 10.0);
            Assert.That(Plain(result), Is.EqualTo("ジャケッチには、入れとけるんだ。\nグー・チョキ・パー、手ごとにな。"));
        }

        [Test]
        public void 文の終わりで切れるなら読点より文の終わりで切る()
        {
            // 37字の幅。上から詰めると「メモリも、」で切れるが、「。」で切っても2行のまま
            var text = "で、手は鍛えると経験値が貯まる。レベルが上がれば、攻撃も、メモリも、会心も、HP も伸びる。";
            Assert.That(Plain(Kinsoku.Apply(text, 37.35)), Is.EqualTo("で、手は鍛えると経験値が貯まる。\nレベルが上がれば、攻撃も、メモリも、会心も、HP も伸びる。"));
            var list = "ベンチプレスはグー、サンドバッグはチョキ、スパーリングはパー。ほかの手も、ちょっとは上がる。ランニングは、どの手にも満遍なく入る。";
            Assert.That(Plain(Kinsoku.Apply(list, 37.35)), Is.EqualTo("ベンチプレスはグー、サンドバッグはチョキ、スパーリングはパー。\nほかの手も、ちょっとは上がる。ランニングは、どの手にも満遍なく入る。"));
        }
    }
}
