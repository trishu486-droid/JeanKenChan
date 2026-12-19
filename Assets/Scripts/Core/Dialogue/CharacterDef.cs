using System.Collections.Generic;

namespace JeanKenChan.Core.Dialogue
{
    /// <summary>
    /// 登場キャラ1人の固定データ。characters.json の1要素に対応する。
    /// 会話の話し手（speaker）はこのIDで指す。
    /// </summary>
    public sealed class CharacterDef
    {
        public string Id { get; set; }

        /// <summary>画面に出す名前。</summary>
        public string Name { get; set; }

        /// <summary>本名など、設定上の正式な名前。画面には出さない。</summary>
        public string FullName { get; set; }

        /// <summary>攻略対象か。</summary>
        public bool Romanceable { get; set; }

        /// <summary>
        /// バトル前の紹介のひとこと（"battleIntro"。主人公だけ）。キーは得意な手（gu / choki / pa）か、
        /// いちばんが2つ以上のときの "even"。無ければ空。
        /// </summary>
        public IReadOnlyDictionary<string, IReadOnlyList<string>> BattleIntro { get; set; } =
            new Dictionary<string, IReadOnlyList<string>>();

        public override string ToString()
        {
            return Name + "(" + Id + ")";
        }
    }
}
