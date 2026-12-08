using JeanKenChan.Core.Progress;
using UnityEngine;

namespace JeanKenChan.Game.Audio
{
    /// <summary>
    /// 曲（BGM）を流す。
    /// - 同じ曲を頼まれたら流し直さない
    /// - 曲が無い id を頼まれたら、エラーにせず今の曲をそのまま流す（無音にもしない）
    /// - 違う曲に変わるときは短くクロスフェードする。曲はまるごとループ
    /// - 音量（<see cref="Volume"/>）は保存される。設定画面ができたらここにつなぐ
    /// </summary>
    public sealed class MusicPlayer : MonoBehaviour
    {
        private const string VolumeKey = "jkc.music_volume";
        private const float DefaultVolume = 0.8f;

        [SerializeField]
        private MusicLibrary _library;

        [Tooltip("曲を切り替えるときのフェードの長さ（秒）")]
        [SerializeField]
        private float _fadeSeconds = 0.8f;

        // 2つを交互に使い、片方を消しながらもう片方を上げる
        private readonly AudioSource[] _sources = new AudioSource[2];
        private readonly string[] _ids = new string[2];
        private readonly float[] _weights = new float[2];
        private int _active;
        private float _volume = -1f;

        public MusicLibrary Library => _library;

        /// <summary>今流している曲の id（何も流していなければ null）。</summary>
        public string CurrentId => _ids[_active];

        /// <summary>今流している曲（フェードで消えていく曲は含まない）。</summary>
        public AudioSource CurrentSource => _sources[_active];

        /// <summary>曲の音量（0〜1）。変えると保存される（タイトルの「設定」で変える）。</summary>
        public float Volume
        {
            get
            {
                if (_volume < 0f)
                {
                    _volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, DefaultVolume));
                }

                return _volume;
            }
            set
            {
                _volume = Mathf.Clamp01(value);

                // 開発ビルドの自動撮影（-jkc-capture）では、ふだんの設定を変えないように保存しない
                if (!(Debug.isDebugBuild && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-jkc-capture") >= 0))
                {
                    PlayerPrefs.SetFloat(VolumeKey, _volume);
                    PlayerPrefs.Save();
                }

                ApplyVolumes();
            }
        }

        /// <summary>
        /// 曲を流す。同じ曲なら何もしない。曲が無い id なら今の曲を流し続ける。
        /// </summary>
        /// <returns>その曲が流れている（流れ始めた）なら true。曲が無くて今の曲のままなら false。</returns>
        public bool Play(string id)
        {
            EnsureSources();
            if (string.IsNullOrEmpty(id))
            {
                return false;
            }

            if (id == _ids[_active] && _sources[_active].isPlaying)
            {
                return true;
            }

            var clip = _library != null ? _library.Track(id) : null;
            if (clip == null)
            {
                Debug.Log("曲「" + id + "」はまだ無いので、今の曲（" + (CurrentId ?? "なし") + "）のまま流します");
                return false;
            }

            var next = 1 - _active;
            if (_ids[next] != id || !_sources[next].isPlaying)
            {
                // 消えかけの曲が同じなら、そのまま上げ直す（頭から流し直さない）
                var source = _sources[next];
                source.Stop();
                source.clip = clip;
                source.time = 0f;
                source.loop = !IsOneShot(id);
                _weights[next] = 0f;
                source.Play();
                _ids[next] = id;
            }

            _active = next;

            // 何も流れていなければフェードせずにすぐ始める
            if (!_sources[1 - _active].isPlaying)
            {
                _weights[_active] = 1f;
            }

            ApplyVolumes();
            return true;
        }

        /// <summary>ループしない曲（ゲームオーバー・エンディング。2026-12-08）。最後まで流れたら止まる。</summary>
        public static bool IsOneShot(string id) => id == MusicIds.GameOver || id == MusicIds.Ending;

        private void Awake()
        {
            EnsureSources();
        }

        private void Update()
        {
            var step = _fadeSeconds > 0f ? Time.unscaledDeltaTime / _fadeSeconds : 1f;
            for (var i = 0; i < _sources.Length; i++)
            {
                var target = i == _active ? 1f : 0f;
                _weights[i] = Mathf.MoveTowards(_weights[i], target, step);
                if (i != _active && _weights[i] <= 0f && _sources[i].isPlaying)
                {
                    _sources[i].Stop();
                    _ids[i] = null;
                }
            }

            ApplyVolumes();
        }

        private void EnsureSources()
        {
            if (_sources[0] != null)
            {
                return;
            }

            for (var i = 0; i < _sources.Length; i++)
            {
                var source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = true;
                source.spatialBlend = 0f;
                source.volume = 0f;
                _sources[i] = source;
            }
        }

        private void ApplyVolumes()
        {
            if (_sources[0] == null)
            {
                return;
            }

            for (var i = 0; i < _sources.Length; i++)
            {
                _sources[i].volume = _weights[i] * Volume;
            }
        }
    }
}
