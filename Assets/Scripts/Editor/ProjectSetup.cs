using System;
using JeanKenChan.Game.Art;
using JeanKenChan.Game.Audio;
using JeanKenChan.Game.Battle;
using JeanKenChan.Game.Daily;
using JeanKenChan.Game.Dialogue;
using JeanKenChan.Game.Flow;
using JeanKenChan.Game.Jakecchi;
using JeanKenChan.Game.Title;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace JeanKenChan.EditorTools
{
    /// <summary>
    /// 画面に必要な設定ファイルとシーンを、コードから作る（エディタでの配置作業を減らすため）。
    /// メニュー: JeanKenChan → Main シーンを作り直す
    /// </summary>
    public static class ProjectSetup
    {
        public const string MainScenePath = "Assets/Scenes/Main.unity";
        public const string PanelSettingsPath = "Assets/UI/PanelSettings.asset";
        public const string ThemePath = "Assets/UI/Theme/RuntimeTheme.tss";
        public const string DialogueUxmlPath = "Assets/UI/Dialogue/DialogueScreen.uxml";
        public const string BattleUxmlPath = "Assets/UI/Battle/BattleScreen.uxml";
        public const string JakecchiUxmlPath = "Assets/UI/Jakecchi/JakecchiScreen.uxml";
        public const string DailyUxmlPath = "Assets/UI/Daily/DailyScreen.uxml";
        public const string TitleUxmlPath = "Assets/UI/Title/TitleScreen.uxml";

        [MenuItem("JeanKenChan/Main シーンを作り直す")]
        public static void RebuildMainSceneFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MainScenePath) != null &&
                !EditorUtility.DisplayDialog("Main シーンを作り直す",
                    "Main シーンを作り直します。シーン上で手を加えた部分は消えます。", "作り直す", "やめる"))
            {
                return;
            }

            Setup(true);
        }

        /// <summary>コマンドラインから: Unity.exe -batchmode -executeMethod JeanKenChan.EditorTools.ProjectSetup.SetupFromCommandLine</summary>
        public static void SetupFromCommandLine()
        {
            var force = Array.IndexOf(Environment.GetCommandLineArgs(), "-force") >= 0;
            Setup(force);
        }

        public static void Setup(bool rebuildScene)
        {
            ArtLibraryBuilder.Rebuild();
            MusicLibraryBuilder.Rebuild();
            SeLibraryBuilder.Rebuild();
            EnsurePanelSettings();
            AssetDatabase.SaveAssets();

            if (rebuildScene || AssetDatabase.LoadAssetAtPath<SceneAsset>(MainScenePath) == null)
            {
                BuildMainScene();
            }

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(MainScenePath, true) };
            AssetDatabase.SaveAssets();
        }

        private static PanelSettings EnsurePanelSettings()
        {
            var settings = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath);
            if (settings != null)
            {
                return settings;
            }

            settings = ScriptableObject.CreateInstance<PanelSettings>();
            settings.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ThemePath);
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(1920, 1080);
            settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            settings.match = 0.5f;
            AssetDatabase.CreateAsset(settings, PanelSettingsPath);
            return settings;
        }

        private static void BuildMainScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 新しいシーンを作ると使われていないアセットがメモリから降ろされるので、参照はこのあとで読み込む
            var art = AssetDatabase.LoadAssetAtPath<ArtLibrary>(ArtLibraryBuilder.LibraryPath);
            var panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath);
            var uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(DialogueUxmlPath);
            var battleUxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(BattleUxmlPath);
            var jakecchiUxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(JakecchiUxmlPath);
            var dailyUxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(DailyUxmlPath);
            var titleUxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(TitleUxmlPath);
            var music = AssetDatabase.LoadAssetAtPath<MusicLibrary>(MusicLibraryBuilder.LibraryPath);
            var se = AssetDatabase.LoadAssetAtPath<SeLibrary>(SeLibraryBuilder.LibraryPath);
            if (art == null || panelSettings == null || uxml == null || battleUxml == null || jakecchiUxml == null || dailyUxml == null || titleUxml == null || music == null || se == null)
            {
                throw new InvalidOperationException("Main シーンに必要なアセットが見つかりません（ArtLibrary / MusicLibrary / SeLibrary / PanelSettings / 会話・日常・バトル・ジャケッチ・タイトルの UXML）。");
            }

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            cameraObject.transform.position = new Vector3(0, 0, -10);
            cameraObject.AddComponent<AudioListener>();

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>();

            var uiObject = new GameObject("DialogueScreen");
            var document = uiObject.AddComponent<UIDocument>();
            document.panelSettings = panelSettings;
            document.visualTreeAsset = uxml;
            var screen = uiObject.AddComponent<DialogueScreen>();
            SetReference(screen, "_art", art);

            // バトル画面は会話画面の上に重ねる（sortingOrder が大きいほど手前）
            var battleObject = new GameObject("BattleScreen");
            var battleDocument = battleObject.AddComponent<UIDocument>();
            battleDocument.panelSettings = panelSettings;
            battleDocument.visualTreeAsset = battleUxml;
            battleDocument.sortingOrder = 10;
            var battle = battleObject.AddComponent<BattleScreen>();
            SetReference(battle, "_art", art);

            // ジャケッチ（アーツとチャームの付け替え）は、会話画面の上に重ねる
            var jakecchiObject = new GameObject("JakecchiScreen");
            var jakecchiDocument = jakecchiObject.AddComponent<UIDocument>();
            jakecchiDocument.panelSettings = panelSettings;
            jakecchiDocument.visualTreeAsset = jakecchiUxml;
            jakecchiDocument.sortingOrder = 5;
            var jakecchi = jakecchiObject.AddComponent<JakecchiScreen>();

            // 日常の画面（朝に今日は何をするか決める）は、会話画面の上・ジャケッチの下に重ねる
            var dailyObject = new GameObject("DailyScreen");
            var dailyDocument = dailyObject.AddComponent<UIDocument>();
            dailyDocument.panelSettings = panelSettings;
            dailyDocument.visualTreeAsset = dailyUxml;
            dailyDocument.sortingOrder = 4;
            var daily = dailyObject.AddComponent<DailyScreen>();
            SetReference(daily, "_art", art);

            // タイトル（メニュー・名前入力）は、いちばん手前に重ねる
            var titleObject = new GameObject("TitleScreen");
            var titleDocument = titleObject.AddComponent<UIDocument>();
            titleDocument.panelSettings = panelSettings;
            titleDocument.visualTreeAsset = titleUxml;
            titleDocument.sortingOrder = 30;
            var title = titleObject.AddComponent<TitleScreen>();
            SetReference(title, "_art", art);

            // 場面転換は、バトルより手前・タイトルより奥に重ねる
            var transitionObject = new GameObject("SceneTransition");
            var transitionDocument = transitionObject.AddComponent<UIDocument>();
            transitionDocument.panelSettings = panelSettings;
            transitionDocument.sortingOrder = 20;
            var transition = transitionObject.AddComponent<SceneTransition>();
            SetReference(transition, "_art", art);

            var musicPlayer = new GameObject("MusicPlayer").AddComponent<MusicPlayer>();
            SetReference(musicPlayer, "_library", music);

            var sePlayer = new GameObject("SePlayer").AddComponent<SePlayer>();
            SetReference(sePlayer, "_library", se);

            var loop = new GameObject("DayLoop").AddComponent<DayLoop>();
            SetReference(loop, "_screen", screen);
            SetReference(loop, "_battle", battle);
            SetReference(loop, "_jakecchi", jakecchi);
            SetReference(loop, "_daily", daily);
            SetReference(loop, "_title", title);
            SetReference(loop, "_music", musicPlayer);
            SetReference(loop, "_transition", transition);

            EditorSceneManager.SaveScene(scene, MainScenePath);
            Debug.Log("Main シーンを作りました: " + MainScenePath);
        }

        private static void SetReference(UnityEngine.Object target, string field, UnityEngine.Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
