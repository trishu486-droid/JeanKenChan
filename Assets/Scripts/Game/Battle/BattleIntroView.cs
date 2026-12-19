using System;
using System.Collections;
using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Game.Art;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Battle
{
    /// <summary>
    /// 繝舌ヨ繝ｫ蜑阪・邏ｹ莉具ｼ・andoff 78・峨りｦ九◆逶ｮ縺ｯ縲瑚ｿ第悴譚･縺ｮ荳ｭ邯咎｢ｨ縲阪・繝・Δ・・attle_intro_demo.html・峨↓蜷医ｏ縺帙ｋ縲・    /// 謫堺ｽ懊☆繧句・ 竊・逶ｸ謇九・鬆・↓1莠ｺ縺壹▽・壽囓縺・い繝ｪ繝ｼ繝翫↓蜈峨・譬ｼ蟄舌・蠎・竊・縺｡縺ｳ縺御ｸ九°繧牙・縺ｮ邱壹〒繧ｹ繧ｭ繝｣繝ｳ縺輔ｌ縺ｦ蜃ｺ繧具ｼ郁ｶｳ繧ゅ→縺ｫ蜈峨・霈ｪ・俄・
    /// 縲訓LAYER // ENTRY 01縲阪・譛ｭ縺ｨ蜷榊燕繝ｻ莠後▽蜷・竊・ROCK繝ｻSCISSORS繝ｻPAPER 縺ｮ譚ｿ・医Γ繧､繝ｳ縺ｨ繧ｵ繝悶・繧｢繝ｼ繝・ｼ俄・ 繧ｹ繝壹す繝｣繝ｫ繧貞､ｧ縺阪￥
    /// ・育嶌謇九・縲鯉ｼ溘阪→ ACCESS DENIED・俄・ 荳九↓ SPECIAL繝ｻCHARM 縺ｮ譛ｭ縲よ怙蠕後↓蟾ｦ蜿ｳ縺ｫ2莠ｺ縲√∪繧謎ｸｭ縺ｫ髮ｷ縺瑚誠縺｡縺ｦ縲祁S縲阪・    /// 豎ｺ螳壹く繝ｼ繝ｻ繧ｯ繝ｪ繝・け縺ｧ縲∝・驛ｨ鬟帙・縺励※ VS 縺ｮ蠖｢縺ｸ縲・    /// 豎ｺ蜍昴・莠穂ｸ翫・縲後メ繝｣繝ｳ繝斐が繝ｳ縲搾ｼ井ｸ贋ｹ励○縺ｮ3縺､・峨・縲√ヰ繝医Ν縺悟ｧ九∪縺｣縺ｦ縺九ｉ <see cref="PlayOverload"/> 縺ｧ隕九○繧九・    /// </summary>
    internal sealed class BattleIntroView
    {
        public static readonly Color Cyan = new Color32(53, 224, 255, 255);
        public static readonly Color Rose = new Color32(255, 61, 110, 255);
        public static readonly Color Gold = new Color32(255, 210, 63, 255);
        private static readonly Color Panel = new Color(0.024f, 0.063f, 0.11f, 0.86f);
        private static readonly Color[] HandColors = { new Color32(255, 93, 108, 255), new Color32(255, 210, 63, 255), new Color32(88, 166, 255, 255) };
        private static readonly string[] HandNames = { "繧ｰ繝ｼ", "繝√Ι繧ｭ", "繝代・" };
        private static readonly string[] HandLatin = { "ROCK", "SCISSORS", "PAPER" };
        private static readonly string[] HandShort = { "繧ｰ", "繝・, "繝・ };
        private static readonly Hand[] Hands = { Hand.Gu, Hand.Choki, Hand.Pa };
        private static readonly string[] HandKeys = { "gu", "choki", "pa" };

        private const float W = 1920f;
        private const float H = 1080f;

        /// <summary>邏ｹ莉九☆繧・莠ｺ縺ｶ繧薙・/summary>
        public sealed class Side
        {
            public IntroCard Card;
            public Fighter Fighter;
            public Texture Chibi;
        }

        private readonly VisualElement _host;
        private readonly BattleEffects _fx;
        private readonly ArtLibrary _art;
        private readonly Func<float, IEnumerator> _wait;
        private VisualElement _root;
        private VisualElement _particles;
        private VisualElement _glitch;
        private readonly List<Action<float>> _tickers = new List<Action<float>>();
        private readonly System.Random _random = new System.Random();
        private bool _skip;

        public BattleIntroView(VisualElement host, BattleEffects fx, ArtLibrary art, Func<float, IEnumerator> wait)
        {
            _host = host;
            _fx = fx;
            _art = art;
            _wait = wait;
        }

        public bool IsPlaying => _root != null;

        /// <summary>豎ｺ螳壹く繝ｼ繝ｻ繧ｯ繝ｪ繝・け縺ｧ鬟帙・縺吶・/summary>
        public void Skip()
        {
            _skip = true;
        }

        /// <summary>豈弱ヵ繝ｬ繝ｼ繝・磯峭繝ｻ蝗槭ｋ霈ｪ縺ｪ縺ｩ縲∫ｵｵ繧呈緒縺阪↑縺翫☆繧ゅ・・峨・/summary>
        public void Tick(float clock)
        {
            for (var i = 0; i < _tickers.Count; i++)
            {
                _tickers[i](clock);
            }
        }

        // ================= 邏ｹ莉・=================

        public IEnumerator Play(Side own, Side rival, Texture background)
        {
            _skip = false;
            _tickers.Clear();
            _root = Layer("bt-intro");
            _root.pickingMode = PickingMode.Position;
            _root.style.backgroundColor = Color.black;
            _host.Add(_root);

            if (!_skip)
            {
                yield return PlaySide(own, background, true);
            }

            if (!_skip)
            {
                yield return PlaySide(rival, background, false);
            }

            yield return PlayVs(own, rival);
            Close();
        }

        public void Abort() => Close();

        private void Close()
        {
            _tickers.Clear();
            _root?.RemoveFromHierarchy();
            _root = null;
        }

        private IEnumerator PlaySide(Side side, Texture background, bool left)
        {
            var hc = left ? Cyan : Rose;
            var layer = Layer(null);
            _root.Add(layer);
            Glitch();

            // ---- 蝨ｰ・壽囓縺上＠縺溷ｴ謇縺ｮ邨ｵ繝ｻ濶ｲ繝ｻ蠎翫・譬ｼ蟄舌・縺ｾ繧上ｊ縺ｮ證励＆繝ｻ襍ｰ譟ｻ邱・----
            var bg = Layer(null);
            if (background != null)
            {
                bg.style.backgroundImage = Background.FromTexture2D(background as Texture2D);
                bg.style.unityBackgroundImageTintColor = new Color(0.3f, 0.32f, 0.4f);
                bg.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            }

            layer.Add(bg);
            var tint = Layer(null);
            tint.style.backgroundColor = new Color(hc.r * 0.25f, hc.g * 0.25f, hc.b * 0.25f, 0.35f);
            layer.Add(tint);
            var floor = Painter((p, clock) => DrawFloor(p, hc, clock));
            layer.Add(floor);
            layer.Add(Painter((p, clock) => DrawVignette(p)));

            // 雜ｳ繧ゅ→縺ｮ蜈峨・霈ｪ
            var footX = left ? 500f : W - 500f;
            var rings = Painter((p, clock) => DrawFootRings(p, footX, 1010f, hc, clock));
            rings.style.opacity = 0f;
            layer.Add(rings);

            // 縺｡縺ｳ・亥・縺ｮ邱壹〒縲∽ｸ九°繧峨せ繧ｭ繝｣繝ｳ縺輔ｌ縺ｦ蜃ｺ繧具ｼ・            var chibiBox = new VisualElement { pickingMode = PickingMode.Ignore };
            chibiBox.style.position = Position.Absolute;
            chibiBox.style.bottom = -40f;
            chibiBox.style.width = 900f;
            chibiBox.style.height = 0f;
            chibiBox.style.left = left ? footX - 450f : footX - 450f;
            chibiBox.style.overflow = Overflow.Hidden;
            var glow = ChibiImage(side.Chibi, hc, 0.55f);
            glow.style.scale = new Scale(new Vector3(1.03f, 1.015f, 1f));
            var chibi = ChibiImage(side.Chibi, Color.white, 1f);
            chibiBox.Add(glow);
            chibiBox.Add(chibi);
            layer.Add(chibiBox);
            var scanBar = Rect(footX - 380f, 0f, 760f, 6f, hc);
            scanBar.style.top = StyleKeyword.Auto;
            scanBar.style.bottom = 0f;
            scanBar.style.opacity = 0f;
            layer.Add(scanBar);

            // LIVE
            layer.Add(Live(left));

            // ---- 荳翫・譛ｭ・哘NTRY繝ｻ蜷榊燕繝ｻ莠後▽蜷・/ 繧｢繝ｼ繝・・譚ｿ / 谿九☆譛ｭ ----
            var hud = new VisualElement { pickingMode = PickingMode.Ignore };
            hud.style.position = Position.Absolute;
            hud.style.top = 54f;
            hud.style.width = 1000f;
            if (left)
            {
                hud.style.right = 58f;
            }
            else
            {
                hud.style.left = 58f;
            }

            layer.Add(hud);
            var id = Box(Panel, hc, 2f);
            id.style.paddingLeft = 24f;
            id.style.paddingRight = 24f;
            id.style.paddingTop = 12f;
            id.style.paddingBottom = 14f;
            id.style.opacity = 0f;
            id.Add(Text(left ? "PLAYER // ENTRY 01" : "RIVAL // ENTRY 02", 20f, hc, "f-head", 6f));
            id.Add(GlitchText(side.Card.Name, 80f));
            if (!string.IsNullOrEmpty(side.Card.Title))
            {
                id.Add(Text(side.Card.Title, 24f, new Color(1f, 1f, 1f, 0.85f), "f-bold"));
            }

            hud.Add(id);

            var arts = new VisualElement { pickingMode = PickingMode.Ignore };
            arts.style.flexDirection = FlexDirection.Row;
            arts.style.marginTop = 16f;
            hud.Add(arts);
            var panels = new List<VisualElement>();
            for (var i = 0; i < 3; i++)
            {
                var panel = ArtsPanel(side.Fighter, i);
                panel.style.marginLeft = i == 0 ? 0f : 12f;
                panel.style.opacity = 0f;
                arts.Add(panel);
                panels.Add(panel);
            }

            var keep = new VisualElement { pickingMode = PickingMode.Ignore };
            keep.style.flexDirection = FlexDirection.Row;
            keep.style.flexWrap = Wrap.Wrap;
            keep.style.marginTop = 16f;
            hud.Add(keep);

            var own = side.Card.IsOwnSide && !side.Card.HidesSpecials;
            var special = own ? FirstSpecial(side.Fighter) : null;
            var charm = side.Fighter?.Deck?.Ability;
            var chips = new List<VisualElement>();
            if (own && special != null)
            {
                chips.Add(Chip("SPECIAL", special.Name, ArtPicture(special), Gold, false));
            }
            else if (!own)
            {
                chips.Add(Chip("SPECIAL", "・滂ｼ滂ｼ・, null, Rose, false));
            }

            if (!string.IsNullOrEmpty(side.Card.CharmName))
            {
                chips.Add(Chip("CHARM", side.Card.CharmName, charm != null && _art != null ? _art.CharmPicture(charm.Id) : null, Gold, true));
            }

            foreach (var chip in chips)
            {
                chip.style.opacity = 0f;
                keep.Add(chip);
            }

            layer.Add(Scanlines());

            // ---- 蜍輔″ ----
            _fx.Tween(0.5f, t => rings.style.opacity = t, 0f, null, rings);
            yield return Wait(0.15f);
            _fx.Tween(0.55f, t =>
            {
                scanBar.style.opacity = t < 0.9f ? 1f : (1f - t) * 10f;
                scanBar.style.bottom = t * 1000f;
            }, 0f, null, scanBar);
            _fx.Tween(0.6f, t => chibiBox.style.height = BattleEffects.OutCubic(t) * 1100f, 0f, null, chibiBox);
            _fx.Tween(0.9f, t =>
            {
                // 縺｡繧峨▽縺阪↑縺後ｉ蜃ｺ繧具ｼ域焚蝗槭≧縺吶￥縺ｪ繧具ｼ・                var flicker = t < 0.3f ? ((int)(t * 30f) % 2 == 0 ? 1f : 0.35f) : 1f;
                chibi.style.opacity = flicker;
                glow.style.opacity = Mathf.Lerp(1f, 0.55f, t);
            }, 0f, null, chibi);
            yield return Wait(0.55f);
            if (_skip)
            {
                yield break;
            }

            GlitchIn(id);
            _fx.Burst(left ? 520f : W - 520f, 920f, hc, 30, 14f, Particles());
            yield return Wait(0.4f);
            for (var i = 0; i < panels.Count; i++)
            {
                PanelIn(panels[i]);
                yield return Wait(0.16f);
            }

            if (_skip)
            {
                yield break;
            }

            yield return Wait(0.32f);
            if (own && special != null || !own)
            {
                yield return SpecialShow(own ? special : null, hc, left);
            }

            if (_skip)
            {
                yield break;
            }

            foreach (var chip in chips)
            {
                GlitchIn(chip);
                yield return Wait(0.22f);
            }

            yield return Wait(own ? 0.7f : 0.5f);
            if (!_skip)
            {
                Glitch();
                yield return Wait(0.1f);
            }

            layer.RemoveFromHierarchy();
        }

        /// <summary>繧ｹ繝壹す繝｣繝ｫ繧貞､ｧ縺阪￥・育嶌謇九・縲鯉ｼ溘阪→ ACCESS DENIED・峨・/summary>
        private IEnumerator SpecialShow(WeaponDef special, Color hc, bool left)
        {
            var deny = special == null;
            var color = deny ? Rose : hc;
            var layer = Layer(null);
            layer.style.opacity = 0f;
            _root.Add(layer);
            var dim = Layer(null);
            dim.style.backgroundColor = new Color(0.008f, 0.024f, 0.047f, 0.88f);
            layer.Add(dim);

            // 蜈峨・譟ｱ
            var beam = Painter((p, clock) =>
            {
                for (var i = 0; i < 6; i++)
                {
                    var spread = 1f - i / 6f;
                    p.fillColor = new Color(color.r, color.g, color.b, 0.07f);
                    p.BeginPath();
                    p.MoveTo(new Vector2(W / 2f - 70f * spread, H + 20f));
                    p.LineTo(new Vector2(W / 2f + 70f * spread, H + 20f));
                    p.LineTo(new Vector2(W / 2f + 340f * spread, -20f));
                    p.LineTo(new Vector2(W / 2f - 340f * spread, -20f));
                    p.ClosePath();
                    p.Fill();
                }
            });
            beam.style.opacity = 0f;
            layer.Add(beam);

            // 逶ｮ逶帙ｊ縺ｮ霈ｪ繝ｻ蝗槭ｋ霈ｪ
            var cx = W / 2f;
            var cy = H * 0.42f;
            var ringScale = 0.3f;
            var rings = Painter((p, clock) => DrawSpecialRings(p, cx, cy, color, clock, ringScale));
            layer.Add(rings);

            // 荳ｸ縺・ｵｵ
            var disc = new VisualElement { pickingMode = PickingMode.Ignore };
            disc.style.position = Position.Absolute;
            disc.style.width = 500f;
            disc.style.height = 500f;
            disc.style.left = cx - 250f;
            disc.style.top = cy - 250f;
            SetRadius(disc, 250f);
            disc.style.overflow = Overflow.Hidden;
            SetBorder(disc, deny ? Rose : Color.white, 4f);
            disc.style.backgroundColor = deny ? new Color(0.12f, 0f, 0.03f) : Color.black;
            disc.style.scale = new Scale(Vector3.zero);
            if (!deny)
            {
                var picture = ArtPicture(special);
                if (picture != null)
                {
                    var image = Layer(null);
                    image.style.backgroundImage = Background.FromTexture2D(picture as Texture2D);
                    image.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
                    disc.Add(image);
                }
            }
            else
            {
                var q = Text("?", 220f, new Color(1f, 0.24f, 0.43f, 0.55f), "f-head");
                q.style.position = Position.Absolute;
                q.style.left = 0f;
                q.style.right = 0f;
                q.style.top = 0f;
                q.style.bottom = 0f;
                q.style.unityTextAlign = TextAnchor.MiddleCenter;
                disc.Add(q);
            }

            layer.Add(disc);

            // 蟄・            var cap = new VisualElement { pickingMode = PickingMode.Ignore };
            cap.style.position = Position.Absolute;
            cap.style.left = 0f;
            cap.style.right = 0f;
            cap.style.bottom = 40f;
            cap.style.alignItems = Align.Center;
            var c1 = Text("SPECIAL ARTS", 28f, color, "f-head", 14f);
            var c2 = GlitchText(deny ? "・滂ｼ滂ｼ・ : special.Name, 88f, deny ? new Color(1f, 0.6f, 0.69f) : Color.white);
            var c3 = Text(deny ? "繝・・繧ｿ縺後≠繧翫∪縺帙ｓ" : HandName(special.Hand) + "縲・懊螽∝鴨 " + special.Power, 24f, new Color(1f, 1f, 1f, 0.8f), "f-bold");
            c1.style.opacity = 0f;
            c2.style.opacity = 0f;
            c3.style.opacity = 0f;
            cap.Add(c1);
            cap.Add(c2);
            cap.Add(c3);
            layer.Add(cap);

            Label denied = null;
            if (deny)
            {
                denied = Text("ACCESS DENIED", 72f, Rose, "f-head", 8f);
                denied.style.position = Position.Absolute;
                denied.style.width = 900f;
                denied.style.left = cx - 450f;
                denied.style.top = cy - 60f;
                denied.style.unityTextAlign = TextAnchor.MiddleCenter;
                denied.style.backgroundColor = new Color(0f, 0f, 0f, 0.8f);
                SetBorder(denied, Rose, 5f);
                denied.style.rotate = new Rotate(-8f);
                denied.style.opacity = 0f;
                layer.Add(denied);
            }

            _fx.Tween(0.2f, t => layer.style.opacity = t, 0f, null, layer);
            _fx.Tween(0.5f, t => beam.style.opacity = t * 0.9f, 0f, null, beam);
            _fx.Tween(0.5f, t => ringScale = Mathf.Lerp(0.3f, 1f, BattleEffects.OutBack(t)), 0.15f, null, rings);
            _fx.Tween(0.45f, t =>
            {
                var s = BattleEffects.OutBack(t, 2.2f);
                disc.style.scale = new Scale(new Vector3(s, s, 1f));
            }, 0.35f, null, disc);
            _fx.Tween(0.2f, t => c1.style.opacity = t, 0.6f, null, c1);
            _fx.Tween(0.3f, t => c3.style.opacity = t, 1f, null, c3);
            yield return Wait(0.7f);
            GlitchIn(c2);
            yield return Wait(0.3f);
            _fx.Shake(true);
            _fx.Burst(cx, cy, deny ? Rose : Gold, deny ? 40 : 110, 22f, Particles());
            if (deny)
            {
                yield return Wait(0.35f);
                GlitchIn(denied);
                _fx.Shake(true);
                Glitch();
            }

            yield return Wait(deny ? 1.1f : 1.4f);
            _fx.Tween(0.25f, t => layer.style.opacity = 1f - t, 0f, layer.RemoveFromHierarchy, layer);
            yield return Wait(0.25f);
        }

        /// <summary>VS・壼ｷｦ蜿ｳ縺ｫ2莠ｺ縲√∪繧謎ｸｭ縺ｫ髮ｷ縺瑚誠縺｡縺ｦ逕ｻ髱｢縺檎區縺丞・繧九ゅ◎縺ｮ縺ゅ→繧・VS 縺ｮ縺ｾ繧上ｊ縺ｧ髮ｻ豌励′繝舌メ繝舌メ縺礼ｶ壹￠繧九・/summary>
        private IEnumerator PlayVs(Side own, Side rival)
        {
            var layer = Layer(null);
            layer.style.backgroundColor = new Color(0.008f, 0.016f, 0.04f);
            _root.Add(layer);
            Glitch();

            var halves = new[] { Half(own.Chibi, true), Half(rival.Chibi, false) };
            foreach (var half in halves)
            {
                half.style.opacity = 0f;
                layer.Add(half);
                _fx.Tween(0.35f, t => half.style.opacity = t, 0f, null, half);
            }

            var core = Rect(W / 2f - 4f, 0f, 8f, H, Color.white);
            core.style.scale = new Scale(new Vector3(1f, 0f, 1f));
            layer.Add(core);
            _fx.Tween(0.3f, t => core.style.scale = new Scale(new Vector3(1f, t, 1f)), 0.25f, null, core);

            var strikes = new List<float>();
            var bolts = Painter((p, clock) => DrawBolts(p, clock, strikes));
            layer.Add(bolts);

            var vs = new VisualElement { pickingMode = PickingMode.Ignore };
            vs.style.position = Position.Absolute;
            vs.style.width = 600f;
            vs.style.left = W / 2f - 300f;
            vs.style.top = H * 0.44f - 110f;
            vs.style.alignItems = Align.Center;
            vs.style.opacity = 0f;
            vs.Add(GlitchText("VS", 170f, Color.white));
            layer.Add(vs);
            _fx.Tween(0.3f, t =>
            {
                var s = Mathf.Lerp(3f, 1f, BattleEffects.OutBack(t));
                vs.style.scale = new Scale(new Vector3(s, s, 1f));
                vs.style.opacity = t;
            }, 0.55f, null, vs);
            _tickers.Add(clock =>
            {
                // VS 縺ｮ譁・ｭ励・蟆上＆縺上・繧九∴繧・                if (vs.resolvedStyle.opacity >= 0.99f)
                {
                    vs.style.translate = new Translate((float)(_random.NextDouble() - 0.5) * 10f, (float)(_random.NextDouble() - 0.5) * 6f);
                }
            });

            var flash = Layer(null);
            flash.style.backgroundColor = new Color(0.91f, 0.98f, 1f);
            flash.style.opacity = 0f;
            layer.Add(flash);

            var names = new[] { NamePlate(own.Card.Name, true), NamePlate(rival.Card.Name, false) };
            foreach (var plate in names)
            {
                plate.style.opacity = 0f;
                layer.Add(plate);
            }

            layer.Add(Scanlines());

            yield return Wait(0.22f);
            void Strike(bool big)
            {
                strikes.Add(_fx.Clock);
                _fx.Tween(0.45f, t => flash.style.opacity = big ? (t < 0.15f ? 0.95f - t * 5f : t < 0.25f ? 0.8f : 0.8f * (1f - t)) : 0.3f * (1f - t), 0f, null, flash);
                if (big)
                {
                    _fx.Shake(true);
                    _fx.Burst(W / 2f, H * 0.44f, new Color(0.75f, 0.96f, 1f), 120, 24f, Particles());
                }
                else
                {
                    _fx.Burst(W / 2f, H * 0.44f, _random.NextDouble() < 0.5 ? Cyan : Rose, 30, 16f, Particles());
                }
            }

            Strike(true);
            var start = _fx.Clock;
            _tickers.Add(clock =>
            {
                if (clock - start > 0.6f && _random.NextDouble() < 0.02)
                {
                    Strike(false);
                }
            });
            yield return Wait(0.5f);
            foreach (var plate in names)
            {
                GlitchIn(plate);
            }

            // 鬟帙・縺励◆縺ｨ縺阪ｂ縲〃S 縺ｮ蠖｢縺ｯ蟆代＠隕九○縺ｦ縺九ｉ繝舌ヨ繝ｫ縺ｸ
            var hold = _skip ? 1.0f : 1.9f;
            for (var t = 0f; t < hold; t += 0.05f)
            {
                yield return Wait(0.05f);
            }

            _fx.Tween(0.25f, t => _root.style.opacity = 1f - t, 0f, null, _root);
            yield return Wait(0.25f);
        }

        // ================= 豎ｺ蜍昴・莠穂ｸ奇ｼ壹メ繝｣繝ｳ繝斐が繝ｳ・井ｸ贋ｹ励○縺ｮ3縺､・・=================

        /// <summary>
        /// 逕ｻ髱｢縺梧囓縺上↑縺｣縺ｦ驥代・蜈峨・遲九′蝗槭ｊ縲∬ｵ､縺・薫VERLOAD縲阪ゆｸ贋ｹ励○縺ｮ繝√Ε繝ｼ繝縺後∝ｷｦ繝ｻ縺ｾ繧謎ｸｭ繝ｻ蜿ｳ縺ｫ1縺､縺壹▽蝗槭ｊ縺ｪ縺後ｉ鬟帙・蜃ｺ縺吶・縺､逶ｮ縺ｧ逋ｽ縺丞・繧九・        /// </summary>
        public IEnumerator PlayOverload(IReadOnlyList<AbilityDef> bonus)
        {
            _tickers.Clear();
            _root = Layer("bt-overload");
            _host.Add(_root);
            var dim = Layer(null);
            dim.style.backgroundColor = new Color(0.08f, 0.05f, 0f, 0.86f);
            _root.Add(dim);
            var spin = 0f;
            var rays = Painter((p, clock) =>
            {
                spin = clock * 0.9f;
                for (var i = 0; i < 26; i++)
                {
                    var a = spin + i * Mathf.PI * 2f / 26f;
                    p.fillColor = new Color(1f, 0.82f, 0.25f, 0.13f);
                    p.BeginPath();
                    p.MoveTo(new Vector2(W / 2f, H * 0.36f));
                    p.LineTo(new Vector2(W / 2f + Mathf.Cos(a) * 1400f, H * 0.36f + Mathf.Sin(a) * 1400f));
                    p.LineTo(new Vector2(W / 2f + Mathf.Cos(a + 0.07f) * 1400f, H * 0.36f + Mathf.Sin(a + 0.07f) * 1400f));
                    p.ClosePath();
                    p.Fill();
                }
            });
            _root.Add(rays);
            var warn = Text("OVERLOAD", 66f, Rose, "f-head", 10f);
            warn.style.position = Position.Absolute;
            warn.style.left = 0f;
            warn.style.right = 0f;
            warn.style.top = 50f;
            warn.style.unityTextAlign = TextAnchor.MiddleCenter;
            _root.Add(warn);
            _root.style.opacity = 0f;
            _fx.Tween(0.25f, t => _root.style.opacity = t, 0f, null, _root);
            _fx.Tween(0.5f, t => warn.style.opacity = t < 0.2f ? 1f : t < 0.4f ? 0.2f : t < 0.6f ? 1f : t < 0.8f ? 0.3f : 1f, 0f, null, warn);
            _fx.Shake(true);
            _fx.Burst(W / 2f, H * 0.4f, Gold, 80, 22f, Particles());
            yield return Wait(0.45f);

            var hues = new Color[] { Gold, new Color32(93, 255, 176, 255), new Color32(201, 139, 255, 255) };
            var xs = new[] { W * 0.2f, W * 0.5f, W * 0.8f };
            for (var i = 0; i < bonus.Count && i < 3; i++)
            {
                var color = (Color)hues[i];
                var item = BonusCharm(bonus[i], color, i);
                item.style.left = xs[i] - 260f;
                _root.Add(item);
                _fx.Tween(0.42f, t =>
                {
                    var s = t < 0.6f ? Mathf.Lerp(0.1f, 1.18f, t / 0.6f) : Mathf.Lerp(1.18f, 1f, (t - 0.6f) / 0.4f);
                    item.style.scale = new Scale(new Vector3(s, s, 1f));
                    item.style.rotate = new Rotate(Mathf.Lerp(-120f, 0f, BattleEffects.OutCubic(t)));
                    item.style.opacity = 1f;
                }, 0f, null, item);
                _fx.Shake(i == 2);
                _fx.Burst(xs[i], H * 0.62f, color, 70, 20f, Particles());
                if (i == 2)
                {
                    var white = Layer(null);
                    white.style.backgroundColor = Color.white;
                    _root.Add(white);
                    _fx.Tween(0.2f, t => white.style.opacity = 1f - t, 0.12f, white.RemoveFromHierarchy, white);
                }

                yield return Wait(0.42f);
            }

            yield return Wait(1.3f);
            _fx.Tween(0.3f, t => _root.style.opacity = 1f - t, 0f, null, _root);
            yield return Wait(0.3f);
            Close();
        }

        private VisualElement BonusCharm(AbilityDef charm, Color color, int index)
        {
            var box = new VisualElement { pickingMode = PickingMode.Ignore };
            box.style.position = Position.Absolute;
            box.style.top = H * 0.5f;
            box.style.width = 520f;
            box.style.alignItems = Align.Center;
            box.style.opacity = 0f;
            var medal = new VisualElement();
            medal.style.width = 170f;
            medal.style.height = 170f;
            SetRadius(medal, 85f);
            SetBorder(medal, Color.white, 4f);
            medal.style.backgroundColor = color;
            var picture = _art != null ? _art.CharmPicture(charm.Id) : null;
            if (picture != null)
            {
                var image = Layer(null);
                image.style.backgroundImage = Background.FromTexture2D(picture);
                image.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
                image.style.left = 20f;
                image.style.top = 20f;
                image.style.right = 20f;
                image.style.bottom = 20f;
                medal.Add(image);
            }

            box.Add(medal);
            box.Add(Text("BONUS CHARM 0" + (index + 1), 18f, color, "f-head", 4f));
            box.Add(Text(charm.Name, 44f, Color.white, "f-head"));
            if (!string.IsNullOrEmpty(charm.Description))
            {
                var description = Text(JeanKenChan.Core.Text.Kinsoku.Apply(charm.Description), 20f, new Color(1f, 1f, 1f, 0.85f), "f-bold");
                description.style.whiteSpace = WhiteSpace.Normal;
                description.style.unityTextAlign = TextAnchor.UpperCenter;
                description.style.maxWidth = 460f;
                box.Add(description);
            }

            return box;
        }

        // ================= 驛ｨ蜩・=================

        private IEnumerator Wait(float seconds)
        {
            if (_skip)
            {
                yield break;
            }

            var end = _fx.Clock + seconds;
            while (_fx.Clock < end && !_skip)
            {
                yield return null;
            }
        }

        private VisualElement Particles()
        {
            if (_particles == null || _particles.panel == null)
            {
                _particles = Layer(null);
            }

            _particles.BringToFront();
            if (_particles.parent != _root && _root != null)
            {
                _root.Add(_particles);
            }

            return _particles;
        }

        /// <summary>逕ｻ髱｢縺ｫ縲∵ｰｴ濶ｲ縺ｨ襍､縺ｮ讓ｪ縺ｮ蟶ｯ縺後後じ繝・阪→襍ｰ繧九・/summary>
        private void Glitch()
        {
            if (_root == null)
            {
                return;
            }

            _glitch?.RemoveFromHierarchy();
            _glitch = Layer(null);
            _glitch.Add(Rect(0f, H * 0.30f, W, H * 0.03f, new Color(Cyan.r, Cyan.g, Cyan.b, 0.33f)));
            _glitch.Add(Rect(0f, H * 0.61f, W, H * 0.03f, new Color(Rose.r, Rose.g, Rose.b, 0.33f)));
            _root.Add(_glitch);
            var glitch = _glitch;
            _fx.Tween(0.3f, t =>
            {
                var step = (int)(t * 3f);
                glitch.style.translate = new Translate(step == 0 ? -58f : step == 1 ? 77f : 0f, step == 1 ? 40f : 0f);
                glitch.style.opacity = step < 2 ? 1f : 0f;
            }, 0f, glitch.RemoveFromHierarchy, glitch);
        }

        /// <summary>繝弱う繧ｺ縺ｧ荵ｱ繧後↑縺後ｉ蜃ｺ繧具ｼ医★繧後※縺｡繧峨▽縺・※縲∵ｭ｢縺ｾ繧具ｼ峨・/summary>
        private void GlitchIn(VisualElement element)
        {
            if (element == null)
            {
                return;
            }

            _fx.Tween(0.45f, t =>
            {
                var step = (int)(t * 10f);
                float x;
                float opacity;
                switch (step)
                {
                    case 0:
                    case 1:
                        x = -12f;
                        opacity = 1f;
                        break;
                    case 2:
                    case 3:
                        x = 8f;
                        opacity = 1f;
                        break;
                    case 4:
                    case 5:
                        x = -4f;
                        opacity = 0.4f;
                        break;
                    default:
                        x = 0f;
                        opacity = 1f;
                        break;
                }

                element.style.translate = new Translate(x, 0f);
                element.style.opacity = opacity;
            }, 0f, null, element);
        }

        private void PanelIn(VisualElement panel)
        {
            _fx.Tween(0.35f, t =>
            {
                var s = Mathf.Lerp(0.2f, 1f, BattleEffects.OutBack(t, 1.3f));
                panel.style.scale = new Scale(new Vector3(1f, s, 1f));
                panel.style.translate = new Translate(0f, (1f - t) * 14f);
                panel.style.opacity = Mathf.Clamp01(t * 2f);
            }, 0f, null, panel);
        }

        private VisualElement ArtsPanel(Fighter fighter, int handIndex)
        {
            var color = HandColors[handIndex];
            var panel = Box(Panel, new Color(1f, 1f, 1f, 0.19f), 1f);
            panel.style.flexGrow = 1f;
            panel.style.flexBasis = 0f;
            panel.style.borderTopWidth = 4f;
            panel.style.borderTopColor = color;
            panel.style.paddingLeft = 10f;
            panel.style.paddingRight = 10f;
            panel.style.paddingTop = 8f;
            panel.style.paddingBottom = 10f;
            var head = new VisualElement();
            head.style.flexDirection = FlexDirection.Row;
            head.style.justifyContent = Justify.SpaceBetween;
            head.Add(Text(HandLatin[handIndex], 16f, color, "f-head", 3f));
            head.Add(Text(HandNames[handIndex], 16f, color, "f-head"));
            panel.Add(head);
            foreach (var slot in new[] { WeaponSlot.Main, WeaponSlot.Sub })
            {
                var weapon = fighter?.Deck?.Get(Hands[handIndex], slot);
                if (weapon != null && weapon.IsBareHand)
                {
                    weapon = null;
                }

                var row = new VisualElement();
                row.style.flexDirection = FlexDirection.Row;
                row.style.alignItems = Align.Center;
                row.style.marginTop = 8f;
                var icon = new VisualElement();
                icon.style.width = 52f;
                icon.style.height = 52f;
                icon.style.flexShrink = 0f;
                SetRadius(icon, 6f);
                SetBorder(icon, weapon != null ? color : new Color(1f, 1f, 1f, 0.25f), 2f);
                icon.style.backgroundColor = new Color(0.07f, 0.07f, 0.1f);
                icon.style.overflow = Overflow.Hidden;
                var picture = weapon != null ? ArtPicture(weapon) : null;
                if (picture != null)
                {
                    icon.style.backgroundImage = Background.FromTexture2D(picture as Texture2D);
                    icon.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
                }
                else
                {
                    var letter = Text(weapon != null ? HandShort[handIndex] : "窶・, 20f, new Color(1f, 1f, 1f, 0.45f), "f-head");
                    letter.style.flexGrow = 1f;
                    letter.style.unityTextAlign = TextAnchor.MiddleCenter;
                    icon.Add(letter);
                }

                row.Add(icon);
                var texts = new VisualElement();
                texts.style.marginLeft = 10f;
                texts.style.flexShrink = 1f;
                texts.style.overflow = Overflow.Hidden;
                texts.Add(Text(slot == WeaponSlot.Main ? "MAIN" : "SUB", 13f, new Color(1f, 1f, 1f, 0.55f), "f-head", 2f));
                var name = Text(weapon != null ? weapon.Name : "縺ｪ縺・, 22f, weapon != null ? Color.white : new Color(1f, 1f, 1f, 0.4f), "f-head");
                name.style.whiteSpace = WhiteSpace.NoWrap;
                name.style.textOverflow = TextOverflow.Ellipsis;
                name.style.overflow = Overflow.Hidden;
                texts.Add(name);
                row.Add(texts);
                panel.Add(row);
            }

            return panel;
        }

        private VisualElement Chip(string caption, string name, Texture picture, Color color, bool round)
        {
            var chip = Box(Panel, color, 2f);
            chip.style.flexDirection = FlexDirection.Row;
            chip.style.alignItems = Align.Center;
            chip.style.paddingLeft = 6f;
            chip.style.paddingRight = 18f;
            chip.style.paddingTop = 6f;
            chip.style.paddingBottom = 6f;
            chip.style.marginRight = 14f;
            chip.style.marginBottom = 8f;
            var icon = new VisualElement();
            icon.style.width = 54f;
            icon.style.height = 54f;
            SetRadius(icon, 27f);
            SetBorder(icon, color, 2f);
            icon.style.overflow = Overflow.Hidden;
            icon.style.backgroundColor = round ? color : new Color(0.1f, 0f, 0.03f);
            if (picture != null)
            {
                icon.style.backgroundImage = Background.FromTexture2D(picture as Texture2D);
                icon.style.backgroundSize = new BackgroundSize(round ? BackgroundSizeType.Contain : BackgroundSizeType.Cover);
            }
            else
            {
                var q = Text("?", 26f, color, "f-head");
                q.style.flexGrow = 1f;
                q.style.unityTextAlign = TextAnchor.MiddleCenter;
                icon.Add(q);
            }

            chip.Add(icon);
            var texts = new VisualElement();
            texts.style.marginLeft = 10f;
            texts.Add(Text(caption, 14f, color, "f-head", 3f));
            texts.Add(Text(name, 26f, Color.white, "f-head"));
            chip.Add(texts);
            return chip;
        }

        private VisualElement Live(bool left)
        {
            var live = new VisualElement { pickingMode = PickingMode.Ignore };
            live.style.position = Position.Absolute;
            live.style.top = 40f;
            if (left)
            {
                live.style.left = 58f;
            }
            else
            {
                live.style.right = 58f;
            }

            live.style.flexDirection = FlexDirection.Row;
            live.style.alignItems = Align.Center;
            var dot = new VisualElement();
            dot.style.width = 14f;
            dot.style.height = 14f;
            SetRadius(dot, 7f);
            dot.style.backgroundColor = (Color)new Color32(255, 45, 68, 255);
            dot.style.marginRight = 8f;
            live.Add(dot);
            var label = Text("LIVE縲RSP TOURNAMENT", 18f, Color.white, "f-head", 2f);
            label.style.backgroundColor = new Color(0f, 0f, 0f, 0.6f);
            label.style.paddingLeft = 12f;
            label.style.paddingRight = 12f;
            label.style.paddingTop = 3f;
            label.style.paddingBottom = 3f;
            label.style.borderLeftWidth = 5f;
            label.style.borderLeftColor = (Color)new Color32(255, 45, 68, 255);
            live.Add(label);
            _tickers.Add(clock => dot.style.opacity = clock % 1f < 0.5f ? 1f : 0.2f);
            return live;
        }

        private VisualElement Half(Texture chibi, bool left)
        {
            var half = new VisualElement { pickingMode = PickingMode.Ignore };
            half.style.position = Position.Absolute;
            half.style.top = 0f;
            half.style.bottom = 0f;
            half.style.width = W / 2f;
            half.style.left = left ? 0f : W / 2f;
            half.style.overflow = Overflow.Hidden;
            half.style.backgroundColor = left ? new Color(0.03f, 0.13f, 0.26f) : new Color(0.26f, 0.03f, 0.1f);
            var glow = ChibiImage(chibi, left ? Cyan : Rose, 0.5f);
            glow.style.scale = new Scale(new Vector3(1.03f, 1.015f, 1f));
            var image = ChibiImage(chibi, Color.white, 1f);
            foreach (var e in new[] { glow, image })
            {
                e.style.left = W / 4f - 450f;
            }

            half.Add(glow);
            half.Add(image);
            return half;
        }

        private VisualElement NamePlate(string name, bool left)
        {
            var plate = Text(name, 52f, Color.white, "f-head");
            plate.style.position = Position.Absolute;
            plate.style.bottom = 70f;
            plate.style.backgroundColor = Panel;
            plate.style.paddingLeft = 30f;
            plate.style.paddingRight = 30f;
            plate.style.paddingTop = 4f;
            plate.style.paddingBottom = 6f;
            if (left)
            {
                plate.style.left = 115f;
                plate.style.borderLeftWidth = 5f;
                plate.style.borderLeftColor = Cyan;
            }
            else
            {
                plate.style.right = 115f;
                plate.style.borderRightWidth = 5f;
                plate.style.borderRightColor = Rose;
            }

            return plate;
        }

        private VisualElement ChibiImage(Texture chibi, Color tint, float alpha)
        {
            var image = new VisualElement { pickingMode = PickingMode.Ignore };
            image.style.position = Position.Absolute;
            image.style.bottom = 0f;
            image.style.left = 0f;
            image.style.width = 900f;
            image.style.height = 1060f;
            if (chibi != null)
            {
                image.style.backgroundImage = Background.FromTexture2D(chibi as Texture2D);
            }

            image.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
            image.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Bottom);
            image.style.unityBackgroundImageTintColor = new Color(tint.r, tint.g, tint.b, alpha);
            return image;
        }

        private VisualElement Scanlines()
        {
            return Painter((p, clock) =>
            {
                p.strokeColor = new Color(0f, 0f, 0f, 0.18f);
                p.lineWidth = 3f;
                p.BeginPath();
                for (var y = 0f; y < H; y += 7f)
                {
                    p.MoveTo(new Vector2(0f, y));
                    p.LineTo(new Vector2(W, y));
                }

                p.Stroke();
            }, false);
        }

        // ---- 謠上￥ ----

        private void DrawFloor(Painter2D p, Color hc, float clock)
        {
            // 驕霑代・縺､縺・◆蜈峨・譬ｼ蟄舌・蠎奇ｼ育判髱｢縺ｮ荳句濠蛻・ｼ峨よｨｪ縺ｮ邱壹・謇句燕縺ｫ豬√ｌ繧・            var horizon = H * 0.56f;
            p.strokeColor = new Color(hc.r, hc.g, hc.b, 0.3f);
            p.lineWidth = 2f;
            p.BeginPath();
            for (var i = -14; i <= 14; i++)
            {
                p.MoveTo(new Vector2(W / 2f + i * 40f, horizon));
                p.LineTo(new Vector2(W / 2f + i * 260f, H));
            }

            var phase = (clock / 1.2f) % 1f;
            for (var k = 0; k < 9; k++)
            {
                var d = (k + phase) / 9f;
                var y = horizon + (H - horizon) * d * d;
                p.MoveTo(new Vector2(0f, y));
                p.LineTo(new Vector2(W, y));
            }

            p.Stroke();

            // 蜈峨・邵ｦ邱・            p.strokeColor = new Color(hc.r, hc.g, hc.b, 0.12f);
            p.lineWidth = 3f;
            p.BeginPath();
            for (var x = 120f; x < W; x += 300f)
            {
                p.MoveTo(new Vector2(x, 0f));
                p.LineTo(new Vector2(x, horizon));
            }

            p.Stroke();
        }

        private static void DrawVignette(Painter2D p)
        {
            for (var i = 0; i < 8; i++)
            {
                var inset = i * 26f;
                p.strokeColor = new Color(0f, 0f, 0f, 0.09f);
                p.lineWidth = 60f;
                p.BeginPath();
                p.MoveTo(new Vector2(inset, inset));
                p.LineTo(new Vector2(W - inset, inset));
                p.LineTo(new Vector2(W - inset, H - inset));
                p.LineTo(new Vector2(inset, H - inset));
                p.ClosePath();
                p.Stroke();
            }
        }

        private static void DrawFootRings(Painter2D p, float cx, float cy, Color hc, float clock)
        {
            var rx = 400f;
            var ry = 90f;
            p.strokeColor = hc;
            p.lineWidth = 4f;
            // 螟悶・轤ｹ邱壹・霈ｪ・医ｆ縺｣縺上ｊ蝗槭ｋ・・            for (var i = 0; i < 36; i++)
            {
                var a = clock * 0.7f + i * Mathf.PI * 2f / 36f;
                p.BeginPath();
                p.MoveTo(Ellipse(cx, cy, rx, ry, a));
                p.LineTo(Ellipse(cx, cy, rx, ry, a + 0.09f));
                p.Stroke();
            }

            // 荳ｭ縺ｮ霈ｪ・磯・↓蝗槭ｋ縲∝・繧檎岼縺､縺搾ｼ・            p.lineWidth = 2f;
            for (var k = 0; k < 2; k++)
            {
                var a0 = -clock * 1.6f + k * Mathf.PI;
                p.BeginPath();
                for (var s = 0; s <= 24; s++)
                {
                    var a = a0 + s * 0.09f;
                    var pt = Ellipse(cx, cy, rx * 0.8f, ry * 0.8f, a);
                    if (s == 0)
                    {
                        p.MoveTo(pt);
                    }
                    else
                    {
                        p.LineTo(pt);
                    }
                }

                p.Stroke();
            }

            p.strokeColor = new Color(hc.r, hc.g, hc.b, 0.6f);
            p.lineWidth = 8f;
            for (var k = 0; k < 2; k++)
            {
                var a0 = clock * 1.1f + k * Mathf.PI + Mathf.PI / 2f;
                p.BeginPath();
                for (var s = 0; s <= 14; s++)
                {
                    var pt = Ellipse(cx, cy, rx * 0.56f, ry * 0.56f, a0 + s * 0.09f);
                    if (s == 0)
                    {
                        p.MoveTo(pt);
                    }
                    else
                    {
                        p.LineTo(pt);
                    }
                }

                p.Stroke();
            }
        }

        private static void DrawSpecialRings(Painter2D p, float cx, float cy, Color color, float clock, float scale)
        {
            // 逶ｮ逶帙ｊ縺ｮ霈ｪ
            var tickR = 460f * scale;
            p.strokeColor = new Color(color.r, color.g, color.b, 0.8f);
            p.lineWidth = 2f;
            p.BeginPath();
            for (var i = 0; i < 60; i++)
            {
                var a = i * Mathf.PI * 2f / 60f;
                p.MoveTo(new Vector2(cx + Mathf.Cos(a) * tickR, cy + Mathf.Sin(a) * tickR));
                p.LineTo(new Vector2(cx + Mathf.Cos(a) * (tickR + 22f * scale), cy + Mathf.Sin(a) * (tickR + 22f * scale)));
            }

            p.Stroke();

            // 轤ｹ邱壹・霈ｪ繝ｻ蛻・ｌ逶ｮ縺ｮ縺ゅｋ霈ｪ・医◎繧後◇繧後・蜷代″縺ｫ蝗槭ｋ・・            var r1 = 345f * scale;
            p.strokeColor = color;
            p.lineWidth = 4f;
            for (var i = 0; i < 40; i++)
            {
                var a = clock + i * Mathf.PI * 2f / 40f;
                p.BeginPath();
                p.Arc(new Vector2(cx, cy), r1, a * Mathf.Rad2Deg, (a + 0.08f) * Mathf.Rad2Deg);
                p.Stroke();
            }

            p.lineWidth = 2f;
            p.BeginPath();
            p.Arc(new Vector2(cx, cy), 318f * scale, -clock * 140f, -clock * 140f + 270f);
            p.Stroke();
            p.lineWidth = 9f;
            for (var k = 0; k < 2; k++)
            {
                var start = clock * 200f + k * 180f;
                p.BeginPath();
                p.Arc(new Vector2(cx, cy), 375f * scale, start, start + 70f);
                p.Stroke();
            }
        }

        private void DrawBolts(Painter2D p, float clock, List<float> strikes)
        {
            var cx = W / 2f;
            var cy = H * 0.44f;
            var r = W * 0.12f;
            strikes.RemoveAll(s => clock - s > 0.38f);
            foreach (var s in strikes)
            {
                for (var i = 0; i < 3; i++)
                {
                    Bolt(p, cx + Rand(-0.04f, 0.04f) * W, -H * 0.05f, cx + Rand(-0.02f, 0.02f) * W, cy, 7f, i % 2 == 1 ? Rose : Cyan, true);
                }

                Bolt(p, cx, cy, cx + Rand(-0.025f, 0.025f) * W, H * 1.05f, 6f, Color.white, true);
            }

            var count = 3 + _random.Next(3);
            for (var i = 0; i < count; i++)
            {
                var a = Rand(0f, Mathf.PI * 2f);
                var a2 = a + Rand(-0.6f, 0.6f);
                var r2 = r * Rand(1.15f, 1.75f);
                Bolt(p, cx + Mathf.Cos(a) * r, cy + Mathf.Sin(a) * r, cx + Mathf.Cos(a2) * r2, cy + Mathf.Sin(a2) * r2, 2.6f, Mathf.Cos(a) < 0 ? Cyan : Rose, false);
            }

            if (_random.NextDouble() < 0.55)
            {
                Bolt(p, cx - r * 0.9f, cy + Rand(-0.5f, 0.5f) * r, W * Rand(0.12f, 0.3f), H * Rand(0.25f, 0.75f), 3.4f, Cyan, true);
            }

            if (_random.NextDouble() < 0.55)
            {
                Bolt(p, cx + r * 0.9f, cy + Rand(-0.5f, 0.5f) * r, W * Rand(0.7f, 0.88f), H * Rand(0.25f, 0.75f), 3.4f, Rose, true);
            }

            Bolt(p, cx, 0f, cx, H, 2.2f, _random.NextDouble() < 0.5 ? Cyan : Rose, false);
        }

        private void Bolt(Painter2D p, float x1, float y1, float x2, float y2, float width, Color color, bool branchy)
        {
            var points = BoltPath(x1, y1, x2, y2, Vector2.Distance(new Vector2(x1, y1), new Vector2(x2, y2)) * 0.28f);
            DrawPolyline(p, points, width * 2.6f, new Color(color.r, color.g, color.b, 0.5f));
            DrawPolyline(p, points, width, Color.white);
            if (!branchy)
            {
                return;
            }

            for (var i = 2; i < points.Count - 2; i += 9)
            {
                if (_random.NextDouble() < 0.35)
                {
                    var from = points[i];
                    var dir = (points[i + 1] - points[i - 1]).normalized;
                    var angle = Mathf.Atan2(dir.y, dir.x) + (_random.NextDouble() < 0.5 ? -1f : 1f) * Rand(0.4f, 1f);
                    var length = Rand(60f, 200f);
                    var to = from + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * length;
                    var branch = BoltPath(from.x, from.y, to.x, to.y, length * 0.35f);
                    DrawPolyline(p, branch, width * 0.45f * 2.2f, new Color(color.r, color.g, color.b, 0.45f));
                    DrawPolyline(p, branch, width * 0.45f, Color.white);
                }
            }
        }

        private List<Vector2> BoltPath(float x1, float y1, float x2, float y2, float displacement)
        {
            var points = new List<Vector2> { new Vector2(x1, y1), new Vector2(x2, y2) };
            var d = displacement;
            for (var k = 0; k < 5; k++)
            {
                for (var i = points.Count - 1; i > 0; i--)
                {
                    var a = points[i - 1];
                    var b = points[i];
                    var mid = (a + b) / 2f;
                    var delta = b - a;
                    var length = delta.magnitude > 0f ? delta.magnitude : 1f;
                    var offset = Rand(-0.5f, 0.5f) * d;
                    points.Insert(i, new Vector2(mid.x - delta.y / length * offset, mid.y + delta.x / length * offset));
                }

                d *= 0.55f;
            }

            return points;
        }

        private static void DrawPolyline(Painter2D p, List<Vector2> points, float width, Color color)
        {
            p.strokeColor = color;
            p.lineWidth = width;
            p.lineJoin = LineJoin.Round;
            p.lineCap = LineCap.Round;
            p.BeginPath();
            p.MoveTo(points[0]);
            for (var i = 1; i < points.Count; i++)
            {
                p.LineTo(points[i]);
            }

            p.Stroke();
        }

        private static Vector2 Ellipse(float cx, float cy, float rx, float ry, float a)
        {
            return new Vector2(cx + Mathf.Cos(a) * rx, cy + Mathf.Sin(a) * ry);
        }

        private float Rand(float min, float max)
        {
            return min + (float)_random.NextDouble() * (max - min);
        }

        // ---- 蟆上＆縺・％蜈ｷ ----

        private VisualElement Painter(Action<Painter2D, float> draw, bool animate = true)
        {
            var element = Layer(null);
            element.generateVisualContent += context => draw(context.painter2D, _fx.Clock);
            if (animate)
            {
                // 髮ｷ縺ｯ蟆代＠繧ｫ繧ｯ繧ｫ繧ｯ謠上″縺ｪ縺翫☆・医ョ繝｢縺ｨ蜷後§縺・55ms 縺斐→・・                var last = -1f;
                _tickers.Add(clock =>
                {
                    if (clock - last >= 0.055f)
                    {
                        last = clock;
                        element.MarkDirtyRepaint();
                    }
                });
            }

            return element;
        }

        private static VisualElement Layer(string className)
        {
            var layer = new VisualElement { pickingMode = PickingMode.Ignore };
            if (className != null)
            {
                layer.AddToClassList(className);
            }

            layer.style.position = Position.Absolute;
            layer.style.left = 0f;
            layer.style.top = 0f;
            layer.style.right = 0f;
            layer.style.bottom = 0f;
            return layer;
        }

        private static VisualElement Rect(float x, float y, float width, float height, Color color)
        {
            var rect = new VisualElement { pickingMode = PickingMode.Ignore };
            rect.style.position = Position.Absolute;
            rect.style.left = x;
            rect.style.top = y;
            rect.style.width = width;
            rect.style.height = height;
            rect.style.backgroundColor = color;
            return rect;
        }

        private static VisualElement Box(Color fill, Color border, float borderWidth)
        {
            var box = new VisualElement { pickingMode = PickingMode.Ignore };
            box.style.backgroundColor = fill;
            SetBorder(box, border, borderWidth);
            return box;
        }

        private static Label Text(string text, float size, Color color, string font, float spacing = 0f)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            if (font != null)
            {
                label.AddToClassList(font);
            }

            label.style.fontSize = size;
            label.style.color = color;
            label.style.marginLeft = 0f;
            label.style.marginRight = 0f;
            label.style.marginTop = 0f;
            label.style.marginBottom = 0f;
            label.style.paddingLeft = 0f;
            label.style.paddingRight = 0f;
            label.style.paddingTop = 0f;
            label.style.paddingBottom = 0f;
            if (spacing > 0f)
            {
                label.style.letterSpacing = spacing;
            }

            return label;
        }

        /// <summary>濶ｲ縺壹ｌ縺励※蜈峨ｋ螟ｧ縺阪↑蟄暦ｼ郁ｵ､縺ｨ豌ｴ濶ｲ繧貞ｷｦ蜿ｳ縺ｫ縺壹ｉ縺励※驥阪・繧具ｼ峨・/summary>
        private static VisualElement GlitchText(string text, float size, Color? color = null)
        {
            var box = new VisualElement { pickingMode = PickingMode.Ignore };
            var red = Text(text, size, new Color(1f, 0.24f, 0.43f, 0.7f), "f-head");
            var cyan = Text(text, size, new Color(0.21f, 0.88f, 1f, 0.7f), "f-head");
            var white = Text(text, size, color ?? Color.white, "f-head");
            red.style.position = Position.Absolute;
            red.style.left = -4f;
            red.style.top = 0f;
            cyan.style.position = Position.Absolute;
            cyan.style.left = 4f;
            cyan.style.top = 0f;
            red.style.whiteSpace = WhiteSpace.NoWrap;
            cyan.style.whiteSpace = WhiteSpace.NoWrap;
            white.style.whiteSpace = WhiteSpace.NoWrap;
            box.Add(red);
            box.Add(cyan);
            box.Add(white);
            return box;
        }

        private static void SetBorder(VisualElement element, Color color, float width)
        {
            element.style.borderLeftWidth = width;
            element.style.borderRightWidth = width;
            element.style.borderTopWidth = width;
            element.style.borderBottomWidth = width;
            element.style.borderLeftColor = color;
            element.style.borderRightColor = color;
            element.style.borderTopColor = color;
            element.style.borderBottomColor = color;
        }

        private static void SetRadius(VisualElement element, float radius)
        {
            element.style.borderTopLeftRadius = radius;
            element.style.borderTopRightRadius = radius;
            element.style.borderBottomLeftRadius = radius;
            element.style.borderBottomRightRadius = radius;
        }

        private static WeaponDef FirstSpecial(Fighter fighter)
        {
            var specials = fighter?.Deck?.Specials();
            return specials != null && specials.Count > 0 ? specials[0] : null;
        }

        private Texture ArtPicture(WeaponDef weapon)
        {
            if (_art == null || weapon == null)
            {
                return null;
            }

            return (Texture)_art.ArtsPicture(weapon.Id) ?? _art.UiPicture("hand_icon_" + HandKeys[Array.IndexOf(Hands, weapon.Hand)]);
        }

        private static string HandName(Hand hand)
        {
            var index = Array.IndexOf(Hands, hand);
            return index >= 0 ? HandNames[index] : string.Empty;
        }
    }
}
