using System;
using System.Collections.Generic;
using UnityEngine;

namespace JeanKenChan.Game.Audio
{
    /// <summary>
    /// 効果音（Assets/Audio/SE）と背景の音（Assets/Audio/Ambience）を、id（ファイル名）で引けるようにした一覧。
    /// 中身はエディタが自動で作り直す（音を足したり消したりすると更新される）ので、手で編集しない。
    ///
    /// ファイル名の決まり: Audio/SE/&lt;id&gt;.wav、Audio/Ambience/&lt;id&gt;.ogg（id は <see cref="JeanKenChan.Core.Progress.SeIds"/>）
    /// </summary>
    public sealed class SeLibrary : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public string Key;
            public AudioClip Clip;
        }

        [SerializeField]
        private List<Entry> _effects = new List<Entry>();

        [SerializeField]
        private List<Entry> _ambience = new List<Entry>();

        private Dictionary<string, AudioClip> _effectIndex;
        private Dictionary<string, AudioClip> _ambienceIndex;

        public int EffectCount => _effects.Count;

        public int AmbienceCount => _ambience.Count;

        /// <summary>効果音。無ければ null。</summary>
        public AudioClip Effect(string id)
        {
            return Find(_effects, ref _effectIndex, id);
        }

        /// <summary>背景の音（ループ）。無ければ null。</summary>
        public AudioClip Ambience(string id)
        {
            return Find(_ambience, ref _ambienceIndex, id);
        }

        /// <summary>エディタから中身を入れ替える。</summary>
        public void Replace(List<Entry> effects, List<Entry> ambience)
        {
            _effects = effects ?? new List<Entry>();
            _ambience = ambience ?? new List<Entry>();
            _effectIndex = null;
            _ambienceIndex = null;
        }

        private static AudioClip Find(List<Entry> entries, ref Dictionary<string, AudioClip> index, string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }

            if (index == null)
            {
                index = new Dictionary<string, AudioClip>();
                foreach (var entry in entries)
                {
                    if (!string.IsNullOrEmpty(entry.Key) && entry.Clip != null)
                    {
                        index[entry.Key] = entry.Clip;
                    }
                }
            }

            return index.TryGetValue(id, out var clip) ? clip : null;
        }
    }
}
