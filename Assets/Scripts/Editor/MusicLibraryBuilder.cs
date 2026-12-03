using System;
using System.Collections.Generic;
using System.IO;
using JeanKenChan.Game.Audio;
using UnityEditor;
using UnityEngine;

namespace JeanKenChan.EditorTools
{
    /// <summary>
    /// Assets/Audio/Music の曲から <see cref="MusicLibrary"/> を作り直す。
    /// 曲を足したり消したりすると自動で走るので、ふだんは何もしなくてよい。
    /// メニュー: JeanKenChan → 曲の一覧を作り直す
    /// </summary>
    public static class MusicLibraryBuilder
    {
        public const string LibraryPath = "Assets/Audio/MusicLibrary.asset";
        public const string MusicFolder = "Assets/Audio/Music";

        [MenuItem("JeanKenChan/曲の一覧を作り直す")]
        public static MusicLibrary Rebuild()
        {
            var library = AssetDatabase.LoadAssetAtPath<MusicLibrary>(LibraryPath);
            if (library == null)
            {
                library = ScriptableObject.CreateInstance<MusicLibrary>();
                AssetDatabase.CreateAsset(library, LibraryPath);
            }

            library.Replace(Collect());
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssets();
            Debug.Log("曲の一覧を作り直しました（" + library.Count + " 曲）");
            return library;
        }

        internal static bool IsMusic(string path)
        {
            if (!path.StartsWith(MusicFolder + "/", StringComparison.Ordinal))
            {
                return false;
            }

            var extension = Path.GetExtension(path);
            return extension.Equals(".mp3", StringComparison.OrdinalIgnoreCase) ||
                   extension.Equals(".ogg", StringComparison.OrdinalIgnoreCase) ||
                   extension.Equals(".wav", StringComparison.OrdinalIgnoreCase);
        }

        private static List<MusicLibrary.Entry> Collect()
        {
            var entries = new List<MusicLibrary.Entry>();
            if (!AssetDatabase.IsValidFolder(MusicFolder))
            {
                return entries;
            }

            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { MusicFolder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                if (clip != null)
                {
                    entries.Add(new MusicLibrary.Entry { Key = Path.GetFileNameWithoutExtension(path), Clip = clip });
                }
            }

            entries.Sort((a, b) => string.CompareOrdinal(a.Key, b.Key));
            return entries;
        }
    }

    /// <summary>
    /// Assets/Audio/Music の曲が増減したら、曲の一覧を作り直す。
    /// 曲は長いので、読み込み方を「少しずつ読む（Streaming）」にそろえる（メモリを食わないように）。
    /// </summary>
    internal sealed class MusicLibraryPostprocessor : AssetPostprocessor
    {
        private static bool _scheduled;

        private void OnPreprocessAudio()
        {
            if (!MusicLibraryBuilder.IsMusic(assetPath))
            {
                return;
            }

            var importer = (AudioImporter)assetImporter;
            var settings = importer.defaultSampleSettings;
            settings.loadType = AudioClipLoadType.Streaming;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.7f;
            importer.defaultSampleSettings = settings;
            importer.loadInBackground = true;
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
                MusicLibraryBuilder.Rebuild();
            };
        }

        private static bool Touches(string[] paths)
        {
            foreach (var path in paths)
            {
                if (MusicLibraryBuilder.IsMusic(path))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
