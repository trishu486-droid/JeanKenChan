#if DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Progress;
using JeanKenChan.Game.Audio;
using JeanKenChan.Game.Data;
using JeanKenChan.Game.Dialogue;
using JeanKenChan.Game.Flow;
using UnityEngine;
using UnityEngine.UIElements;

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
    ///   anyloss    … このあと、どのバトルで負けてもゲームオーバーにする（ゲームオーバーと反省会を確かめる用）
    ///   m&lt;段階&gt;   … バトルの下のメニューを、その段階まで開く（0 = コマンドだけ … 3 = 技の詳細まで）
    ///   o:&lt;名前&gt;  … バトルで重ねて出す画面を開く（status / status-enemy / log / flee / tip / result）
    ///   lvup:&lt;手&gt; … レベルアップの演出だけを流す（lvup:gu+pa2 ＝ グーが1つ・パーが2つ上がった）。続けて t0.3 などで途中を撮る
    ///   fx:&lt;名前&gt; … バトルの勝負の演出だけを流す（win / slash / crit / lose / tie / draw / special / enemy-special / enemy-ability / ko / defeat / double-ko）。
    ///               流れている途中を撮るには、続けて t0.3 などで少しずつ待つ
    ///   learn-all  … 入手できるアーツとチャームを全部覚えたことにする（ジャケッチの一覧を確かめる用）
    ///   cap:&lt;数&gt; … メモリの上限をその数にする（スペシャルアーツが入る組み方を確かめる用）
    ///   auto       … ジャケッチを「おまかせ」にする（はじめからのセーブで、覚えたアーツをバトルで使わせる用）
    ///   k:&lt;キー&gt;  … ジャケッチの画面でキーを押したことにする（up / down / enter / right / left / esc / q / e / r。back / auto は左下のボタン）
    ///   d:&lt;キー&gt;  … 日常の画面でキーを押したことにする（up / down / enter / right / left / esc。cal でカレンダーを開く。開いているあいだはカレンダーのキーになり、memo:&lt;文&gt; で選んでいる日のメモを書く）
    ///   ti:&lt;キー&gt; … タイトルの画面でキーを押したことにする（up / down / enter / right / left / esc）
    ///   name:&lt;文字&gt; … 名前入力の欄に文字を入れたことにする
    ///   m:&lt;キー&gt;  … たぬきゲームでキーを押したことにする（left / right / drop。auto は自動で落としつづける。final はたぬきの1つ前の顔を2つ落として最後の合体を起こす）
    ///   run[&lt;回数&gt;] … 選ぶところ・バトル・日常の画面・ジャケッチ・ミニゲーム・タイトルまでクリックしつづける。出た文は run.log に書く
    ///   charm:&lt;id&gt;[&lt;もとの id] … チャームを手に入れた（進化した）お知らせと、白い縁の枠の絵だけを出す
    /// タイトルは、-jkc-title を付けたときだけ出す（付けなければ、セーブがあればつづきから・無ければはじめから、で始まる）。
    ///   p&lt;曲ID&gt;  … 曲を流す（MusicPlayer.Play と同じ）
    ///   t&lt;秒&gt;    …その秒数だけ待つ（フェードや曲の進みを見るとき）
    /// 撮るたびに、流れている曲の様子を music.log に書く（曲の id、再生位置、背景の音、効果音の音量、実際に出ている音の大きさ）。
    /// 会話画面に出ている文は text.log に書く。
    /// セーブは撮影のフォルダの saves に分けて置く（ふだんのセーブは使わない）。-jkc-saves &lt;フォルダ&gt; を付けると、そのフォルダのセーブを使う。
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

            // 会話だけを流すときの進行状況（learn-all はこれにも効く）
            GameProgress dialogueProgress = null;
            if (DialogueId != null && screen != null)
            {
                if (loop != null)
                {
                    loop.StopAllCoroutines();
                    loop.enabled = false;
                }

                var database = StreamingAssetsDataSource.LoadDatabase();
                screen.SetHud(null);
                dialogueProgress = new GameProgress();
                screen.Play(database, new DialoguePlayer(database.Dialogue(DialogueId), dialogueProgress), BackgroundId);
            }

            for (var i = 0; i < Steps.Length; i++)
            {
                var step = Steps[i].Trim();
                var battle = loop != null ? loop.Battle : null;
                if (step == "w" || step == "l")
                {
                    battle?.DevFinish(step == "w");
                }
                else if ((step.StartsWith("af", StringComparison.Ordinal) && int.TryParse(step.Substring(2), out var advanceFrames)) ||
                         (step.StartsWith("f", StringComparison.Ordinal) && int.TryParse(step.Substring(1), out advanceFrames)))
                {
                    // 1コマずつ続けて撮る（af60 ＝ 会話を1つ進めてから60コマ、f60 ＝ そのまま60コマ）。一瞬だけ出るものを探す用（handoff 67）。
                    // 撮るのに時間がかかっても動きが飛ばないように、そのあいだは1コマを1/30秒として進める
                    if (step[0] == 'a')
                    {
                        screen?.Advance();
                    }

                    Time.captureDeltaTime = 1f / 30f;
                    for (var frame = 0; frame < advanceFrames; frame++)
                    {
                        yield return new WaitForEndOfFrame();
                        var frameTexture = ScreenCapture.CaptureScreenshotAsTexture();
                        File.WriteAllBytes(Path.Combine(Folder, "shot_" + i.ToString("00") + "_f" + frame.ToString("000") + ".png"), frameTexture.EncodeToPNG());
                        Destroy(frameTexture);
                        yield return null;
                    }

                    Time.captureDeltaTime = 0f;
                }
                else if (step == "anyloss" && loop != null)
                {
                    loop.DevAnyLossIsGameOver = true;
                }
                else if (step == "go")
                {
                    battle?.Confirm();
                }
                else if (step.Length > 1 && step[0] == 'p' && loop != null && loop.Music != null)
                {
                    loop.Music.Play(step.Substring(1));
                }
                else if (step.Length > 1 && step[0] == 't' &&
                         float.TryParse(step.Substring(1), System.Globalization.NumberStyles.Float,
                             System.Globalization.CultureInfo.InvariantCulture, out var seconds))
                {
                    yield return new WaitForSecondsRealtime(seconds);
                }
                else if (step.Length == 3 && step[0] == 's')
                {
                    battle?.Select(step[1] - '0', step[2] - '0');
                }
                else if (step.Length == 2 && step[0] == 'm' && char.IsDigit(step[1]))
                {
                    battle?.DevStep(step[1] - '0');
                }
                else if (step.StartsWith("lvup:", StringComparison.Ordinal) && screen != null)
                {
                    // レベルアップの演出だけを流す（lvup:gu+pa2 ＝ グーが1つ・パーが2つ上がった）。続けて t0.3 などで途中を撮る
                    StartCoroutine(screen.PlayLevelUp(DevLevelUps(step.Substring(5))));
                }
                else if (step.StartsWith("fx:", StringComparison.Ordinal))
                {
                    battle?.DevEffect(step.Substring(3));
                }
                else if (step.StartsWith("o:", StringComparison.Ordinal))
                {
                    battle?.DevOpen(step.Substring(2));
                }
                else if (step.StartsWith("cap:", StringComparison.Ordinal) && loop != null && loop.Session != null)
                {
                    loop.Session.Progress.Stats.CostCapacity = int.Parse(step.Substring(4));
                }
                else if (step == "nointro")
                {
                    Battle.BattleScreen.SkipIntro = true; // バトル前の紹介を出さない
                }
                else if (step == "auto" && loop != null && loop.Session != null)
                {
                    loop.Session.Progress.AutoDeck = true;
                }
                else if (step == "learn-all" && (dialogueProgress != null || (loop != null && loop.Session != null)))
                {
                    var target = dialogueProgress ?? loop.Session.Progress;
                    // 入手できるアーツとチャームを全部覚えたことにする（ジャケッチの一覧を確かめる用）
                    var database = StreamingAssetsDataSource.LoadDatabase();
                    foreach (var weapon in database.WeaponList)
                    {
                        if (weapon.Obtain != null && weapon.Obtain.Type != "none")
                        {
                            target.OwnedWeaponIds.Add(weapon.Id);
                        }
                    }

                    foreach (var ability in database.AbilityList)
                    {
                        target.OwnedAbilityIds.Add(ability.Id);
                    }
                }
                else if (step.StartsWith("d:", StringComparison.Ordinal))
                {
                    loop?.Daily?.DevKey(step.Substring(2));
                }
                else if (step.StartsWith("ti:", StringComparison.Ordinal))
                {
                    loop?.Title?.DevKey(step.Substring(3));
                }
                else if (step.StartsWith("name:", StringComparison.Ordinal))
                {
                    loop?.Title?.DevName(step.Substring(5));
                }
                else if (step.StartsWith("k:", StringComparison.Ordinal))
                {
                    loop?.Jakecchi?.DevKey(step.Substring(2));
                }
                else if (step.StartsWith("charm:", StringComparison.Ordinal) && screen != null)
                {
                    var ids = step.Substring(6).Split('<');
                    screen.ShowSystemMessage(ids.Length > 1 ? "<color=#7CC8FF>チャームが進化した！</color>" : "<color=#7CC8FF>チャームを手に入れた！</color>");
                    screen.ShowCharmPicture(ids[0], ids.Length > 1 ? ids[1] : null);
                }
                else if (step.StartsWith("m:", StringComparison.Ordinal))
                {
                    // たぬきゲーム（left / right / drop / auto）
                    Minigame.TanukiGame.Current?.DevKey(step.Substring(2));
                }
                else if (screen != null && step == "log")
                {
                    screen.DevOpenLog(); // 会話のログを開く（unlog で閉じる）
                }
                else if (screen != null && step == "unlog")
                {
                    screen.DevCloseLog();
                }
                else if (screen != null && step.StartsWith("run", StringComparison.Ordinal))
                {
                    // 選ぶところ（選択肢・メニュー）・バトル・日常の画面・ジャケッチ・ミニゲーム・タイトルまで、クリックしつづける。
                    // 出た文は全部 run.log に書く（ルートを通しで確かめる用）。run80 なら最大80回
                    var limit = step.Length > 3 && int.TryParse(step.Substring(3), out var n) ? n : 300;
                    var last = string.Empty;
                    for (var k = 0; k < limit; k++)
                    {
                        var current = MessageText(screen);
                        if (current != last && current.Length > 0)
                        {
                            File.AppendAllText(Path.Combine(Folder, "run.log"), i.ToString("00") + " " + current + "\n");
                            last = current;
                        }

                        if (screen.IsWaitingForChoice || (loop != null && (loop.Daily != null && loop.Daily.IsOpen ||
                                                                            loop.Battle != null && loop.Battle.IsActive ||
                                                                            loop.Jakecchi != null && loop.Jakecchi.IsOpen ||
                                                                            loop.Title != null && loop.Title.IsOpen)) ||
                            Minigame.TanukiGame.Current != null)
                        {
                            break;
                        }

                        screen.Advance();
                        yield return new WaitForSecondsRealtime(0.25f);
                    }

                    File.AppendAllText(Path.Combine(Folder, "run.log"), i.ToString("00") + " ---- 止まった：" + StopReason(screen, loop) + "\n");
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
                LogMusic(i, step, loop != null ? loop.Music : null);
                LogText(i, step, screen);
            }

            Application.Quit();
        }

        /// <summary>撮るたびに、会話画面に出ている文を text.log に書く（お知らせの文を確かめる用）。</summary>
        /// <summary>開発用：仮の進行で経験値を入れて、レベルアップの一覧を作る（"gu+pa2" ＝ グー1つ・パー2つ）。</summary>
        private static System.Collections.Generic.List<Core.Training.HandLevelUp> DevLevelUps(string spec)
        {
            var progress = new GameProgress();
            var results = new System.Collections.Generic.List<Core.Training.TrainingResult>();
            foreach (var token in spec.Split(new[] { '+' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var key = token.TrimEnd('1', '2', '3', '4', '5', '6', '7', '8', '9');
                var levels = key.Length < token.Length ? int.Parse(token.Substring(key.Length)) : 1;
                if (!Core.Janken.HandId.TryParse(key, out var hand))
                {
                    continue;
                }

                var exp = 0;
                for (var i = 0; i < levels; i++)
                {
                    exp += Core.Training.LevelCurve.ExpToNext(progress.Stats[hand].Level + i);
                }

                results.Add(Core.Training.TrainingService.ApplyToHand(progress, hand, new Core.Training.TrainingGain { Exp = exp }));
            }

            return Core.Training.LevelUpSummary.Collect(results);
        }

        private void LogText(int index, string step, DialogueScreen screen)
        {
            File.AppendAllText(Path.Combine(Folder, "text.log"), index.ToString("00") + " [" + step + "] " + MessageText(screen) + "\n");
        }

        private static string MessageText(DialogueScreen screen)
        {
            var document = screen != null ? screen.GetComponent<UIDocument>() : null;
            var message = document != null ? document.rootVisualElement.Q<Label>("message") : null;
            return message != null ? message.text.Replace("\n", " / ") : string.Empty;
        }

        private static string StopReason(DialogueScreen screen, Flow.DayLoop loop)
        {
            if (screen.IsWaitingForChoice)
            {
                return "選ぶところ";
            }

            if (loop != null && loop.Battle != null && loop.Battle.IsActive)
            {
                return "バトル";
            }

            if (loop != null && loop.Daily != null && loop.Daily.IsOpen)
            {
                return "日常の画面 " + (loop.Session != null ? loop.Session.Calendar.DateLabel : string.Empty);
            }

            if (loop != null && loop.Jakecchi != null && loop.Jakecchi.IsOpen)
            {
                return "ジャケッチ";
            }

            if (loop != null && loop.Title != null && loop.Title.IsOpen)
            {
                return "タイトル";
            }

            return Minigame.TanukiGame.Current != null ? "ミニゲーム" : "回数の上限";
        }

        private readonly float[] _samples = new float[1024];

        private void LogMusic(int index, string step, MusicPlayer music)
        {
            var line = index.ToString("00") + " [" + step + "] ";
            if (music == null)
            {
                line += "MusicPlayer なし";
            }
            else
            {
                var source = music.CurrentSource;
                var clip = source != null ? source.clip : null;
                line += "曲=" + (music.CurrentId ?? "なし") +
                        " clip=" + (clip != null ? clip.name + "(" + clip.length.ToString("0.0") + "s)" : "なし") +
                        " playing=" + (source != null && source.isPlaying) +
                        " time=" + (source != null ? source.time.ToString("0.00") : "-") +
                        " vol=" + (source != null ? source.volume.ToString("0.00") : "-") +
                        " loop=" + (source != null && source.loop);
            }

            // 効果音の部品：背景の音と、効果音の音量
            var se = SePlayer.Instance;
            line += se == null
                ? " SePlayer なし"
                : " 背景の音=" + (se.CurrentAmbienceId ?? "なし") + " 効果音の音量=" + se.Volume.ToString("0.00");

            // 実際に鳴っている音（全体の出力）の大きさ。0 なら無音
            AudioListener.GetOutputData(_samples, 0);
            var sum = 0f;
            foreach (var sample in _samples)
            {
                sum += sample * sample;
            }

            line += " rms=" + Mathf.Sqrt(sum / _samples.Length).ToString("0.0000");
            File.AppendAllText(Path.Combine(Folder, "music.log"), line + "\n");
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
