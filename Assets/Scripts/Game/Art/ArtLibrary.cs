using System;
using System.Collections.Generic;
using UnityEngine;

namespace JeanKenChan.Game.Art
{
    /// <summary>
    /// Assets/Art の立ち絵と背景を、ファイル名で引けるようにした一覧。
    /// 中身はエディタが自動で作り直す（画像を足したり消したりすると更新される）ので、手で編集しない。
    ///
    /// ファイル名の決まり:
    /// - 立ち絵: Art/Characters/&lt;キャラID&gt;/&lt;キャラID&gt;_&lt;表情&gt;.png
    /// - 背景:   Art/Backgrounds/&lt;行き先ID&gt;.png
    /// - アーツの絵: Art/UI/Arts/art_&lt;アーツの id&gt;.png（ジャケッチの右の詳細。2026-12-08）
    /// </summary>
    public sealed class ArtLibrary : ScriptableObject
    {
        public const string DefaultExpression = "normal";

        [Serializable]
        public struct Entry
        {
            public string Key;
            public Texture2D Texture;
        }

        [SerializeField]
        private List<Entry> _characters = new List<Entry>();

        [SerializeField]
        private List<Entry> _backgrounds = new List<Entry>();

        [SerializeField]
        private List<Entry> _arts = new List<Entry>();

        private Dictionary<string, Texture2D> _characterIndex;
        private Dictionary<string, Texture2D> _backgroundIndex;
        private Dictionary<string, Texture2D> _artIndex;

        public int CharacterCount => _characters.Count;

        public int BackgroundCount => _backgrounds.Count;

        public int ArtsPictureCount => _arts.Count;

        /// <summary>アーツの絵（art_〈id〉）。無ければ null。</summary>
        public Texture2D ArtsPicture(string artId)
        {
            if (string.IsNullOrEmpty(artId))
            {
                return null;
            }

            var index = _artIndex ??= BuildIndex(_arts);
            return index.TryGetValue("art_" + artId, out var texture) ? texture : null;
        }

        /// <summary>エディタからアーツの絵を差し替える（自動生成用）。</summary>
        public void ReplaceArtsPictures(IEnumerable<Entry> arts)
        {
            _arts = new List<Entry>(arts);
            _artIndex = null;
        }

        /// <summary>その表情の絵だけ（通常顔で代わりにしない）。無ければ null。ちびの特訓のコマなどに使う。</summary>
        public Texture2D CharacterExact(string characterId, string expression)
        {
            if (string.IsNullOrEmpty(characterId) || string.IsNullOrEmpty(expression))
            {
                return null;
            }

            var index = _characterIndex ??= BuildIndex(_characters);
            return index.TryGetValue(characterId + "_" + expression, out var texture) ? texture : null;
        }

        /// <summary>立ち絵。その表情が無ければ通常顔、それも無ければ null。</summary>
        public Texture2D Character(string characterId, string expression)
        {
            if (string.IsNullOrEmpty(characterId))
            {
                return null;
            }

            var index = _characterIndex ??= BuildIndex(_characters);
            if (!string.IsNullOrEmpty(expression) &&
                index.TryGetValue(characterId + "_" + expression, out var texture))
            {
                return texture;
            }

            return index.TryGetValue(characterId + "_" + DefaultExpression, out var fallback) ? fallback : null;
        }

        /// <summary>背景。無ければ null。夜の版（〇〇_night）が無いときは昼の版を返す。</summary>
        public Texture2D Background(string placeId)
        {
            if (string.IsNullOrEmpty(placeId))
            {
                return null;
            }

            var index = _backgroundIndex ??= BuildIndex(_backgrounds);
            if (index.TryGetValue(placeId, out var texture))
            {
                return texture;
            }

            const string night = "_night";
            return placeId.EndsWith(night, StringComparison.Ordinal) &&
                   index.TryGetValue(placeId.Substring(0, placeId.Length - night.Length), out var day)
                ? day
                : null;
        }

        /// <summary>エディタから中身を差し替える（自動生成用）。</summary>
        public void Replace(IEnumerable<Entry> characters, IEnumerable<Entry> backgrounds)
        {
            _characters = new List<Entry>(characters);
            _backgrounds = new List<Entry>(backgrounds);
            _characterIndex = null;
            _backgroundIndex = null;
        }

        private void OnValidate()
        {
            _characterIndex = null;
            _backgroundIndex = null;
            _artIndex = null;
        }

        private static Dictionary<string, Texture2D> BuildIndex(List<Entry> entries)
        {
            var index = new Dictionary<string, Texture2D>(StringComparer.Ordinal);
            foreach (var entry in entries)
            {
                if (!string.IsNullOrEmpty(entry.Key) && entry.Texture != null)
                {
                    index[entry.Key] = entry.Texture;
                }
            }

            return index;
        }
    }
}
