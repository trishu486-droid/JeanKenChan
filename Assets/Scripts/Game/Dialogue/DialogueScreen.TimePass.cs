using System.Collections;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Progress;
using JeanKenChan.Game.Audio;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Dialogue
{
    /// <summary>
    /// その場で時間がたつだけの演出（会話のノードの "timePass"。handoff 44・45、decisions.md「時間の経過の窓は、ちびすず＋ジャンブレのロゴ」）。
    /// 背景のまま、ジムと同じ白い縁の枠（4:3。中は白）が出て、ジャンブレのロゴ（logo_janbre）にちびすずがからむ。
    /// 枠は約3秒（出る0.4秒・止まる2.2秒・消える0.4秒）。出はじめて0.4秒あとに se_scene。会話の欄は名前なしで「・」がのびるだけ。
    /// すずの動きは <see cref="TimePassMotions"/> の5つ（ノードに無ければ適当に選ぶ）。決定キー・クリックで飛ばせる。
    /// </summary>
    public sealed partial class DialogueScreen
    {
        private const float TimePassInSeconds = 0.4f;
        private const float TimePassHoldSeconds = 2.2f;
        private const float TimePassOutSeconds = 0.4f;
        private const float TimePassSeDelay = 0.4f;
        private const float TimePassDotSeconds = 0.45f;
        private const int TimePassDotMax = 6;

        /// <summary>ロゴの幅（枠の中の幅に対して。本人「枠の幅の6〜7割」）。</summary>
        private const float LogoWidthRate = 0.62f;

        /// <summary>ロゴのかたむき（度。左にかたむける）。</summary>
        private const float LogoTilt = -4f;

        /// <summary>ロゴの絵の縦横比（1179x698）。</summary>
        private const float LogoAspect = 698f / 1179f;

        /// <summary>すずの絵の 1px を何倍で出すか（すわったすず（yawn。高さ 638px）が、ロゴの高さの 1/1.5 になるように）。</summary>
        private const float SuzuSourceHeight = 638f;

        private FramedPanel _tpPanel;
        private VisualElement _tpLogo;
        private VisualElement _tpSuzu;

        private float _tpW;
        private float _tpH;
        private float _tpLogoW;
        private float _tpLogoH;
        private float _tpSuzuScale;

        // 今のロゴの置き方（中心・かたむき）
        private Vector2 _tpLogoCenter;
        private float _tpLogoAngle;

        private IEnumerator RunTimePass(DialogueNode node)
        {
            _switching = true;
            var player = _player;
            BuildTimePassParts();

            // 立ち絵はしまう（次のセリフで、また出る）
            SetVisible(_portrait, false);
            SetVisible(_choices, false);
            SetVisible(_window, true);
            SetVisible(_face, false);
            SetVisible(_namePlate, false);
            _window.AddToClassList(NarrationClass);
            _speakerName.text = string.Empty;
            SetMessage(string.Empty);
            SetVisible(_nextIndicator, false);

            var motion = node.TimePassMotion;
            if (string.IsNullOrEmpty(motion) || !IsKnownMotion(motion))
            {
                motion = TimePassMotions.All[Random.Range(0, TimePassMotions.All.Count)];
            }

            // すずがロゴより奥に出る動き（縄で引く・かじる）は、すずを先に置く
            var behind = motion == TimePassMotions.Pull || motion == TimePassMotions.Bite;
            _tpSuzu.RemoveFromHierarchy();
            if (behind)
            {
                _tpPanel.Content.Insert(_tpPanel.Content.IndexOf(_tpLogo), _tpSuzu);
            }
            else
            {
                _tpPanel.Content.Add(_tpSuzu);
            }

            var skip = false;
            var seDone = false;
            var dots = 0;
            _tpPanel.Show();
            var total = TimePassInSeconds + TimePassHoldSeconds + TimePassOutSeconds;
            for (var t = 0f; t < total && !skip; t += Time.unscaledDeltaTime)
            {
                // 押したのが前のセリフのクリックの続きでないように、出はじめは飛ばさない
                _onNoticeClicked = t < 0.3f ? null : () => skip = true;

                if (!seDone && t >= TimePassSeDelay)
                {
                    seDone = true;
                    SePlayer.Play(SeIds.Scene);
                }

                var wantDots = Mathf.Min(TimePassDotMax, 1 + Mathf.FloorToInt(t / TimePassDotSeconds));
                if (wantDots != dots)
                {
                    dots = wantDots;
                    SetMessage(new string('・', dots));
                }

                if (t < TimePassInSeconds)
                {
                    _tpPanel.SetPopIn(t / TimePassInSeconds);
                }
                else if (t > TimePassInSeconds + TimePassHoldSeconds)
                {
                    _tpPanel.SetPopOut((t - TimePassInSeconds - TimePassHoldSeconds) / TimePassOutSeconds);
                }
                else
                {
                    _tpPanel.SetPopIn(1f);
                }

                AnimateTimePass(motion, t);
                yield return null;
            }

            _onNoticeClicked = null;
            _tpPanel.Hide();
            AddLog(null, "・・・・");
            _switching = false;
            if (_player == player && player.Current == node)
            {
                player.Advance();
                Render();
            }
        }

        private static bool IsKnownMotion(string motion)
        {
            foreach (var known in TimePassMotions.All)
            {
                if (known == motion)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>t 秒め（枠が出はじめてから）のロゴとすず。</summary>
        private void AnimateTimePass(string motion, float t)
        {
            switch (motion)
            {
                case TimePassMotions.Yawn:
                {
                    // ロゴの左下の空いたところ（「ジ」の下）にすわって、あくび。足はロゴの下のはしにそろえる
                    SetLogo(new Vector2(_tpW * 0.56f, _tpH * 0.47f), LogoTilt);
                    var frame = t >= 0.9f && t < 2.0f ? "yawn2" : "yawn1";
                    PlaceSuzu(frame, LogoPoint(-0.44f, 0.5f), 0.5f, 1f);
                    break;
                }

                case TimePassMotions.Crash:
                    AnimateCrash(t);
                    break;

                case TimePassMotions.Pull:
                {
                    // 縄の先をロゴの「！」の縦棒の上の方に合わせて、約0.5秒ごとに引く。引くたびにロゴとすずが右へ寄り、ロゴが右回りにかたむく
                    var pulls = Mathf.FloorToInt(t / 0.5f);
                    var phase = Mathf.Repeat(t, 0.5f) / 0.5f;
                    var progress = pulls + Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(phase * 2.5f));
                    var shift = progress * 7f;
                    SetLogo(new Vector2(_tpW * 0.38f + shift, _tpH * 0.47f), LogoTilt + progress * 1.6f);
                    var second = pulls % 2 == 1;
                    var tip = LogoPoint(0.41f, 0.12f);
                    PlaceSuzu(second ? "pull2" : "pull1", tip, second ? 0.057f : 0.007f, second ? 0.497f : 0.469f);
                    break;
                }

                case TimePassMotions.Tail:
                {
                    // ロゴの右にすわって、しっぽをふる（約0.4秒ごと）
                    SetLogo(new Vector2(_tpW * 0.42f, _tpH * 0.47f), LogoTilt);
                    var frame = Mathf.FloorToInt(t / 0.4f) % 2 == 0 ? "tail1" : "tail2";
                    var foot = LogoPoint(0.5f, 0.5f);
                    PlaceSuzu(frame, new Vector2(foot.x + 70f, foot.y), 0.5f, 1f);
                    break;
                }

                default:
                {
                    // bite：ロゴの左はしの「ジ」の左上の角に、前足と口をかけてかじる（約0.3秒ごと。かみつくコマでロゴが少しゆれる）
                    var bite = Mathf.FloorToInt(t / 0.3f) % 2 == 1;
                    var shake = bite ? Mathf.Sin(Mathf.Repeat(t, 0.3f) / 0.3f * Mathf.PI) * 1.2f : 0f;
                    SetLogo(new Vector2(_tpW * 0.53f, _tpH * 0.5f), LogoTilt - shake);
                    PlaceSuzu(bite ? "bite2" : "bite1", LogoPoint(-0.385f, -0.34f), 0.8f, 0.46f);
                    break;
                }
            }
        }

        /// <summary>crash：左から走ってきて、ロゴの左はしにぶつかって転ぶ（目が×）。</summary>
        private void AnimateCrash(float t)
        {
            const float runStart = 0.25f;
            const float runSeconds = 1.0f;
            const float hitAt = runStart + runSeconds;
            var center = new Vector2(_tpW * 0.55f, _tpH * 0.47f);

            if (t < hitAt)
            {
                SetLogo(center, LogoTilt);
                var ground = LogoPoint(-0.5f, 0.5f).y;
                var stop = LogoPoint(-0.26f, 0.3f).x;
                var size = SuzuSize("run1");
                var from = -size.x;
                var x = Mathf.Lerp(from, stop - size.x, Mathf.Clamp01((t - runStart) / runSeconds));
                var frame = Mathf.FloorToInt(t / 0.09f) % 2 == 0 ? "run1" : "run2";
                PlaceSuzu(frame, new Vector2(x, ground), 0f, 1f);
                return;
            }

            // ぶつかった：ロゴがゆれる
            var after = t - hitAt;
            var wobble = Mathf.Sin(after * 30f) * Mathf.Exp(-after * 5f) * 3f;
            SetLogo(center, LogoTilt + wobble);
            var groundY = LogoPoint(-0.5f, 0.5f).y;
            var stopX = LogoPoint(-0.26f, 0.3f).x;
            if (after < 0.22f)
            {
                PlaceSuzu("crash1", new Vector2(stopX, groundY), 1f, 1f);
                return;
            }

            // あお向けに転んで、少しはねて止まる
            var hopT = after - 0.22f;
            var hop = hopT < 0.3f ? Mathf.Sin(hopT / 0.3f * Mathf.PI) * 26f
                : hopT < 0.5f ? Mathf.Sin((hopT - 0.3f) / 0.2f * Mathf.PI) * 9f
                : 0f;
            PlaceSuzu("crash2", new Vector2(stopX - 30f, groundY - hop), 1f, 1f);
        }

        private void SetLogo(Vector2 center, float angle)
        {
            _tpLogoCenter = center;
            _tpLogoAngle = angle;
            _tpLogo.style.left = center.x - _tpLogoW * 0.5f;
            _tpLogo.style.top = center.y - _tpLogoH * 0.5f;
            _tpLogo.style.rotate = new Rotate(new Angle(angle, AngleUnit.Degree));
        }

        /// <summary>ロゴの中の点（中心からの、幅・高さに対する割合）が、枠の中のどこに来るか（かたむきも入れる）。</summary>
        private Vector2 LogoPoint(float fx, float fy)
        {
            var x = fx * _tpLogoW;
            var y = fy * _tpLogoH;
            var rad = _tpLogoAngle * Mathf.Deg2Rad;
            var cos = Mathf.Cos(rad);
            var sin = Mathf.Sin(rad);
            return _tpLogoCenter + new Vector2(x * cos - y * sin, x * sin + y * cos);
        }

        private Vector2 SuzuSize(string frame)
        {
            var texture = _art != null ? _art.CharacterExact("suzu", frame) : null;
            return texture != null
                ? new Vector2(texture.width, texture.height) * _tpSuzuScale
                : new Vector2(160f, 200f);
        }

        /// <summary>すずのコマを、絵の中の点（左上からの割合 px・py）が point に来るように置く。</summary>
        private void PlaceSuzu(string frame, Vector2 point, float px, float py)
        {
            var texture = _art != null ? _art.CharacterExact("suzu", frame) : null;
            _tpSuzu.style.backgroundImage = texture != null ? new StyleBackground(texture) : StyleKeyword.None;
            var size = SuzuSize(frame);
            _tpSuzu.style.width = size.x;
            _tpSuzu.style.height = size.y;
            _tpSuzu.style.left = point.x - size.x * px;
            _tpSuzu.style.top = point.y - size.y * py;
        }

        /// <summary>時間の経過の枠を作る（はじめて使うときに1回）。会話の欄より奥、背景より手前。</summary>
        private void BuildTimePassParts()
        {
            if (_tpPanel != null)
            {
                return;
            }

            _tpPanel = FramedPanel.Landscape();
            var white = FramedPanel.FillLayer();
            white.style.backgroundColor = Color.white;
            _tpPanel.Content.Add(white);

            _tpW = _tpPanel.InnerWidth;
            _tpH = _tpPanel.InnerHeight;
            _tpLogoW = _tpW * LogoWidthRate;
            _tpLogoH = _tpLogoW * LogoAspect;
            _tpSuzuScale = _tpLogoH / 1.5f / SuzuSourceHeight;

            _tpLogo = new VisualElement { pickingMode = PickingMode.Ignore };
            _tpLogo.style.position = Position.Absolute;
            _tpLogo.style.width = _tpLogoW;
            _tpLogo.style.height = _tpLogoH;
            var logo = _art != null ? _art.UiPicture("logo_janbre") : null;
            _tpLogo.style.backgroundImage = logo != null ? new StyleBackground(logo) : StyleKeyword.None;
            _tpPanel.Content.Add(_tpLogo);

            _tpSuzu = new VisualElement { pickingMode = PickingMode.Ignore };
            _tpSuzu.style.position = Position.Absolute;
            _tpPanel.Content.Add(_tpSuzu);

            _screen.Insert(_screen.IndexOf(_portrait) + 1, _tpPanel.Root);
            _tpPanel.Hide();
        }

        /// <summary>時間の経過の枠をすぐにしまう（別の会話やお知らせが始まったとき）。</summary>
        private void HideTimePassParts()
        {
            _tpPanel?.Hide();
        }
    }
}
