#if DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Progress;
using JeanKenChan.Game.Data;
using JeanKenChan.Game.Dialogue;
using JeanKenChan.Game.Flow;
using UnityEngine;

namespace JeanKenChan.Game.Dev
{
    /// <summary>
    /// 開発ビルドだけで動く、画面の自動撮影。Claude Code が見た目を確かめるために使う。
    /// 製品ビルド（Development Build のチェックなし）には入らない。
    ///
    /// 使い方:
    ///   JeanKenChan.exe -jkc-capture &lt;保存先フォルダ&gt; [-jkc-steps "0,3,c0,w,2"]
    ///                   [-jkc-dialogue &lt;会話ID&gt; [-jkc-background &lt;背景ID&gt;]]
    /// steps は撮影の手順。1つごとに撮る。
    ///   数字       … その回数だけ次へ進める（クリックと同じ）
    ///   c&lt;番号&gt;   … 選択肢・メニューを選ぶ（0 始まり）
    ///   w / l      … 戦っている最中なら、勝ち / 負けで決着させる
    ///   s&lt;手&gt;&lt;技&gt; … バトルで手と技を選ぶ（0 始まり。s02 ＝ グーのスペシャル）
    ///   go         … バトルで選んでいる技を出す
    /// -jkc-dialogue を付けると、1日の進行を止めて、その会話だけを流す。
    /// 全部撮り終えたら終了する。
    /// </summary>
    internal static class DevCapture
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Initialize()
        {
            var folder = Argument("-jkc-capture");
            if (folder == null)
            {
                return;
            }

            var runner = new GameObject("DevCapture").AddComponent<DevCaptureRunner>();
            runner.Folder = folder;
            runner.DialogueId = Argument("-jkc-dialogue");
            runner.BackgroundId = Argument("-jkc-background");
            runner.Steps = (Argument("-jkc-steps") ?? "0").Split(',');
        }

        private static string Argument(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (var i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == name)
                {
                    return args[i + 1];
                }
            }

            return null;
        }
    }

    internal sealed class DevCaptureRunner : MonoBehaviour
    {
        public string Folder;
        public string DialogueId;
        public string BackgroundId;
        public string[] Steps;

        private IEnumerator Start()
        {
            Directory.CreateDirectory(Folder);
            yield return Frames(5);

            var loop = FindAnyObjectByType<DayLoop>();
            var screen = loop != null ? loop.Screen : FindAnyObjectByType<DialogueScreen>();
            if (DialogueId != null && screen != null)
            {
                if (loop != null)
                {
                    loop.StopAllCoroutines();
                    loop.enabled = false;
                }

                var database = StreamingAssetsDataSource.LoadDatabase();
                screen.SetHud(null);
                screen.Play(database, new DialoguePlayer(database.Dialogue(DialogueId), new GameProgress()), BackgroundId);
            }

            for (var i = 0; i < Steps.Length; i++)
            {
                var step = Steps[i].Trim();
                var battle = loop != null ? loop.Battle : null;
                if (step == "w" || step == "l")
                {
                    battle?.DevFinish(step == "w");
                }
                else if (step == "go")
                {
                    battle?.Confirm();
                }
                else if (step.Length == 3 && step[0] == 's')
                {
                    battle?.Select(step[1] - '0', step[2] - '0');
                }
                else if (screen != null && step.StartsWith("c", StringComparison.Ordinal))
                {
                    screen.Choose(int.Parse(step.Substring(1)));
                }
                else if (screen != null && int.TryParse(step, out var count))
                {
                    for (var n = 0; n < count; n++)
                    {
                        screen.Advance();

                        // 1日の進行は次のフレームで次の画面を出すので、1回ごとに待つ
                        yield return null;
                        yield return null;
                    }
                }

                yield return Frames(5);
                yield return new WaitForEndOfFrame();
                var texture = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(Folder, "shot_" + i.ToString("00") + ".png"), texture.EncodeToPNG());
                Destroy(texture);
            }

            Application.Quit();
        }

        private static IEnumerator Frames(int count)
        {
            for (var i = 0; i < count; i++)
            {
                yield return null;
            }
        }
    }
}
#endif
