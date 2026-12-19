using System.Collections;
using JeanKenChan.Core.Dialogue;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Video;

namespace JeanKenChan.Game.Dialogue
{
    /// <summary>
    /// 会話の途中で映像を流す（ノードの "movie"。handoff 81）。
    /// 会話の窓を隠して、StreamingAssets/Movies の映像を全画面で流す。最初の1フレームが出るまでは黒。
    /// 終わったら、または決定キー・クリックで次のノードへ（timePass と同じ進め方）。曲は止めない。
    /// </summary>
    public sealed partial class DialogueScreen
    {
        /// <summary>出はじめのクリックを、前のセリフのクリックの続きとして飛ばさないための時間。</summary>
        private const float MovieSkipGuardSeconds = 0.4f;

        /// <summary>映像が読めないときなどに、待ちつづけないための上限（秒）。</summary>
        private const float MovieMaxSeconds = 120f;

        private VisualElement _movieBack;
        private VisualElement _movieImage;
        private VideoPlayer _video;
        private RenderTexture _movieTexture;

        private IEnumerator RunMovie(DialogueNode node)
        {
            _switching = true;
            var player = _player;
            BuildMovieParts();

            SetVisible(_window, false);
            SetVisible(_choices, false);
            SetVisible(_portrait, false);
            SetVisible(_nextIndicator, false);
            _movieImage.style.opacity = 0f;
            SetVisible(_movieBack, true);

            var finished = false;
            VideoPlayer.EventHandler onEnd = _ => finished = true;
            VideoPlayer.ErrorEventHandler onError = (_, message) =>
            {
                Debug.LogWarning("[映像] " + node.Movie + " を流せない：" + message);
                finished = true;
            };
            _video.loopPointReached += onEnd;
            _video.errorReceived += onError;
            _video.url = System.IO.Path.Combine(Application.streamingAssetsPath, DialogueNode.MoviePath(node.Movie));
            _video.Prepare();

            var skip = false;
            var shown = false;
            for (var t = 0f; !finished && !skip && t < MovieMaxSeconds; t += Time.unscaledDeltaTime)
            {
                _onNoticeClicked = t < MovieSkipGuardSeconds ? null : () => skip = true;
                if (_video.isPrepared && !_video.isPlaying && !shown)
                {
                    _video.Play();
                }

                // 最初の1フレームが出てから絵を見せる（それまでは黒）
                if (!shown && _video.isPlaying && _video.frame > 0)
                {
                    shown = true;
                    _movieImage.style.opacity = 1f;
                }

                yield return null;
            }

            _onNoticeClicked = null;
            _video.loopPointReached -= onEnd;
            _video.errorReceived -= onError;
            _video.Stop();
            SetVisible(_movieBack, false);
            _switching = false;
            if (_player == player && player.Current == node)
            {
                player.Advance();
                Render();
            }
        }

        private void BuildMovieParts()
        {
            if (_movieBack != null)
            {
                return;
            }

            _movieTexture = new RenderTexture(1920, 1080, 0, RenderTextureFormat.ARGB32)
            {
                name = "dialogue_movie",
                hideFlags = HideFlags.DontSave,
            };
            _movieTexture.Create();

            _video = gameObject.AddComponent<VideoPlayer>();
            _video.playOnAwake = false;
            _video.isLooping = false;
            _video.source = VideoSource.Url;
            _video.renderMode = VideoRenderMode.RenderTexture;
            _video.targetTexture = _movieTexture;
            _video.audioOutputMode = VideoAudioOutputMode.None; // 映像は音なし。曲はそのまま流す
            _video.skipOnDrop = true;

            _movieBack = new VisualElement { name = "dialogue-movie", pickingMode = PickingMode.Ignore };
            _movieBack.style.position = Position.Absolute;
            _movieBack.style.left = 0;
            _movieBack.style.top = 0;
            _movieBack.style.right = 0;
            _movieBack.style.bottom = 0;
            _movieBack.style.backgroundColor = Color.black;

            _movieImage = new VisualElement { pickingMode = PickingMode.Ignore };
            _movieImage.style.position = Position.Absolute;
            _movieImage.style.left = 0;
            _movieImage.style.top = 0;
            _movieImage.style.right = 0;
            _movieImage.style.bottom = 0;
            _movieImage.style.backgroundImage = Background.FromRenderTexture(_movieTexture);
            _movieImage.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
            _movieBack.Add(_movieImage);

            _screen.Add(_movieBack);
            SetVisible(_movieBack, false);
        }
    }
}
