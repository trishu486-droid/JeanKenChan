using System.Collections.Generic;
using JeanKenChan.Core.Progress;
using UnityEngine;

namespace JeanKenChan.Game.Audio
{
    /// <summary>
    /// 効果音（SE）と背景の音（環境音）を鳴らす。<see cref="MusicPlayer"/> と同じく、シーンに1つ置く。
    /// どの画面からでも鳴らせるように、static の <see cref="Play"/> などで呼ぶ（シーンに無ければ何もしない）。
    /// - 音が無い id ならエラーにせず鳴らさない
    /// - 同じ音が同じフレームに重なったら1回にする
    /// - 音量（<see cref="Volume"/>）は曲とは別。保存される（タイトルの「設定」で変える）。背景の音もこの音量
    /// - 会話の効果音（<see cref="PlayCue"/>）のうち長いもの（足音など）は、次のセリフで <see cref="FadeOutCue"/> して止められる
    /// - ループ（<see cref="PlayLoop"/>）は LIME の呼び出し音など。止めるまで鳴り続ける
    /// - 背景の音（<see cref="PlayAmbience"/>）はループ。違う音に変わるときと止めるときは短くフェード
    /// </summary>
    public sealed class SePlayer : MonoBehaviour
    {
        private const string VolumeKey = "jkc.se_volume";
        private const float DefaultVolume = 0.8f;

        /// <summary>これより長い会話の効果音は、次のセリフに進んだら止める（秒）。</summary>
        private const float LongCueSeconds = 3f;

        [SerializeField]
        private SeLibrary _library;

        [Tooltip("背景の音を切り替える・止めるときのフェードの長さ（秒）")]
        [SerializeField]
        private float _ambienceFadeSeconds = 0.8f;

        [Tooltip("長い会話の効果音を、次のセリフで止めるときのフェードの長さ（秒）")]
        [SerializeField]
        private float _cueFadeSeconds = 0.3f;

        private readonly Dictionary<string, int> _playedFrame = new Dictionary<string, int>();

        private AudioSource _oneShot;
        private AudioSource _cue;
        private AudioSource _loop;

        // 背景の音は2つを交互に使い、片方を消しながらもう片方を上げる
        private readonly AudioSource[] _ambience = new AudioSource[2];
        private readonly string[] _ambienceIds = new string[2];
        private readonly float[] _ambienceWeights = new float[2];
        private int _ambienceActive;
        private bool _ambienceOn;

        private float _cueWeight = 1f;
        private bool _cueFading;
        private float _volume = -1f;

        /// <summary>シーンにある SePlayer（無ければ null）。</summary>
        public static SePlayer Instance { get; private set; }

        public SeLibrary Library => _library;

        /// <summary>今流している背景の音の id（何も流していなければ null）。</summary>
        public string CurrentAmbienceId => _ambienceOn ? _ambienceIds[_ambienceActive] : null;

        /// <summary>効果音の音量（0〜1）。変えると保存される（タイトルの「設定」で変える）。</summary>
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

        // ---- どこからでも呼べる入口（シーンに SePlayer が無ければ何もしない） ----

        /// <summary>その id の効果音があるか（まだ音のファイルが無い id の代わりを選ぶため）。</summary>
        public static bool Has(string id)
        {
            return Instance != null && Instance.Library != null && Instance.Library.Effect(id) != null;
        }

        /// <summary>効果音を1回鳴らす。</summary>
        public static void Play(string id)
        {
            if (Instance != null)
            {
                Instance.PlayEffect(id);
            }
        }

        /// <summary>
        /// 会話のノードの効果音を鳴らす。長い音（<see cref="LongCueSeconds"/> 秒より長い）は、
        /// 次のセリフで <see cref="FadeOutCue"/> できるように別に鳴らす。
        /// </summary>
        public static void PlayCue(string id)
        {
            if (Instance != null)
            {
                Instance.PlayCueEffect(id);
            }
        }

        /// <summary>長い会話の効果音が鳴っていたら、短くフェードして止める。</summary>
        public static void FadeOutCue()
        {
            if (Instance != null && Instance._cue != null && Instance._cue.isPlaying)
            {
                Instance._cueFading = true;
            }
        }

        /// <summary>効果音をループで鳴らす（LIME の呼び出し音など）。<see cref="StopLoop"/> で止める。</summary>
        public static void PlayLoop(string id)
        {
            if (Instance != null)
            {
                Instance.PlayLoopEffect(id);
            }
        }

        /// <summary>ループの効果音を止める。</summary>
        public static void StopLoop()
        {
            if (Instance != null && Instance._loop != null)
            {
                Instance._loop.Stop();
            }
        }

        /// <summary>
        /// 背景の音をループで流す。<see cref="SeIds.AmbienceStop"/>（"none"）なら止める。
        /// 同じ音なら流し直さない。音が無い id なら今の音のまま。
        /// </summary>
        public static void PlayAmbience(string id)
        {
            if (Instance != null)
            {
                Instance.PlayAmbienceTrack(id);
            }
        }

