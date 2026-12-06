using System;
using System.Collections.Generic;
using System.IO;
using JeanKenChan.Game.Audio;
using UnityEditor;
using UnityEngine;

namespace JeanKenChan.EditorTools
{
    /// <summary>
    /// Assets/Audio/SE と Assets/Audio/Ambience の音から <see cref="SeLibrary"/> を作り直す。
    /// 音を足したり消したりすると自動で走るので、ふだんは何もしなくてよい。
    /// メニュー: JeanKenChan → 効果音の一覧を作り直す
    /// </summary>
    public static class SeLibraryBuilder
    {
        public const string LibraryPath = "Assets/Audio/SeLibrary.asset";
        public const string SeFolder = "Assets/Audio/SE";
        public const string AmbienceFolder = "Assets/Audio/Ambience";

        [MenuItem("JeanKenChan/効果音の一覧を作り直す")]
        public static SeLibrary Rebuild()
        {
            var library = AssetDatabase.LoadAssetAtPath<SeLibrary>(LibraryPath);
            if (library == null)
            {
                library = ScriptableObject.CreateInstance<SeLibrary>();
                AssetDatabase.CreateAsset(library, LibraryPath);
            }

            library.Replace(Collect(SeFolder), Collect(AmbienceFolder));
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssets();
            Debug.Log("効果音の一覧を作り直しました（効果音 " + library.EffectCount + " 個、背景の音 " + library.AmbienceCount + " 個）");
            return library;
        }

        internal static bool IsSe(string path) => IsAudioIn(path, SeFolder);

        internal static bool IsAmbience(string path) => IsAudioIn(path, AmbienceFolder);

        private static bool IsAudioIn(string path, string folder)
        {
            if (!path.StartsWith(folder + "/", StringComparison.Ordinal))
            {
                return false;
            }

            var extension = Path.GetExtension(path);
            return extension.Equals(".wav", StringComparison.OrdinalIgnoreCase) ||
                   extension.Equals(".ogg", StringComparison.OrdinalIgnoreCase) ||
                   extension.Equals(".mp3", StringComparison.OrdinalIgnoreCase);
        }

        private static List<SeLibrary.Entry> Collect(string folder)
        {
            var entries = new List<SeLibrary.Entry>();
            if (!AssetDatabase.IsValidFolder(folder))
            {
                return entries;
            }

            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { folder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                if (clip != null)
                {
                    entries.Add(new SeLibrary.Entry { Key = Path.GetFileNameWithoutExtension(path), Clip = clip });
                }
            }

            entries.Sort((a, b) => string.CompareOrdinal(a.Key, b.Key));
            return entries;
        }
    }

    /// <summary>
    /// Assets/Audio/SE・Ambience の音が増減したら、効果音の一覧を作り直す。
    /// 読み込み方もそろえる：効果音は短いので「読み込むときに展開（Decompress On Load）」、
    /// 背景の音は長いので「少しずつ読む（Streaming）」。
    /// </summary>
    internal sealed class SeLibraryPostprocessor : AssetPostprocessor
    {
        private static bool _scheduled;

        private void OnPreprocessAudio()
        {
            var se = SeLibraryBuilder.IsSe(assetPath);
            if (!se && !SeLibraryBuilder.IsAmbience(assetPath))
            {
                return;
            }

            var importer = (AudioImporter)assetImporter;
            var settings = importer.defaultSampleSettings;
            settings.loadType = se ? AudioClipLoadType.DecompressOnLoad : AudioClipLoadType.Streaming;
            settings.compressionFormat = se ? AudioCompressionFormat.PCM : AudioCompressionFormat.Vorbis;
            settings.quality = 0.7f;
            settings.preloadAudioData = se;
            importer.defaultSampleSettings = settings;
            importer.loadInBackground = !se;
        }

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
                SeLibraryBuilder.Rebuild();
            };
        }

        private static bool Touches(string[] paths)
        {
            foreach (var path in paths)
            {
                if (SeLibraryBuilder.IsSe(path) || SeLibraryBuilder.IsAmbience(path))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
