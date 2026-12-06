using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Save;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>カレンダーのメモ（日ごとの文。セーブに入る。2026-12-07）。</summary>
    public class CalendarMemoTests
    {
        [Test]
        public void メモは日ごとに書けて_保存して読み直しても同じ()
        {
            var progress = new GameProgress();
            progress.SetMemo(3, "峠に行く");
            progress.SetMemo(60, "決勝！\r\nパーを鍛えておく");

            var loaded = SaveSerializer.FromJson(SaveSerializer.ToJson(progress));

            Assert.That(loaded.MemoOf(3), Is.EqualTo("峠に行く"));
            Assert.That(loaded.MemoOf(60), Is.EqualTo("決勝！\nパーを鍛えておく"));
            Assert.That(loaded.MemoOf(4), Is.Empty);
            Assert.That(loaded.Memos.Count, Is.EqualTo(2));
        }

        [Test]
        public void 空にすると消え_前後の空白は落とす()
        {
            var progress = new GameProgress();
            progress.SetMemo(5, "  ジム  ");
            Assert.That(progress.MemoOf(5), Is.EqualTo("ジム"));

            progress.SetMemo(5, "   ");
            Assert.That(progress.Memos.ContainsKey(5), Is.False);
        }

        [Test]
        public void 長すぎるメモは切り_期間の外の日には書けない()
        {
            var progress = new GameProgress();
            progress.SetMemo(1, new string('あ', GameProgress.MemoMaxLength + 30));
            progress.SetMemo(0, "x");
            progress.SetMemo(61, "x");

            Assert.That(progress.MemoOf(1).Length, Is.EqualTo(GameProgress.MemoMaxLength));
            Assert.That(progress.Memos.Count, Is.EqualTo(1));
        }

        [Test]
        public void メモの無い古いセーブも読める()
        {
            var loaded = SaveSerializer.FromJson(@"{ ""version"": 1, ""day"": 4 }");
            Assert.That(loaded.Memos, Is.Empty);
        }
    }
}
