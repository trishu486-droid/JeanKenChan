using System;
using System.Collections.Generic;
using UnityEngine;

namespace JeanKenChan.Game.Audio
{
    /// <summary>
    /// Assets/Audio/Music の曲を、id（ファイル名）で引けるようにした一覧。
    /// 中身はエディタが自動で作り直す（曲を足したり消したりすると更新される）ので、手で編集しない。
    ///
    /// ファイル名の決まり: Audio/Music/&lt;曲ID&gt;.mp3（id は <see cref="JeanKenChan.Core.Progress.MusicIds"/>）
    /// </summary>
    public sealed class MusicLibrary : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public string Key;
            public AudioClip Clip;
        }

        [SerializeField]
        private List<Entry> _tracks = new List<Entry>();

        private Dictionary<string, AudioClip> _index;

        public int Count => _tracks.Count;

        /// <summary>曲。無ければ null。</summary>
        public AudioClip Track(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }

            if (_index == null)
            {
                _index = new Dictionary<string, AudioClip>();
                foreach (var entry in _tracks)
                {
                    if (!string.IsNullOrEmpty(entry.Key) && entry.Clip != null)
                    {
                        _index[entry.Key] = entry.Clip;
                    }
                }
            }

            return _index.TryGetValue(id, out var clip) ? clip : null;
        }

        /// <summary>エディタから中身を入れ替える。</summary>
        public void Replace(List<Entry> tracks)
        {
            _tracks = tracks ?? new List<Entry>();
            _index = null;
        }
    }
}
