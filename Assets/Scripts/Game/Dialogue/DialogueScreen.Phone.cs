using System.Collections;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Progress;
using JeanKenChan.Game.Audio;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Dialogue
{
    /// <summary>
    /// LIME の電話（decisions.md「LIME の通話の見せ方」）。まん中より少し上に、白い縁の枠に入れたスマホ（UI/lime_phone.png）を
    /// 通話のあいだずっと出す。画面の中身（緑の帯・丸いアイコン・名前・状態・ボタン）はここで描く。立ち絵は出さない。
    ///   - かかってくる：ノードの "call" で枠が出て、スマホが震えながら呼び出し（se_lime_call をループ）。「着信中…」と緑・赤のボタン。
    ///     決定キー・クリックで緑のボタンが押され、出た音（se_lime_answer）→「通話中 00:00」、ボタンは赤だけ → 次のセリフへ
    ///   - かける（<see cref="Play"/> の outgoingCall）：「発信中…」で呼び出し、<see cref="DialRingSeconds"/> 秒で相手が出る（決定キーで早く出る）。ボタンは赤だけ
    ///   - "call": "end" のノード、または通話中のまま会話が終わったら、切れた音（se_lime_hangup）と「通話終了」→ 枠をしまう
    /// アイコンは相手の立ち絵の顔を切り抜き、セリフの表情に合わせて替える。
    /// </summary>
    public sealed partial class DialogueScreen
    {
        /// <summary>かける電話で、相手が出るまでの秒数。</summary>
        public const float DialRingSeconds = 1.5f;

        /// <summary>緑のボタンを押してから次のセリフに進むまでの秒数。</summary>
        private const float AnswerPushSeconds = 0.3f;

        /// <summary>「通話終了」を出してから枠をしまうまでの秒数。</summary>
        private const float HangUpHoldSeconds = 0.55f;

        /// <summary>スマホの絵（836x1678）の高さ。枠の内側の 93%。</summary>
        private const float PhoneImageAspect = 836f / 1678f;

        private static readonly Color LimeGreen = Rgba(47, 191, 113);
        private static readonly Color LimeRed = Rgba(232, 66, 79);

        private FramedPanel _phonePanel;
        private VisualElement _phone;
        private VisualElement _phoneAvatarRing;
        private VisualElement _phoneAvatar;
        private Label _phoneName;
        private Label _phoneStatus;
        private Label _phoneBarRight;
        private VisualElement _phoneAnswer;
        private VisualElement _phoneHangUp;

        private bool _nextCallOutgoing;
        private bool _callOutgoing;
        private bool _ringing;
        private bool _answering;
        private bool _talking;
        private float _ringStarted;
        private float _talkStarted;
        private Coroutine _hangUpRoutine;

        /// <summary>スマホの枠を出している（切れたあとの「通話終了」でしまうまでを含む）。</summary>
        public bool IsPhoneShowing => _phonePanel != null && _phonePanel.Root.style.display != DisplayStyle.None;

        /// <summary>ノードの <see cref="DialogueStage"/> を見て、電話を出す・切る・アイコンの表情を替える。</summary>
        private void ShowCall()
        {
            if (_stage.CallStarted)
            {
                StartCall(_stage.CallerId, _nextCallOutgoing);
                _nextCallOutgoing = false;
            }
            else if (_stage.CallEnded)
            {
                EndCall();
            }

            if (_stage.InCall)
            {
                SetCallerFace(_stage.CallerId, _stage.CallerExpression);
            }
        }

        /// <summary>
        /// 呼び出し中に決定キー・クリックが押されたときの処理。押されたのを使ったら true（会話は進めない）。
        /// かかってきた電話は出てから次のセリフへ、かけた電話は相手が出るだけ。
        /// </summary>
        private bool HandleCallInput()
        {
            if (_answering)
            {
                return true;
            }

            if (!_ringing)
            {
                return false;
            }

            if (_callOutgoing)
            {
                Answer();
                return true;
            }

            StartCoroutine(AnswerThenAdvance());
            return true;
        }

        private IEnumerator AnswerThenAdvance()
        {
            _answering = true;
            _phoneAnswer.style.scale = new Scale(new Vector3(0.8f, 0.8f, 1f));
            Answer();
            for (var t = 0f; t < AnswerPushSeconds; t += Time.unscaledDeltaTime)
            {
                yield return null;
            }

            _answering = false;
            if (_player != null && !_player.IsFinished && !_player.IsWaitingForChoice)
            {
                _player.Advance();
                Render();
            }
        }

        private void StartCall(string callerId, bool outgoing)
        {
            BuildPhoneParts();
            if (_hangUpRoutine != null)
            {
                StopCoroutine(_hangUpRoutine);
                _hangUpRoutine = null;
            }

            _callOutgoing = outgoing;
            _ringing = true;
            _answering = false;
            _talking = false;
            _ringStarted = Time.unscaledTime;
            _phoneName.text = _database != null ? _database.SpeakerName(callerId) ?? callerId : callerId;
            _phoneStatus.text = outgoing ? "発信中…" : "着信中…";
            _phoneBarRight.text = "音声通話";
            _phoneAnswer.style.scale = Scale.None();
            _phoneAnswer.style.translate = new Translate(0, 0);
            SetVisible(_phoneAnswer, !outgoing);
            SetVisible(_phoneHangUp, true);
            SetVisible(_portrait, false);
            SePlayer.PlayLoop(SeIds.LimeCall);
            StartCoroutine(_phonePanel.PopIn());
        }

        private void Answer()
        {
            if (!_ringing)
            {
                return;
            }

            _ringing = false;
            _talking = true;
            _talkStarted = Time.unscaledTime;
            SePlayer.StopLoop();
            SePlayer.Play(SeIds.LimeAnswer);
            _phone.style.rotate = new Rotate(0);
            _phoneAvatarRing.style.scale = Scale.None();
            SetVisible(_phoneAnswer, false);
            UpdateTalkTime();
        }

        /// <summary>電話を切る：切れた音と「通話終了」を少し見せてから、枠をしまう。</summary>
        private void EndCall()
        {
            if (!IsPhoneShowing || _hangUpRoutine != null)
            {
                return;
            }

            _ringing = false;
            _answering = false;
            _talking = false;
            SePlayer.StopLoop();
            SePlayer.Play(SeIds.LimeHangup);
            _phone.style.rotate = new Rotate(0);
            _phoneAvatarRing.style.scale = Scale.None();
            _phoneStatus.text = "通話終了";
            SetVisible(_phoneAnswer, false);
            SetVisible(_phoneHangUp, false);
            _hangUpRoutine = StartCoroutine(CloseCallPanel());
        }

        private IEnumerator CloseCallPanel()
        {
            for (var t = 0f; t < HangUpHoldSeconds; t += Time.unscaledDeltaTime)
            {
                yield return null;
            }

            yield return _phonePanel.PopOut();
            _hangUpRoutine = null;
        }

        /// <summary>電話の表示をすぐに消す（新しい会話・場面の片付け）。鳴っている呼び出し音も止める。</summary>
        private void HidePhone()
        {
            if (_phonePanel == null)
            {
                return;
            }

            if (_ringing)
            {
                SePlayer.StopLoop();
            }

            if (_hangUpRoutine != null)
            {
                StopCoroutine(_hangUpRoutine);
                _hangUpRoutine = null;
            }

            _ringing = false;
            _answering = false;
            _talking = false;
            _phonePanel.Hide();
        }

        /// <summary>呼び出しの震え・アイコンの波・緑のボタンの弾み、通話時間（Update から毎フレーム）。</summary>
        private void AnimatePhone()
        {
            if (_phonePanel == null)
            {
                return;
            }

            if (_ringing)
            {
                var t = Time.unscaledTime - _ringStarted;

                // 0.11 秒で 左右に 2.6 度ずつ震える
                _phone.style.rotate = new Rotate(2.6f * Mathf.Sin(t / 0.11f * Mathf.PI * 2f));
                var pulse = 1f + 0.08f * Mathf.Sin(t * Mathf.PI * 2f);
                _phoneAvatarRing.style.scale = new Scale(new Vector3(pulse, pulse, 1f));
                if (!_answering)
                {
                    _phoneAnswer.style.translate = new Translate(0, -10f * Mathf.Abs(Mathf.Sin(t / 0.5f * Mathf.PI)));
                }

                if (_callOutgoing && t >= DialRingSeconds)
                {
                    Answer();
                }
            }

            if (_talking)
            {
                UpdateTalkTime();
            }
        }

        private void UpdateTalkTime()
        {
            var seconds = Mathf.FloorToInt(Time.unscaledTime - _talkStarted);
            _phoneStatus.text = "通話中 " + (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
        }

        private void SetCallerFace(string callerId, string expression)
        {
            var texture = _art != null ? _art.Character(callerId, expression) : null;
            _phoneAvatar.style.backgroundImage = texture != null ? new StyleBackground(texture) : StyleKeyword.None;
        }

        /// <summary>スマホの枠と画面の中身を作る（はじめて使うときに1回）。会話の欄より奥、背景より手前。</summary>
        private void BuildPhoneParts()
        {
            if (_phonePanel != null)
            {
                return;
            }

            _phonePanel = FramedPanel.Portrait();
            _phonePanel.Content.style.backgroundImage = new StyleBackground(FrameGradient());

            var phoneHeight = Mathf.Round(_phonePanel.InnerHeight * 0.93f);
            var phoneWidth = Mathf.Round(phoneHeight * PhoneImageAspect);
            _phone = new VisualElement { pickingMode = PickingMode.Ignore };
            _phone.AddToClassList("dlg-phone");
            _phone.style.width = phoneWidth;
            _phone.style.height = phoneHeight;
            _phone.style.marginLeft = -phoneWidth / 2f;
            _phone.style.marginTop = -phoneHeight / 2f;
            _phonePanel.Content.Add(_phone);

            var image = new VisualElement { pickingMode = PickingMode.Ignore };
            image.AddToClassList("dlg-phone-image");
            _phone.Add(image);

            // 絵の白い画面の位置（幅の 5.3%〜94.3%、高さの 2.6%〜97%）
            var screen = new VisualElement { pickingMode = PickingMode.Ignore };
            screen.AddToClassList("dlg-phone-screen");
            _phone.Add(screen);

            var bar = new VisualElement { pickingMode = PickingMode.Ignore };
            bar.AddToClassList("dlg-phone-bar");
            var barLeft = new Label("LIME") { pickingMode = PickingMode.Ignore };
            barLeft.AddToClassList("dlg-phone-bar-title");
            bar.Add(barLeft);
            _phoneBarRight = new Label { pickingMode = PickingMode.Ignore };
            _phoneBarRight.AddToClassList("dlg-phone-bar-sub");
            bar.Add(_phoneBarRight);
            screen.Add(bar);

            var who = new VisualElement { pickingMode = PickingMode.Ignore };
            who.AddToClassList("dlg-phone-who");
            _phoneAvatarRing = new VisualElement { pickingMode = PickingMode.Ignore };
            _phoneAvatarRing.AddToClassList("dlg-phone-avatar-ring");
            _phoneAvatar = new VisualElement { pickingMode = PickingMode.Ignore };
            _phoneAvatar.AddToClassList("dlg-phone-avatar");
            _phoneAvatarRing.Add(_phoneAvatar);
            who.Add(_phoneAvatarRing);
            _phoneName = new Label { pickingMode = PickingMode.Ignore };
            _phoneName.AddToClassList("dlg-phone-name");
            who.Add(_phoneName);
            _phoneStatus = new Label { pickingMode = PickingMode.Ignore };
            _phoneStatus.AddToClassList("dlg-phone-status");
            who.Add(_phoneStatus);
            screen.Add(who);

            var buttons = new VisualElement { pickingMode = PickingMode.Ignore };
            buttons.AddToClassList("dlg-phone-buttons");
            _phoneAnswer = PhoneButton(LimeGreen, 0f);
            buttons.Add(_phoneAnswer);
            _phoneHangUp = PhoneButton(LimeRed, 135f);
            buttons.Add(_phoneHangUp);
            screen.Add(buttons);

            // 絵の白い画面は不透明なので、画面の中身は絵より手前に重ねる。カメラの穴だけ、さらに手前に描く
            var camera = new VisualElement { pickingMode = PickingMode.Ignore };
            camera.AddToClassList("dlg-phone-camera");
            _phone.Add(camera);

            _screen.Insert(_screen.IndexOf(_portrait) + 1, _phonePanel.Root);
        }

        /// <summary>スマホの後ろの、うすい緑のグラデーション（左上が明るい）。</summary>
        private static Texture2D FrameGradient()
        {
            const int size = 32;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.DontSave,
            };
            var light = Rgba(216, 245, 227);
            var deep = Rgba(159, 220, 184);
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    // テクスチャの y は下から。左上ほど明るく
                    var t = Mathf.Clamp01((x + (size - 1 - y)) / (2f * (size - 1)));
                    texture.SetPixel(x, y, Color.Lerp(light, deep, t));
                }
            }

            texture.Apply();
            return texture;
        }

        private static VisualElement PhoneButton(Color color, float iconRotation)
        {
            var button = new VisualElement { pickingMode = PickingMode.Ignore };
            button.AddToClassList("dlg-phone-button");
            button.style.backgroundColor = color;
            var icon = new HandsetIcon { pickingMode = PickingMode.Ignore };
            icon.AddToClassList("dlg-phone-button-icon");
            icon.style.rotate = new Rotate(iconRotation);
            button.Add(icon);
            return button;
        }

        /// <summary>受話器の形（白）。出るボタンはそのまま、切るボタンは 135 度まわす。</summary>
        private sealed class HandsetIcon : VisualElement
        {
            public HandsetIcon()
            {
                generateVisualContent += Draw;
            }

            private static void Draw(MeshGenerationContext context)
            {
                var rect = context.visualElement.contentRect;
                var size = Mathf.Min(rect.width, rect.height);
                if (size <= 0f)
                {
                    return;
                }

                var origin = new Vector2(rect.x + (rect.width - size) / 2f, rect.y + (rect.height - size) / 2f);
                Vector2 P(float x, float y) => origin + new Vector2(x * size, y * size);

                var painter = context.painter2D;
                painter.strokeColor = Color.white;
                painter.fillColor = Color.white;
                painter.lineWidth = size * 0.17f;
                painter.lineCap = LineCap.Round;
                painter.BeginPath();
                painter.MoveTo(P(0.27f, 0.2f));
                painter.QuadraticCurveTo(P(0.12f, 0.88f), P(0.8f, 0.73f));
                painter.Stroke();

                // 耳と口のところを少し太く
                foreach (var center in new[] { P(0.27f, 0.2f), P(0.8f, 0.73f) })
                {
                    painter.BeginPath();
                    painter.Arc(center, size * 0.14f, 0f, 360f);
                    painter.Fill();
                }
            }
        }
    }
}
