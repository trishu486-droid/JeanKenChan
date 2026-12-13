using System.Collections.Generic;
using System.IO;
using JeanKenChan.Game.Art;
using UnityEditor;
using UnityEngine;

namespace JeanKenChan.EditorTools
{
    /// <summary>
    /// Assets/Art の画像から <see cref="ArtLibrary"/> を作り直す。
    /// 画像を足したり消したりすると自動で走るので、ふだんは何もしなくてよい。
    /// メニュー: JeanKenChan → 絵の一覧を作り直す
    /// </summary>
    public static class ArtLibraryBuilder
    {
        public const string LibraryPath = "Assets/Art/ArtLibrary.asset";
        public const string CharactersFolder = "Assets/Art/Characters";
        public const string BackgroundsFolder = "Assets/Art/Backgrounds";
        public const string ArtsFolder = "Assets/Art/UI/Arts";
        public const string CharmsFolder = "Assets/Art/UI/Charms";
        public const string UiFolder = "Assets/Art/UI";

        [MenuItem("JeanKenChan/絵の一覧を作り直す")]
        public static ArtLibrary Rebuild()
        {
            var library = AssetDatabase.LoadAssetAtPath<ArtLibrary>(LibraryPath);
            if (library == null)
            {
                library = ScriptableObject.CreateInstance<ArtLibrary>();
                AssetDatabase.CreateAsset(library, LibraryPath);
            }

            library.Replace(Collect(CharactersFolder), Collect(BackgroundsFolder));
            library.ReplaceArtsPictures(Collect(ArtsFolder));
            library.ReplaceUiPictures(Collect(CharmsFolder), Collect(UiFolder, topOnly: true));
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssets();
            Debug.Log("絵の一覧を作り直しました（立ち絵 " + library.CharacterCount + " 枚、背景 " +
                      library.BackgroundCount + " 枚、アーツ " + library.ArtsPictureCount + " 枚、チャーム " +
                      library.CharmPictureCount + " 枚、画面の部品 " + library.UiPictureCount + " 枚）");
            return library;
        }

        private static List<ArtLibrary.Entry> Collect(string folder, bool topOnly = false)
        {
            var entries = new List<ArtLibrary.Entry>();
            if (!AssetDatabase.IsValidFolder(folder))
            {
                return entries;
            }

            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { folder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (topOnly && Path.GetDirectoryName(path)?.Replace('\\', '/') != folder)
                {
                    continue;
                }

                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if (texture != null)
                {
                    entries.Add(new ArtLibrary.Entry { Key = Path.GetFileNameWithoutExtension(path), Texture = texture });
                }
            }

            entries.Sort((a, b) => string.CompareOrdinal(a.Key, b.Key));
            return entries;
        }
    }

    /// <summary>Assets/Art の画像が増減したら、絵の一覧を作り直す。</summary>
    internal sealed class ArtLibraryPostprocessor : AssetPostprocessor
    {
        private static bool _scheduled;

        private static void OnPostprocessAllAssets(
            string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            if (_scheduled)
            {
                return;
            }

            if (!Touches(importedAssets) && !Touches(deletedAssets) && !Touches(movedAssets) &&
                !Touches(movedFromAssetPaths))
            {
                return;
            }

            _scheduled = true;
            EditorApplication.delayCall += () =>
            {
                _scheduled = false;
                ArtLibraryBuilder.Rebuild();
            };
        }

        private static bool Touches(string[] paths)
        {
            foreach (var path in paths)
            {
                if ((path.StartsWith(ArtLibraryBuilder.CharactersFolder + "/") ||
                     path.StartsWith(ArtLibraryBuilder.BackgroundsFolder + "/") ||
                     path.StartsWith(ArtLibraryBuilder.UiFolder + "/")) &&
                    path.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
