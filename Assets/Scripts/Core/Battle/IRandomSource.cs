namespace JeanKenChan.Core.Battle
{
    /// <summary>
    /// 乱数の供給元。テストで結果を固定できるように差し替え可能にしている。
    /// </summary>
    public interface IRandomSource
    {
        /// <summary>0 以上 <paramref name="maxExclusive"/> 未満の整数を返す。</summary>
        int NextInt(int maxExclusive);
    }
}
