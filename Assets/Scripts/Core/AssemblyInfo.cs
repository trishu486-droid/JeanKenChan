using System.Runtime.CompilerServices;

// テスト（Assets/Tests/EditMode の asmdef）からだけ internal を使えるようにする。
// 日付を任意の日に飛ばす GameProgress.SetCalendar などを、ゲーム本体には公開せずにテストで使うため。
[assembly: InternalsVisibleTo("JeanKenChan.Tests.EditMode")]
