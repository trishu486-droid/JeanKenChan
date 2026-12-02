#if DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using JeanKenChan.Game.Dialogue;
using UnityEngine;

namespace JeanKenChan.Game.Dev
{
    /// <summary>
    /// 開発ビルドだけで動く、画面の自動撮影。Claude Code が見た目を確かめるために使う。
    /// 製品ビルド（Development Build のチェックなし）には入らない。
    ///
    /// 使い方:
    ///   JeanKenChan.exe -jkc-capture &lt;保存先フォルダ&gt; [-jkc-dialogue &lt;会話ID&gt;] [-jkc-background &lt;行き先ID&gt;]
    ///                   [-jkc-steps "0,3,c0,2"]
    /// steps は撮影の手順。数字は「その回数だけ次へ進めて撮る」、c&lt;番号&gt; は「選択肢を選んで撮る」。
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

            var demo = FindAnyObjectByType<DialogueDemo>();
            if (demo != null && DialogueId != null)
            {
                demo.Play(DialogueId, BackgroundId);
            }

            var screen = demo != null ? demo.Screen : FindAnyObjectByType<DialogueScreen>();
            for (var i = 0; i < Steps.Length; i++)
            {
                var step = Steps[i].Trim();
                if (screen != null && step.StartsWith("c", StringComparison.Ordinal))
                {
                    screen.Choose(int.Parse(step.Substring(1)));
                }
                else if (screen != null && int.TryParse(step, out var count))
                {
                    for (var n = 0; n < count; n++)
                    {
                        screen.Advance();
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
