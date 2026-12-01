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

        public override string ToString()
        {
            return Name + "(" + Id + ")";
        }
    }
}
