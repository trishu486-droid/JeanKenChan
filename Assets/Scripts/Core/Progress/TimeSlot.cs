namespace JeanKenChan.Core.Progress
{
    /// <summary>1日の行動枠。標準の1日1行動では常に <see cref="Day"/>。昼・夜の2行動制にしたときだけ夜を使う。</summary>
    public enum TimeSlot
    {
        Day = 0,
        Night = 1,
    }
}