        /// <summary>背景の音を短くフェードして止める。</summary>
        public static void StopAmbience()
        {
            if (Instance != null)
            {
                Instance.StopAmbienceTrack();
            }
        }

        // ---- 中身 ----

        private void Awake()
        {
            Instance = this;
            EnsureSources();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void PlayEffect(string id)
        {
            var clip = Clip(id);
            if (clip == null || !FirstThisFrame(id))
            {
                return;
            }

            _oneShot.PlayOneShot(clip);
        }

        private void PlayCueEffect(string id)
        {
            var clip = Clip(id);
            if (clip == null)
            {
                return;
            }

            if (clip.length <= LongCueSeconds)
            {
                PlayEffect(id);
                return;
            }

            if (!FirstThisFrame(id))
            {
                return;
            }

            _cue.Stop();
            _cue.clip = clip;
            _cueWeight = 1f;
            _cueFading = false;
            ApplyVolumes();
            _cue.Play();
        }

        private void PlayLoopEffect(string id)
        {
            var clip = Clip(id);
            if (clip == null)
            {
                return;
            }

            if (_loop.clip == clip && _loop.isPlaying)
            {
                return;
            }

            _loop.Stop();
            _loop.clip = clip;
            _loop.Play();
        }

        private void PlayAmbienceTrack(string id)
        {
            EnsureSources();
            if (string.IsNullOrEmpty(id))
            {
                return;
            }

            if (id == SeIds.AmbienceStop)
            {
                StopAmbienceTrack();
                return;
            }

            // 同じ音なら流し直さない（消えかけていたら、そのまま上げ直す）
            if (id == _ambienceIds[_ambienceActive] && _ambience[_ambienceActive].isPlaying)
            {
                _ambienceOn = true;
                return;
            }

            var clip = _library != null ? _library.Ambience(id) : null;
            if (clip == null)
            {
                Debug.Log("背景の音「" + id + "」はまだ無いので、鳴らしません");
                return;
            }

            var next = 1 - _ambienceActive;
            if (_ambienceIds[next] != id || !_ambience[next].isPlaying)
            {
                // 消えかけの音が同じなら、そのまま上げ直す（頭から流し直さない）
                var source = _ambience[next];
                source.Stop();
                source.clip = clip;
                source.time = 0f;
                _ambienceWeights[next] = 0f;
                source.Play();
                _ambienceIds[next] = id;
            }

            _ambienceActive = next;
            _ambienceOn = true;
            ApplyVolumes();
        }

        private void StopAmbienceTrack()
        {
            // Update で 0 まで下げてから止める
            _ambienceOn = false;
        }

        private void Update()
        {
            var ambienceStep = _ambienceFadeSeconds > 0f ? Time.unscaledDeltaTime / _ambienceFadeSeconds : 1f;
            for (var i = 0; i < _ambience.Length; i++)
            {
                var playing = _ambienceOn && i == _ambienceActive;
                _ambienceWeights[i] = Mathf.MoveTowards(_ambienceWeights[i], playing ? 1f : 0f, ambienceStep);
                if (!playing && _ambienceWeights[i] <= 0f && _ambience[i].isPlaying)
                {
                    _ambience[i].Stop();
                    _ambienceIds[i] = null;
                }
            }

            if (_cueFading)
            {
                var cueStep = _cueFadeSeconds > 0f ? Time.unscaledDeltaTime / _cueFadeSeconds : 1f;
                _cueWeight = Mathf.MoveTowards(_cueWeight, 0f, cueStep);
                if (_cueWeight <= 0f)
                {
                    _cue.Stop();
                    _cueFading = false;
                    _cueWeight = 1f;
                }
            }

            ApplyVolumes();
        }

        private AudioClip Clip(string id)
        {
            EnsureSources();
            if (string.IsNullOrEmpty(id) || _library == null)
            {
                return null;
            }

            return _library.Effect(id);
        }

        /// <summary>同じ音を同じフレームに2回鳴らさない。はじめてなら true。</summary>
        private bool FirstThisFrame(string id)
        {
            var frame = Time.frameCount;
            if (_playedFrame.TryGetValue(id, out var last) && last == frame)
            {
                return false;
            }

            _playedFrame[id] = frame;
            return true;
        }

        private void EnsureSources()
        {
            if (_oneShot != null)
            {
                return;
            }

            _oneShot = NewSource(false);
            _cue = NewSource(false);
            _loop = NewSource(true);
            for (var i = 0; i < _ambience.Length; i++)
            {
                _ambience[i] = NewSource(true);
                _ambienceWeights[i] = 0f;
            }

            ApplyVolumes();
        }

        private AudioSource NewSource(bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            return source;
        }

        private void ApplyVolumes()
        {
            if (_oneShot == null)
            {
                return;
            }

            var volume = Volume;
            _oneShot.volume = volume;
            _loop.volume = volume;
            _cue.volume = volume * _cueWeight;
            for (var i = 0; i < _ambience.Length; i++)
            {
                _ambience[i].volume = volume * _ambienceWeights[i];
            }
        }

    }
}
