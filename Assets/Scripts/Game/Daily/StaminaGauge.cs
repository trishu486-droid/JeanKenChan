using JeanKenChan.Game.Jakecchi;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Daily
{
    /// <summary>
    /// 体力のゲージ（2026-12-09・本人「常に出して、減ったときに合わせて減ってほしい、ぎゅいーんって減る感じ」）。
    /// 「体力」・バー・「70 / 100」。日常の画面と会話画面の左上で使う。
    /// バーの色は、半分以上なら緑、半分を切ったら黄、3割を切ったら赤。
    /// 見た目の大きさ・字は USS で決める（prefix に "-box" "-label" "-bar" "-fill" "-num" を付けたクラス）。
    /// </summary>
    public sealed class StaminaGauge : VisualElement
    {
        /// <summary>
        /// 前の値から新しい値まで動く時間（2026-12-16・本人「徐々に切り替わる感じ」。0.7 秒では、ぱっと変わって見えた。handoff 69）。
        /// </summary>
        private const float AnimateSeconds = 1.2f;

        private static readonly Color Green = new Color32(76, 214, 106, 255);
        private static readonly Color Yellow = new Color32(255, 210, 63, 255);
        private static readonly Color Red = new Color32(255, 77, 94, 255);

        private readonly VisualElement _fill;
        private readonly Label _num;
        private IVisualElementScheduledItem _tick;
        private float _shown;
        private float _from;
        private float _startTime;
        private int _target;
        private int _max = 100;
        private bool _hasValue;

        public StaminaGauge(string prefix, JkShape box, string fontClass = null)
        {
            pickingMode = PickingMode.Ignore;
            box.AddToClassList(prefix + "-box");
            Add(box);

            var label = new Label("体力") { pickingMode = PickingMode.Ignore };
            label.AddToClassList(prefix + "-label");
            var bar = new VisualElement { pickingMode = PickingMode.Ignore };
            bar.AddToClassList(prefix + "-bar");
            _fill = new VisualElement { pickingMode = PickingMode.Ignore };
            _fill.AddToClassList(prefix + "-fill");
            bar.Add(_fill);
            _num = new Label { pickingMode = PickingMode.Ignore };
            _num.AddToClassList(prefix + "-num");
            if (fontClass != null)
            {
                label.AddToClassList(fontClass);
                _num.AddToClassList(fontClass);
            }

            box.Add(label);
            box.Add(bar);
            box.Add(_num);
        }

        /// <summary>今出している値（動いている途中なら行き先）。</summary>
        public int Value => _target;

        public bool HasValue => _hasValue;

        /// <summary>すぐにその値にする（朝・セーブを読んだときなど）。</summary>
        public void Set(int value, int max)
        {
            _tick?.Pause();
            _max = Mathf.Max(1, max);
            _target = Mathf.Clamp(value, 0, _max);
            _shown = _target;
            _hasValue = true;
            Draw();
        }

        /// <summary>今の値から、その値までぎゅいーんと動かす。</summary>
        public void AnimateTo(int value)
        {
            value = Mathf.Clamp(value, 0, _max);
            if (!_hasValue)
            {
                Set(value, _max);
                return;
            }

            if (value == _target && Mathf.Approximately(_shown, value))
            {
                return;
            }

            _from = _shown;
            _target = value;
            _startTime = Time.realtimeSinceStartup;
            if (_tick == null)
            {
                _tick = schedule.Execute(Step).Every(16);
            }
            else
            {
                _tick.Resume();
            }
        }

        private void Step()
        {
            var t = (Time.realtimeSinceStartup - _startTime) / AnimateSeconds;
            if (t >= 1f)
            {
                _shown = _target;
                _tick.Pause();
            }
            else
            {
                // ゆっくり動き出して、ゆっくり止まる（数字も1ずつ数えるように変わる）
                var eased = t * t * (3f - 2f * t);
                _shown = Mathf.Lerp(_from, _target, eased);
            }

            Draw();
        }

        private void Draw()
        {
            var ratio = _shown / _max;
            _fill.style.width = Length.Percent(100f * ratio);
            _fill.style.backgroundColor = ratio < 0.3f ? Red : ratio < 0.5f ? Yellow : Green;
            _num.text = Mathf.RoundToInt(_shown) + " / " + _max;
        }
    }
}
