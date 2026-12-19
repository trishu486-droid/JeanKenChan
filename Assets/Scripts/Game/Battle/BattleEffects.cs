using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Battle
{
    /// <summary>
    /// バトルの演出の部品（UI Toolkit）。見本は DevTools/Mockups/battle/index.html の「演出」。
    ///
    /// 動きはこのクラスの中の小さなアニメーション（<see cref="Tween"/>）と粒（火花・紙吹雪）で作る。
    /// どれも <see cref="Tick"/> で進むので、呼ぶ側は毎フレーム Tick を呼ぶ。
    /// 時間は <see cref="Clock"/>（早送り中は速く進む）。演出の順番は BattleScreen がコルーチンで組む。
    /// 見た目（色・大きさ・フォント）は BattleScreen.uss の「演出」の段。
    /// </summary>
    internal sealed class BattleEffects
    {
        private readonly VisualElement _world;
        private readonly VisualElement _shade;
        private readonly VisualElement _fx;
        private readonly VisualElement _top;
        private readonly VisualElement _confettiLayer;
        private readonly FighterFx _player;
        private readonly FighterFx _enemy;

        private readonly List<Anim> _anims = new List<Anim>();
        private readonly List<Anim> _adding = new List<Anim>();
        private readonly List<Particle> _particles = new List<Particle>();
        private readonly List<VisualElement> _speedLines = new List<VisualElement>();
        private readonly System.Random _random = new System.Random();
        private Vector2 _shakeOffset;
        private float _worldScale = 1f;

        public BattleEffects(
            VisualElement world,
            VisualElement shade,
            VisualElement fx,
            VisualElement top,
            VisualElement confettiLayer,
            VisualElement playerPortrait,
            VisualElement enemyPortrait)
        {
            _world = world;
            _shade = shade;
            _fx = fx;
            _top = top;
            _confettiLayer = confettiLayer;
            _player = new FighterFx(playerPortrait, 0f);
            _enemy = new FighterFx(enemyPortrait, 1.2f);
        }

        /// <summary>演出の時計（秒）。早送り中は速く進む。</summary>
        public float Clock { get; private set; }

        /// <summary>画面の幅（基準 1920）。</summary>
        public float Width => _world.layout.width > 0 ? _world.layout.width : 1920f;

        public float CenterX => Width / 2f;

        /// <summary>主人公（左）の立ち位置の、まんなかの x。</summary>
        public float PlayerX => _player.Portrait.layout.width > 0 ? _player.Portrait.layout.center.x : 580f;

        /// <summary>相手（右）の立ち位置の、まんなかの x。</summary>
        public float EnemyX => _enemy.Portrait.layout.width > 0 ? _enemy.Portrait.layout.center.x : Width - 580f;

        public FighterFx Fighter(bool player) => player ? _player : _enemy;

        // ---- 毎フレーム ----

        public void Tick(float deltaTime)
        {
            Clock += deltaTime;

            _anims.AddRange(_adding);
            _adding.Clear();
            for (var i = _anims.Count - 1; i >= 0; i--)
            {
                var anim = _anims[i];
                var t = (Clock - anim.Start) / anim.Duration;
                if (t < 0f)
                {
                    continue;
                }

                if (anim.Element != null && anim.Element.panel == null && anim.RequiresPanel)
                {
                    _anims.RemoveAt(i);
                    continue;
                }

                anim.Apply(Mathf.Clamp01(t));
                if (t >= 1f)
                {
                    _anims.RemoveAt(i);
                    anim.Done?.Invoke();
                }
            }

            TickParticles(deltaTime);
            _player.Tick(Clock);
            _enemy.Tick(Clock);

            _world.style.translate = new Translate(_shakeOffset.x, _shakeOffset.y);
            _world.style.scale = new Scale(new Vector2(_worldScale, _worldScale));

            // カットインの集中線は、帯の進む向きと逆に流す（主人公は左へ、相手は右へ）
            for (var i = 0; i < _speedLines.Count; i++)
            {
                if (_speedLines[i].panel != null)
                {
                    var direction = _speedLines[i].userData is float d ? d : -1f;
                    _speedLines[i].style.translate = new Translate(((Clock % 0.4f) / 0.4f) * 80f * direction - (direction > 0 ? 80f : 0f), 0);
                }
            }

            _speedLines.RemoveAll(e => e.panel == null);
        }

        /// <summary>出ている演出を全部消し、2人を元の姿に戻す（バトルの始まりに呼ぶ）。</summary>
        public void Clear()
        {
            _anims.Clear();
            _adding.Clear();
            foreach (var particle in _particles)
            {
                particle.Element.RemoveFromHierarchy();
            }

            _particles.Clear();
            _speedLines.Clear();
            _fx.Clear();
            _top.Clear();
            _confettiLayer.Clear();
            _shakeOffset = Vector2.zero;
            _worldScale = 1f;
            SetDark(false);
            _player.Reset();
            _enemy.Reset();
        }

        // ---- アニメーションの仕組み ----

        /// <summary>
        /// delay 秒後から duration 秒かけて、apply(0→1) を呼び続ける。done は終わったときに1回。
        /// element を渡すと、その部品が画面から外れたところで止まる。
        /// </summary>
        public void Tween(float duration, Action<float> apply, float delay = 0f, Action done = null, VisualElement element = null)
        {
            _adding.Add(new Anim
            {
                Start = Clock + delay,
                Duration = Mathf.Max(0.0001f, duration),
                Apply = apply,
                Done = done,
                Element = element,
                RequiresPanel = element != null,
            });
        }

        /// <summary>しばらくしてから消す（フェードアウトつき）。</summary>
        public void RemoveLater(VisualElement element, float delay, float fade = 0.25f)
        {
            Tween(
                fade,
                t => element.style.opacity = Mathf.Min(element.resolvedStyle.opacity, 1f - t),
                delay,
                element.RemoveFromHierarchy,
                element);
        }

        public static float OutCubic(float t) => 1f - Mathf.Pow(1f - t, 3f);

        public static float InCubic(float t) => t * t * t;

        /// <summary>少し行き過ぎてから戻る。</summary>
        public static float OutBack(float t, float overshoot = 1.7f)
        {
            var c3 = overshoot + 1f;
            var u = t - 1f;
            return 1f + c3 * u * u * u + overshoot * u * u;
        }

        // ---- 画面全体 ----

        /// <summary>画面を揺らす。big は会心・K.O. 用の大きな揺れ。</summary>
        public void Shake(bool big)
        {
            var keys = big
                ? new[] { 0f, 0f, 0.1f, -30f, 12f, 0.25f, 26f, -16f, 0.4f, -20f, 10f, 0.55f, 14f, -6f, 0.75f, -6f, 4f, 1f, 0f, 0f }
                : new[] { 0f, 0f, 0.2f, -14f, 6f, 0.4f, 12f, -8f, 0.6f, -8f, 4f, 0.8f, 6f, -2f, 1f, 0f, 0f };
            Tween(big ? 0.5f : 0.32f, t => _shakeOffset = KeyFrames(keys, t), done: () => _shakeOffset = Vector2.zero);
        }

        /// <summary>画面を少し寄せる（会心）。</summary>
        public void Zoom(bool on)
        {
            var from = _worldScale;
            var to = on ? 1.05f : 1f;
            Tween(0.25f, t => _worldScale = Mathf.Lerp(from, to, OutCubic(t)));
        }

        /// <summary>背景を暗くする（カットイン・負けたとき）。</summary>
        public void SetDark(bool dark)
        {
            _shade.EnableInClassList("bt-shade--dark", dark);
        }

        private static Vector2 KeyFrames(float[] keys, float t)
        {
            for (var i = 0; i + 3 < keys.Length; i += 3)
            {
                var t0 = keys[i];
                var t1 = keys[i + 3];
                if (t <= t1)
                {
                    var u = t1 > t0 ? (t - t0) / (t1 - t0) : 1f;
                    return new Vector2(Mathf.Lerp(keys[i + 1], keys[i + 4], u), Mathf.Lerp(keys[i + 2], keys[i + 5], u));
                }
            }

            return Vector2.zero;
        }

        // ---- 文字 ----

        /// <summary>画面のまんなかに大きな文字をポンと出す（じゃん・けん・ぽん、あいこ、会心！など）。</summary>
        public Label Callout(string text, string modifier = null, bool onTop = false)
        {
            var label = MakeLabel(text, "bt-callout", modifier);
            (onTop ? _top : _fx).Add(label);
            Tween(
                0.38f,
                t =>
                {
                    label.style.opacity = Mathf.Clamp01(t * 2.5f);
                    label.style.scale = new Scale(Vector2.one * Mathf.LerpUnclamped(2.4f, 1f, OutBack(t, 2.2f)));
                },
                element: label);
            return label;
        }

        /// <summary>ダメージ・回復の数字。cx は数字のまんなかの x。</summary>
        public void Number(string text, float cx, float top, string modifier)
        {
            var label = MakeLabel(text, "bt-number", modifier);
            label.style.left = cx - 300f;
            label.style.top = top;
            _fx.Add(label);
            Tween(
                1.1f,
                t =>
                {
                    float y;
                    float scale;
                    float alpha;
                    if (t < 0.25f)
                    {
                        var u = OutBack(t / 0.25f, 1.4f);
                        y = Mathf.LerpUnclamped(40f, -40f, u);
                        scale = Mathf.LerpUnclamped(0.3f, 1.15f, u);
                        alpha = Mathf.Clamp01(t / 0.12f);
                    }
                    else if (t < 0.7f)
                    {
                        var u = (t - 0.25f) / 0.45f;
                        y = Mathf.Lerp(-40f, -60f, u);
                        scale = Mathf.Lerp(1.15f, 1f, u);
                        alpha = 1f;
                    }
                    else
                    {
                        var u = (t - 0.7f) / 0.3f;
                        y = Mathf.Lerp(-60f, -110f, u);
                        scale = 1f;
                        alpha = 1f - u;
                    }

                    label.style.translate = new Translate(0, y);
                    label.style.scale = new Scale(Vector2.one * scale);
                    label.style.opacity = alpha;
                },
                done: label.RemoveFromHierarchy,
                element: label);
        }

        private static Label MakeLabel(string text, string className, string modifier)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            label.AddToClassList(className);
            label.AddToClassList("f-head");
            if (!string.IsNullOrEmpty(modifier))
            {
                label.AddToClassList(className + "--" + modifier);
            }

            label.style.opacity = 0f;
            return label;
        }

        // ---- 手の札（ぶつかり合い） ----

        /// <summary>出した手の札を作る（画面の外に置いておく）。handKey は gu / choki / pa。</summary>
        public VisualElement HandCard(string handKey, bool enemy, string caption)
        {
            var card = new VisualElement { pickingMode = PickingMode.Ignore, usageHints = UsageHints.DynamicTransform };
            card.AddToClassList("bt-hand-card");
            var image = new VisualElement { pickingMode = PickingMode.Ignore };
            image.AddToClassList("bt-hand-card-image");
            image.AddToClassList("bt-icon--" + handKey);
            if (enemy)
            {
                image.AddToClassList("bt-hand-card-image--enemy");
            }

            card.Add(image);
            var label = new Label(caption) { pickingMode = PickingMode.Ignore };
            label.AddToClassList("bt-hand-card-caption");
            label.AddToClassList("f-bold");
            card.Add(label);
            card.style.left = (enemy ? Width + 200f : -200f) - 160f;
            _fx.Add(card);
            return card;
        }

        /// <summary>札をまんなか x へ動かす。</summary>
        public void MoveCard(VisualElement card, float centerX, float duration, float scale = 1f, float rotate = 0f, float opacity = 1f)
        {
            var fromLeft = card.style.left.value.value;
            var toLeft = centerX - 160f;
            var fromScale = card.style.scale.value.value.x;
            if (fromScale <= 0f)
            {
                fromScale = 1f;
            }

            var fromRotate = card.style.rotate.value.angle.value;
            var fromOpacity = card.style.opacity.keyword == StyleKeyword.Undefined ? card.style.opacity.value : 1f;
            Tween(
                duration,
                t =>
                {
                    var u = OutBack(t, 1.2f);
                    card.style.left = Mathf.LerpUnclamped(fromLeft, toLeft, u);
                    card.style.scale = new Scale(Vector2.one * Mathf.LerpUnclamped(fromScale, scale, u));
                    card.style.rotate = new Rotate(new Angle(Mathf.Lerp(fromRotate, rotate, OutCubic(t)), AngleUnit.Degree));
                    card.style.opacity = Mathf.Lerp(fromOpacity, opacity, t);
                },
                element: card);
        }

        // ---- 手ごとの当たりのエフェクト ----

        /// <summary>勝った手のエフェクト。cx は当たった側のまんなか、dir は攻撃の向き（右向き = 1）。</summary>
        public void HandHit(string handKey, float cx, int dir)
        {
            switch (handKey)
            {
                case "gu":
                    // 拳：衝撃の輪が2重に広がる
                    Ring(cx, 0f);
                    Ring(cx, 0.09f);
                    Burst(cx, 520f, new Color(1f, 0.54f, 0.55f), 30, 18f);
                    break;
                case "choki":
                    // 鋏：斜めに2本の切り口
                    Slash(cx, -28f * dir, 0f);
                    Slash(cx, 22f * dir, 0.11f);
                    Burst(cx, 500f, new Color(1f, 0.9f, 0.5f), 40, 24f);
                    break;
                default:
                    // 掌：大きな手形がドンと押し込み、足元に土ぼこり
                    Palm(cx, dir);
                    Dust(cx, dir);
                    break;
            }
        }

        private void Ring(float cx, float delay)
        {
            var ring = new VisualElement { pickingMode = PickingMode.Ignore };
            ring.AddToClassList("bt-ring");
            ring.style.left = cx - 120f;
            ring.style.opacity = 0f;
            _fx.Add(ring);
            Tween(
                0.5f,
                t =>
                {
                    var u = OutCubic(t);
                    ring.style.scale = new Scale(Vector2.one * Mathf.Lerp(0.2f, 2.6f, u));
                    ring.style.opacity = 1f - t;
                    var width = Mathf.Lerp(18f, 2f, u);
                    ring.style.borderTopWidth = width;
                    ring.style.borderBottomWidth = width;
                    ring.style.borderLeftWidth = width;
                    ring.style.borderRightWidth = width;
                },
                delay,
                ring.RemoveFromHierarchy,
                ring);
        }

        private void Slash(float cx, float angle, float delay)
        {
            var slash = new VisualElement { pickingMode = PickingMode.Ignore };
            slash.AddToClassList("bt-slash");
            var core = new VisualElement { pickingMode = PickingMode.Ignore };
            core.AddToClassList("bt-slash-core");
            slash.Add(core);
            slash.style.left = cx - 300f;
            slash.style.rotate = new Rotate(new Angle(angle, AngleUnit.Degree));
            slash.style.opacity = 0f;
            _fx.Add(slash);
            Tween(
                0.42f,
                t =>
                {
                    float sx;
                    float sy;
                    if (t < 0.45f)
                    {
                        sx = OutCubic(t / 0.45f);
                        sy = 1f;
                        slash.style.opacity = 1f;
                    }
                    else
                    {
                        var u = (t - 0.45f) / 0.55f;
                        sx = Mathf.Lerp(1f, 1.05f, u);
                        sy = Mathf.Lerp(1f, 0.2f, u);
                        slash.style.opacity = 1f - u;
                    }

                    slash.style.scale = new Scale(new Vector2(Mathf.Max(0.001f, sx), sy));
                },
                delay,
                slash.RemoveFromHierarchy,
                slash);
        }

        private void Palm(float cx, int dir)
        {
            var palm = new VisualElement { pickingMode = PickingMode.Ignore };
            palm.AddToClassList("bt-palm");
            palm.AddToClassList("bt-icon--pa");
            palm.style.left = cx - 170f;
            palm.style.opacity = 0f;
            _fx.Add(palm);
            Tween(
                0.5f,
                t =>
                {
                    float scale;
                    if (t < 0.3f)
                    {
                        scale = Mathf.LerpUnclamped(0.4f, 1.15f, OutCubic(t / 0.3f));
                        palm.style.opacity = t / 0.3f;
                    }
                    else
                    {
                        var u = (t - 0.3f) / 0.7f;
                        scale = Mathf.Lerp(1.15f, 1.5f, u);
                        palm.style.opacity = 1f - u;
                    }

                    palm.style.scale = new Scale(new Vector2(scale * (dir < 0 ? -1f : 1f), scale));
                },
                done: palm.RemoveFromHierarchy,
                element: palm);
        }

        // ---- 2人の動き ----

        /// <summary>あいこで両者が当たる：2人とも前に出てぶつかり合い、同時に赤く光ってのけぞる。</summary>
        public void Exchange()
        {
            foreach (var isPlayer in new[] { true, false })
            {
                var fighter = Fighter(isPlayer);
                var dir = isPlayer ? 1f : -1f;
                fighter.Bobbing = false;
                Tween(0.14f, t => fighter.Offset = new Vector2(Mathf.Lerp(0f, 140f * dir, OutCubic(t)), 0f));
                Tween(0.12f, t => fighter.Offset = new Vector2(Mathf.Lerp(140f * dir, -50f * dir, OutCubic(t)), Mathf.Lerp(0f, -10f, t)), 0.14f);

                // 当たった瞬間だけ赤く光る（Lunge と同じく、つけるのと消すのは時間をずらして予約する）
                Tween(0.01f, _ => fighter.Flash(true), 0.14f);
                Tween(0.01f, _ => { }, 0.3f, () => fighter.Flash(false));
                Tween(
                    0.2f,
                    t => fighter.Offset = new Vector2(Mathf.Lerp(-50f * dir, 0f, OutCubic(t)), Mathf.Lerp(-10f, 0f, t)),
                    0.41f,
                    () => fighter.Bobbing = true);
            }
        }

        /// <summary>攻める側が踏み込み、受ける側が赤く光ってのけぞる。</summary>
        public void Lunge(bool playerAttacks, bool critical)
        {
            var attacker = Fighter(playerAttacks);
            var defender = Fighter(!playerAttacks);
            var dir = playerAttacks ? 1f : -1f;
            attacker.Bobbing = false;
            defender.Bobbing = false;
            Tween(0.14f, t => attacker.Offset = new Vector2(Mathf.Lerp(0f, 260f * dir, OutCubic(t)), 0f));
            Tween(0.12f, t => defender.Offset = new Vector2(Mathf.Lerp(0f, 70f * dir, OutCubic(t)), Mathf.Lerp(0f, -10f, t)), 0.14f);

            // 当たった瞬間だけ赤く光る（つけるのと消すのが同じフレームにならないよう、時間をずらして予約する）
            Tween(0.01f, _ => defender.Flash(true), 0.14f);
            Tween(0.01f, _ => { }, 0.3f, () => defender.Flash(false));
            var back = 0.41f;
            Tween(0.2f, t => attacker.Offset = new Vector2(Mathf.Lerp(260f * dir, 0f, OutCubic(t)), 0f), back);
            Tween(
                0.2f,
                t => defender.Offset = new Vector2(Mathf.Lerp(70f * dir, 0f, OutCubic(t)), Mathf.Lerp(-10f, 0f, t)),
                back,
                () =>
                {
                    attacker.Bobbing = true;
                    defender.Bobbing = true;
                });
        }

        /// <summary>倒れる（K.O. のあと）。</summary>
        public void Fall(bool player)
        {
            var fighter = Fighter(player);
            fighter.Bobbing = false;
            Tween(
                0.6f,
                t =>
                {
                    var u = OutCubic(t);
                    fighter.Offset = new Vector2(0f, Mathf.Lerp(0f, 120f, u));
                    fighter.Portrait.style.rotate = new Rotate(new Angle(Mathf.Lerp(0f, player ? 12f : -12f, u), AngleUnit.Degree));
                    fighter.Portrait.style.opacity = Mathf.Lerp(1f, 0.25f, u);
                });
        }

        // ---- カットイン ----

        /// <summary>特殊能力のカットインの長さ（秒）。呼ぶ側はその間待つ。</summary>
        public const float CutInSeconds = 1.85f;

        /// <summary>スペシャルのカットインの長さ（秒）。</summary>
        public const float SpecialCutInSeconds = 2.45f;

        /// <summary>
        /// 特殊能力のカットイン。主人公は左から、相手は右から帯が入ってきて、少し止まって反対側へ抜ける。
        /// </summary>
        public void CutIn(bool player, Texture2D face, string caption, string title, string description)
        {
            var band = BuildBand(player, face, null, caption, title, description, out _, out _);
            // 近未来の見た目（handoff 80）：帯の上に「CHARM ACTIVATED」
            var tag = new Label("CHARM ACTIVATED") { pickingMode = PickingMode.Ignore };
            tag.AddToClassList("bt-cutin-tag");
            tag.AddToClassList("f-head");
            band.Q(className: "bt-cutin-inner")?.Add(tag);
            SlideBand(band, player, 1.53f);
            SetDark(true);
            Tween(0.01f, _ => { }, 1.53f, () => SetDark(false));
        }

        /// <summary>
        /// スペシャルのカットイン（特殊能力より派手）。画面が白く光り、太い帯が入ってきて、
        /// 顔が寄り、技の名前を叩きつける（画面が揺れて火花が散る）。handKey は出した手（gu / choki / pa）。
        /// </summary>
        public void SpecialCutIn(bool player, Texture2D face, string handKey, string caption, string title, string description)
        {
            const float leave = 2.05f;

            var backdrop = Overlay("bt-special-backdrop");
            backdrop.style.opacity = 0f;
            Tween(0.15f, t => backdrop.style.opacity = t, element: backdrop);
            Tween(0.3f, t => backdrop.style.opacity = 1f - t, leave, backdrop.RemoveFromHierarchy, backdrop);

            var band = BuildBand(player, face, handKey, caption, title, description, out var faceElement, out var titleLabel);
            band.AddToClassList("bt-cutin--special");
            SlideBand(band, player, leave);

            // 顔はぐっと寄ってから落ち着く（主人公の顔は左右反転してあるので、向きを保つ）
            var flip = player ? -1f : 1f;
            Tween(
                0.5f,
                t =>
                {
                    var s = Mathf.Lerp(1.35f, 1f, OutCubic(t));
                    faceElement.style.scale = new Scale(new Vector2(s * flip, s));
                },
                element: faceElement);

            // 技の名前を叩きつける
            titleLabel.style.opacity = 0f;
            Tween(
                0.25f,
                t =>
                {
                    titleLabel.style.opacity = Mathf.Clamp01(t * 3f);
                    titleLabel.style.scale = new Scale(Vector2.one * Mathf.LerpUnclamped(2.6f, 1f, OutBack(t, 1.6f)));
                },
                0.35f,
                () =>
                {
                    Shake(true);
                    var center = _top.WorldToLocal(titleLabel.worldBound.center);
                    Burst(center.x, center.y, new Color(1f, 0.82f, 0.25f), 90, 30f, _top);
                    Burst(center.x, center.y, Color.white, 40, 22f, _top);
                },
                titleLabel);

            // 最初に画面が白く光る（いちばん上に重ねる）
            var flash = Overlay("bt-flash");
            Tween(0.3f, t => flash.style.opacity = 1f - t, done: flash.RemoveFromHierarchy, element: flash);
        }

        /// <summary>画面いっぱいの1枚（光る・暗くする）を、演出の上の層に足す。</summary>
        private VisualElement Overlay(string className)
        {
            var element = new VisualElement { pickingMode = PickingMode.Ignore };
            element.AddToClassList(className);
            _top.Add(element);
            return element;
        }

        /// <summary>帯を入れて、leave 秒後に反対側へ抜く。主人公は左から、相手は右から。</summary>
        private void SlideBand(VisualElement band, bool player, float leave)
        {
            var from = player ? -120f : 120f;
            band.style.translate = new Translate(Length.Percent(from), 0);
            Tween(0.28f, t => band.style.translate = new Translate(Length.Percent(Mathf.Lerp(from, 0f, OutCubic(t))), 0), element: band);
            Tween(
                0.3f,
                t => band.style.translate = new Translate(Length.Percent(Mathf.Lerp(0f, -from, InCubic(t))), 0),
                leave,
                band.RemoveFromHierarchy,
                band);
        }

        /// <summary>カットインの帯を組み立てて、演出の上の層に足す（まだ画面の外）。handKey を渡すと手の絵と「SPECIAL」の文字も入れる。</summary>
        private VisualElement BuildBand(
            bool player,
            Texture2D face,
            string handKey,
            string caption,
            string title,
            string description,
            out VisualElement faceElement,
            out Label titleLabel)
        {
            var band = new VisualElement { pickingMode = PickingMode.Ignore, usageHints = UsageHints.DynamicTransform };
            band.AddToClassList("bt-cutin");
            if (!player)
            {
                band.AddToClassList("bt-cutin--enemy");
            }

            var lines = new VisualElement { pickingMode = PickingMode.Ignore };
            lines.AddToClassList("bt-cutin-lines");
            for (var i = 0; i < 64; i++)
            {
                var line = new VisualElement { pickingMode = PickingMode.Ignore };
                line.AddToClassList("bt-cutin-line");
                lines.Add(line);
            }

            band.Add(lines);
            lines.userData = player ? -1f : 1f;
            _speedLines.Add(lines);

            if (handKey != null)
            {
                // 帯の奥を流れる大きな「SPECIAL」の文字
                var watermark = new Label("SPECIAL　SPECIAL　SPECIAL　SPECIAL") { pickingMode = PickingMode.Ignore };
                watermark.AddToClassList("bt-special-watermark");
                watermark.AddToClassList("f-head");
                band.Add(watermark);
                var dir = player ? -1f : 1f;
                Tween(2.4f, t => watermark.style.translate = new Translate(dir * 700f * t - (dir > 0 ? 700f : 0f), 0), element: watermark);
            }

            var inner = new VisualElement { pickingMode = PickingMode.Ignore };
            inner.AddToClassList("bt-cutin-inner");
            band.Add(inner);

            foreach (var size in new[] { "bt-cutin-halo--outer", "bt-cutin-halo--middle", "bt-cutin-halo--inner" })
            {
                var halo = new VisualElement { pickingMode = PickingMode.Ignore };
                halo.AddToClassList("bt-cutin-halo");
                halo.AddToClassList(size);
                inner.Add(halo);
            }

            faceElement = new VisualElement { pickingMode = PickingMode.Ignore };
            faceElement.AddToClassList("bt-cutin-face");
            if (player)
            {
                faceElement.AddToClassList("bt-cutin-face--flip");
            }

            if (face != null)
            {
                faceElement.style.backgroundImage = new StyleBackground(face);
            }

            inner.Add(faceElement);

            if (handKey != null)
            {
                // 出した手の派手な絵（攻撃の演出と同じ絵）を、技の名前の後ろに
                var hand = new VisualElement { pickingMode = PickingMode.Ignore };
                hand.AddToClassList("bt-special-hand");
                hand.AddToClassList("bt-icon--" + handKey);
                inner.Add(hand);
                Tween(
                    0.4f,
                    t => hand.style.scale = new Scale(Vector2.one * Mathf.LerpUnclamped(0.3f, 1f, OutBack(t, 2f))),
                    0.2f,
                    element: hand);
                hand.style.scale = new Scale(Vector2.one * 0.3f);
            }

            var text = new VisualElement { pickingMode = PickingMode.Ignore };
            text.AddToClassList("bt-cutin-text");
            var small = new Label(caption) { pickingMode = PickingMode.Ignore };
            small.AddToClassList("bt-cutin-caption");
            small.AddToClassList("f-bold");
            var big = new Label(title) { pickingMode = PickingMode.Ignore };
            big.AddToClassList("bt-cutin-title");
            big.AddToClassList("f-head");
            text.Add(small);
            text.Add(big);
            if (!string.IsNullOrEmpty(description))
            {
                var desc = new Label(description) { pickingMode = PickingMode.Ignore };
                desc.AddToClassList("bt-cutin-description");
                text.Add(desc);
            }

            inner.Add(text);
            band.style.translate = new Translate(Length.Percent(player ? -120f : 120f), 0);
            _top.Add(band);
            titleLabel = big;
            return band;
        }

        // ---- K.O. ----

        /// <summary>「K.O.」を叩きつける。</summary>
        public Label KnockOut()
        {
            var label = MakeLabel("K.O.", "bt-ko", null);
            _top.Add(label);
            Tween(
                0.45f,
                t =>
                {
                    label.style.opacity = Mathf.Clamp01(t * 3f);
                    label.style.scale = new Scale(Vector2.one * Mathf.LerpUnclamped(4f, 1f, OutBack(t, 1.5f)));
                },
                element: label);
            Shake(true);
            Burst(CenterX, 470f, new Color(1f, 0.23f, 0.31f), 120, 34f);
            return label;
        }

        // ---- 粒 ----

        /// <summary>火花を飛び散らせる。</summary>
        public void Burst(float x, float y, Color color, int count, float speed, VisualElement layer = null)
        {
            for (var i = 0; i < count; i++)
            {
                var angle = (float)(_random.NextDouble() * Math.PI * 2);
                var v = speed * (0.4f + (float)_random.NextDouble());
                Spawn(layer ?? _fx, new Particle
                {
                    X = x,
                    Y = y,
                    Vx = Mathf.Cos(angle) * v,
                    Vy = Mathf.Sin(angle) * v,
                    Life = 1f,
                    Decay = 0.02f + (float)_random.NextDouble() * 0.03f,
                    Size = 4f + (float)_random.NextDouble() * 7f,
                    Color = color,
                });
            }
        }

        private void Dust(float cx, int dir)
        {
            var color = new Color(0.79f, 0.65f, 0.48f);
            for (var i = 0; i < 26; i++)
            {
                Spawn(_fx, new Particle
                {
                    X = cx + ((float)_random.NextDouble() - 0.5f) * 300f,
                    Y = 900f,
                    Vx = ((float)_random.NextDouble() - 0.5f) * 8f + dir * 4f,
                    Vy = -2f - (float)_random.NextDouble() * 5f,
                    Life = 1f,
                    Decay = 0.02f,
                    Size = 14f + (float)_random.NextDouble() * 18f,
                    Color = color,
                });
            }
        }

        /// <summary>紙吹雪（勝ったとき）。</summary>
        public void Confetti()
        {
            var colors = new[]
            {
                new Color(1f, 0.3f, 0.37f), new Color(1f, 0.82f, 0.25f), new Color(0.23f, 0.55f, 0.94f),
                new Color(0.29f, 0.88f, 0.54f), Color.white, new Color(0.69f, 0.55f, 1f),
            };
            for (var i = 0; i < 200; i++)
            {
                Spawn(_confettiLayer, new Particle
                {
                    X = (float)_random.NextDouble() * Width,
                    Y = -40f - (float)_random.NextDouble() * 600f,
                    Vx = ((float)_random.NextDouble() - 0.5f) * 4f,
                    Vy = 3f + (float)_random.NextDouble() * 5f,
                    Life = 1f,
                    Decay = 0.0025f,
                    Size = 10f + (float)_random.NextDouble() * 12f,
                    Color = colors[i % colors.Length],
                    Paper = true,
                    Rotation = (float)_random.NextDouble() * 360f,
                    Spin = ((float)_random.NextDouble() - 0.5f) * 17f,
                });
            }
        }

        private void Spawn(VisualElement layer, Particle particle)
        {
            var element = new VisualElement { pickingMode = PickingMode.Ignore, usageHints = UsageHints.DynamicTransform };
            element.AddToClassList(particle.Paper ? "bt-paper" : "bt-spark");
            element.style.backgroundColor = particle.Color;
            element.style.width = particle.Size;
            element.style.height = particle.Paper ? particle.Size / 2f : particle.Size;
            particle.Element = element;
            layer.Add(element);
            _particles.Add(particle);
            PlaceParticle(particle);
        }

        private void TickParticles(float deltaTime)
        {
            // 見本は 60 フレーム／秒で書いてあるので、そのぶんに直して進める
            var k = deltaTime * 60f;
            var damping = Mathf.Pow(0.92f, k);
            for (var i = _particles.Count - 1; i >= 0; i--)
            {
                var p = _particles[i];
                p.X += p.Vx * k;
                p.Y += p.Vy * k;
                p.Life -= p.Decay * k;
                if (p.Paper)
                {
                    p.Rotation += p.Spin * k;
                }
                else
                {
                    p.Vx *= damping;
                    p.Vy = p.Vy * damping + 0.4f * k;
                }

                if (p.Life <= 0f || p.Y > 1250f || p.Element.panel == null)
                {
                    p.Element.RemoveFromHierarchy();
                    _particles.RemoveAt(i);
                    continue;
                }

                PlaceParticle(p);
            }
        }

        private static void PlaceParticle(Particle p)
        {
            p.Element.style.translate = new Translate(p.X - p.Size / 2f, p.Y - p.Size / 2f);
            if (p.Paper)
            {
                p.Element.style.rotate = new Rotate(new Angle(p.Rotation, AngleUnit.Degree));
                p.Element.style.opacity = Mathf.Min(1f, p.Life * 2f);
            }
            else
            {
                p.Element.style.opacity = p.Life;
                p.Element.style.scale = new Scale(Vector2.one * Mathf.Max(0.01f, p.Life));
            }
        }

        private sealed class Anim
        {
            public float Start;
            public float Duration;
            public Action<float> Apply;
            public Action Done;
            public VisualElement Element;
            public bool RequiresPanel;
        }

        private sealed class Particle
        {
            public VisualElement Element;
            public float X;
            public float Y;
            public float Vx;
            public float Vy;
            public float Life;
            public float Decay;
            public float Size;
            public Color Color;
            public bool Paper;
            public float Rotation;
            public float Spin;
        }

        /// <summary>立っている1人ぶんの動き（ふわふわ・踏み込み・光る・倒れる）。</summary>
        internal sealed class FighterFx
        {
            private static readonly Color HitTint = new Color(1f, 0.45f, 0.45f);
            private readonly float _phase;

            public FighterFx(VisualElement portrait, float phase)
            {
                Portrait = portrait;
                _phase = phase;
                Portrait.usageHints = UsageHints.DynamicTransform;
            }

            public VisualElement Portrait { get; }

            /// <summary>踏み込みなどで動かしている量（ふわふわの揺れは別に足す）。</summary>
            public Vector2 Offset { get; set; }

            /// <summary>立っているあいだ、ゆっくり上下に揺れるか。</summary>
            public bool Bobbing { get; set; } = true;

            public void Reset()
            {
                Offset = Vector2.zero;
                Bobbing = true;
                Portrait.style.rotate = StyleKeyword.Null;
                Portrait.style.opacity = StyleKeyword.Null;
                Portrait.style.translate = StyleKeyword.Null;
                Flash(false);
            }

            public void Flash(bool on)
            {
                Portrait.style.unityBackgroundImageTintColor = on ? new StyleColor(HitTint) : new StyleColor(StyleKeyword.Null);
            }

            public void Tick(float clock)
            {
                var bob = Bobbing ? -8f * (0.5f - 0.5f * Mathf.Cos((clock + _phase) * Mathf.PI * 2f / 2.4f)) : 0f;
                Portrait.style.translate = new Translate(Offset.x, Offset.y + bob);
            }
        }
    }
}
