using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Save;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class PlayerNamesTests
    {
        [Test]
        public void 空や空白だけなら名前なしで主人公になる()
        {
            Assert.That(PlayerNames.Clean(null), Is.Null);
            Assert.That(PlayerNames.Clean("   "), Is.Null);
            Assert.That(PlayerNames.Clean("　"), Is.Null);
            Assert.That(PlayerNames.Display(PlayerNames.Clean("")), Is.EqualTo("主人公"));
        }

        [Test]
        public void 前後の空白と見えない文字と中かっこを除く()
        {
            Assert.That(PlayerNames.Clean("  たけし\n"), Is.EqualTo("たけし"));
            Assert.That(PlayerNames.Clean("{たけし}"), Is.EqualTo("たけし"));
        }

        [Test]
        public void 六文字までに切る()
        {
            Assert.That(PlayerNames.Clean("じゃんけんぽんだ"), Is.EqualTo("じゃんけんぽ"));
            Assert.That(PlayerNames.Count("じゃんけんぽ"), Is.EqualTo(6));
        }

        [Test]
        public void 絵文字も1文字で数えて途中で切らない()
        {
            var name = PlayerNames.Clean("😀😀😀😀😀😀😀");
            Assert.That(PlayerNames.Count(name), Is.EqualTo(6));
            Assert.That(name, Is.EqualTo("😀😀😀😀😀😀"));
        }

        [Test]
        public void 文の目印を名前に置きかえる()
        {
            Assert.That(PlayerNames.Fill("よう、{player}！", "たけし"), Is.EqualTo("よう、たけし！"));
            Assert.That(PlayerNames.Fill("よう、{player}！", null), Is.EqualTo("よう、主人公！"));
            Assert.That(PlayerNames.Fill("目印なし", "たけし"), Is.EqualTo("目印なし"));
        }

        [Test]
        public void 名前はセーブに入る()
        {
            var progress = new GameProgress { PlayerName = "たけし" };
            var loaded = SaveSerializer.FromJson(SaveSerializer.ToJson(progress));
            Assert.That(loaded.PlayerName, Is.EqualTo("たけし"));
            Assert.That(loaded.PlayerDisplayName, Is.EqualTo("たけし"));
        }

        [Test]
        public void 名前の無い古いセーブは主人公になる()
        {
            var loaded = SaveSerializer.FromJson("{\"version\":1,\"day\":3}");
            Assert.That(loaded.PlayerName, Is.Null);
            Assert.That(loaded.PlayerDisplayName, Is.EqualTo("主人公"));
        }
    }
}
