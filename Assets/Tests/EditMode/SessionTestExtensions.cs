using JeanKenChan.Core;

namespace JeanKenChan.Tests
{
    /// <summary>テスト用の近道。</summary>
    internal static class SessionTestExtensions
    {
        /// <summary>
        /// 次に行き先を選べるところまで進める。
        /// 行動を終えていれば1日を終え、朝なら1日を始める（その途中のイベントは起きるが、会話やバトルは見ない）。
        /// </summary>
        public static GameSession ReadyToAct(this GameSession session)
        {
            for (var guard = 0; guard < 10 && session.Phase != DayPhase.Action; guard++)
            {
                switch (session.Phase)
                {
                    case DayPhase.BeforeAction:
                        session.BeginDay();
                        break;
                    case DayPhase.AfterAction:
                        session.EndDay();
                        break;
                    default:
                        return session;
                }
            }

            return session;
        }
    }
}
