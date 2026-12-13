using System.Collections;
using System.Collections.Generic;
using JeanKenChan.Core.Minigame;
using JeanKenChan.Game.Art;
using JeanKenChan.Game.Audio;
using JeanKenChan.Core.Progress;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Minigame
{
    /// <summary>
    /// 夏祭りの屋台のミニゲーム「たぬきゲーム」（handoff 49。2026-12-11。形だけ。動かしてから直す）。
    /// 縦長の小さい箱の上で、ちびを左右に動かしてクリック（決定キー）で落とす。Unity の 2D の物理で丸として転がり、
    /// 同じちびが2つふれたら、ふれた所に1つ大きいちびが出る（主人公 → あき → しゃる → すず → たぬき。たぬきどうしはくっつかない）。
    /// 落とせるのは小さいほうから <see cref="MinigameDef.DropCount"/> 個。箱の <see cref="MinigameDef.LimitLine"/> より上でちびが止まるか、
    /// たぬきができたら終わり。終わったら「クリア！」（2026-12-13・本人「クリア！だけでいいかな」）を出して、クリックで閉じる。
    /// 景品（経験値・好感度）は呼ぶ側で <c>DialoguePlayer.FinishMinigame</c> を呼んで入れる。メニューから遊ぶときは景品なし。
    ///
    /// 見た目は会話画面の上に重ねる（画面を少し暗くして、まんなかに箱。左に「つぎ」、右に大きさの順）。
    /// 物理は画面の外の遠いところに置いた見えないオブジェクトで動かし、毎フレーム、絵の位置と回転を合わせる（1 単位 = 100px）。
    /// </summary>
    public sealed class TanukiGame
    {
        /// <summary>撮影用：今遊んでいるたぬきゲーム（無ければ null）。</summary>
        public static TanukiGame Current { get; private set; }

        private const float BoxWidth = 560f;
        private const float BoxHeight = 780f;
        private const float PixelsPerUnit = 100f;

        /// <summary>箱の墨のふちの太さ（USS の .tnk-box と同じ）。</summary>
        private const float BoxBorder = 6f;

        /// <summary>ちびの直径（px）＝ minigames.json の size × これ。</summary>
        private const float SizeToPixels = 0.62f;

        private const float DropCooldown = 0.6f;
        private const float MoveSpeed = 760f;

        /// <summary>線より上で、これだけ止まっていたら終わり（秒）。</summary>
        private const float OverflowSeconds = 1.0f;

        /// <summary>落としてすぐのちびは、線より上にいても数えない（秒）。</summary>
        private const float GraceSeconds = 1.2f;

        private static readonly Color Ink = Rgba(21, 20, 27);

        /// <summary>ちびの丸の地の色（小さい順。黄色は「選んでいる」に使うので使わない）。</summary>
        private static readonly Color[] PieceColors =
        {
            Rgba(255, 247, 227), Rgba(255, 170, 160), Rgba(255, 190, 220), Rgba(150, 210, 255), Rgba(214, 170, 120),
        };

        private readonly MinigameDef _def;
        private readonly ArtLibrary _art;
        private readonly VisualElement _parent;
        private readonly List<TanukiPiece> _pieces = new List<TanukiPiece>();
        private readonly Dictionary<TanukiPiece, VisualElement> _views = new Dictionary<TanukiPiece, VisualElement>();

        private VisualElement _root;
        private VisualElement _box;
        private VisualElement _dropper;
        private VisualElement _next;
        private Label _clear;
        private GameObject _world;
        private Vector2 _origin;

        private float _dropX = BoxWidth / 2f;
        private int _currentIndex;
        private int _nextIndex;
        private float _cooldown;
        private float _overflowTimer;
        private bool _finished;
        private bool _dropRequested;
        private bool _auto;
        private int _autoCount;
        private float _endDelay = -1f;

        /// <summary>いちばん大きく作れたちびの番号（0 から）。</summary>
        public int Reached { get; private set; }

        public TanukiGame(MinigameDef def, ArtLibrary art, VisualElement parent)
        {
            _def = def;
            _art = art;
            _parent = parent;
        }

        /// <summary>遊んで、「クリア！」をクリックで閉じるまで待つ。</summary>
        public IEnumerator Run()
        {
            Current = this;
            Build();
            _currentIndex = RandomDrop();
            _nextIndex = RandomDrop();
            ShowDropper();

            while (!_finished)
            {
                Step(Time.deltaTime);
                Sync();
                yield return null;
            }

            // 「クリア！」→ クリック・決定キーで閉じる
            _clear.style.display = DisplayStyle.Flex;
            _dropper.style.display = DisplayStyle.None;
            SePlayer.Play(SeIds.Notice);
            var closed = false;
            var wait = 0f;
            _root.RegisterCallback<PointerDownEvent>(_ =>
            {
                if (wait > 0.6f)
                {
                    closed = true;
                }
            });
            while (!closed)
            {
                wait += Time.deltaTime;
                Sync();
                var keyboard = Keyboard.current;
                if (wait > 0.6f && (_dropRequested || (keyboard != null &&
                    (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))))
                {
                    closed = true;
                }

                _dropRequested = false;
                yield return null;
            }

            Destroy();
            Current = null;
        }

        /// <summary>撮影用のキー（left / right / drop / auto）。auto は、いろいろな所に自動で落としつづける。</summary>
        public void DevKey(string key)
        {
            switch (key)
            {
                case "left":
                    _dropX = Mathf.Max(DropMin(), _dropX - 80f);
                    break;
                case "right":
                    _dropX = Mathf.Min(DropMax(), _dropX + 80f);
                    break;
                case "drop":
                    _dropRequested = true;
                    break;
                case "auto":
                    _auto = true;
                    break;
            }
        }

        private void Step(float dt)
        {
            _cooldown -= dt;
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed)
                {
                    _dropX -= MoveSpeed * dt;
                }

                if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed)
                {
                    _dropX += MoveSpeed * dt;
                }

                if (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
                {
                    _dropRequested = true;
                }
            }

            if (_auto && _cooldown <= 0f && _endDelay < 0f)
            {
                _autoCount++;
                _dropX = Mathf.Lerp(DropMin(), DropMax(), Mathf.Repeat(_autoCount * 0.37f, 1f));
                _dropRequested = true;
            }

            _dropX = Mathf.Clamp(_dropX, DropMin(), DropMax());
            if (_dropRequested && _cooldown <= 0f && _endDelay < 0f)
            {
                Drop();
            }

            _dropRequested = false;

            foreach (var piece in _pieces)
            {
                piece.Age += dt;
            }

            // たぬきができたら、少し見せてから終わる
            if (_endDelay >= 0f)
            {
                _endDelay -= dt;
                if (_endDelay < 0f)
                {
                    _finished = true;
                }

                return;
            }

            // 線より上で止まっているちびがいたら終わり
            var limitY = BoxHeight * _def.LimitLine / 100f;
            var over = false;
            foreach (var piece in _pieces)
            {
                if (piece.Merged || piece.Age < GraceSeconds)
                {
                    continue;
                }

                var top = (piece.Body.position.y - _origin.y) * PixelsPerUnit + Diameter(piece.Index) / 2f;
                if (top > limitY && piece.Body.linearVelocity.magnitude < 0.6f)
                {
                    over = true;
                    break;
                }
            }

            _overflowTimer = over ? _overflowTimer + dt : 0f;
            if (_overflowTimer > OverflowSeconds)
            {
                _finished = true;
            }
        }

        private void Drop()
        {
            var y = BoxHeight - Diameter(_currentIndex) / 2f - 6f;
            Spawn(_currentIndex, new Vector2(_dropX, y));
            SePlayer.Play(SeIds.Cursor);
            _currentIndex = _nextIndex;
            _nextIndex = RandomDrop();
            _cooldown = DropCooldown;
            ShowDropper();
        }

        /// <summary>同じちびが2つふれた：ふれた所に1つ大きいちびを出す（<see cref="TanukiPiece"/> から呼ぶ）。</summary>
        internal void Merge(TanukiPiece a, TanukiPiece b, Vector2 point)
        {
            var bigger = _def.MergeOf(a.Index);
            if (bigger < 0 || _finished)
            {
                return;
            }

            a.Merged = true;
            b.Merged = true;
            Remove(a);
            Remove(b);
            var local = (point - _origin) * PixelsPerUnit;
            var radius = Diameter(bigger) / 2f;
            local.x = Mathf.Clamp(local.x, radius, BoxWidth - radius);
            local.y = Mathf.Max(local.y, radius);
            var piece = Spawn(bigger, local);
            piece.Age = GraceSeconds;
            SePlayer.Play(SeIds.ExpUp);
            if (bigger > Reached)
            {
                Reached = bigger;
            }

            if (_def.MergeOf(bigger) < 0)
            {
                _endDelay = 0.9f;
            }
        }

        private TanukiPiece Spawn(int index, Vector2 local)
        {
            var go = new GameObject("tanuki_piece_" + index);
            go.transform.SetParent(_world.transform, false);
            go.transform.position = _origin + local / PixelsPerUnit;
            var body = go.AddComponent<Rigidbody2D>();
            body.gravityScale = 1.6f;
            body.angularDamping = 0.4f;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var collider = go.AddComponent<CircleCollider2D>();
            collider.radius = Diameter(index) / 2f / PixelsPerUnit;
            collider.sharedMaterial = new PhysicsMaterial2D { friction = 0.35f, bounciness = 0.08f };
            body.mass = Mathf.Pow(Diameter(index) / 100f, 2f);
            var piece = go.AddComponent<TanukiPiece>();
            piece.Index = index;
            piece.Body = body;
            piece.Game = this;
            _pieces.Add(piece);

            var view = MakePiece(index);
            _box.Add(view);
            _views[piece] = view;
            if (index > Reached)
            {
                Reached = index;
            }

            return piece;
        }

        private void Remove(TanukiPiece piece)
        {
            _pieces.Remove(piece);
            if (_views.TryGetValue(piece, out var view))
            {
                view.RemoveFromHierarchy();
                _views.Remove(piece);
            }

            piece.Game = null;
            Object.Destroy(piece.gameObject);
        }

        /// <summary>物理の位置と回転を、絵に写す。</summary>
        private void Sync()
        {
            foreach (var piece in _pieces)
            {
                if (!_views.TryGetValue(piece, out var view))
                {
                    continue;
                }

                var local = (piece.Body.position - _origin) * PixelsPerUnit;
                var d = Diameter(piece.Index);
                view.style.left = local.x - d / 2f;
                view.style.top = BoxHeight - local.y - d / 2f;
                view.style.rotate = new Rotate(new Angle(-piece.Body.rotation, AngleUnit.Degree));
            }

            var size = Diameter(_currentIndex);
            _dropper.style.left = _dropX - size / 2f;
        }

        private void ShowDropper()
        {
            _dropper.Clear();
            var piece = MakePiece(_currentIndex);
            piece.style.position = Position.Relative;
            _dropper.Add(piece);
            var size = Diameter(_currentIndex);
            _dropper.style.width = size;
            _dropper.style.height = size;
            _dropper.style.top = 6f;

            _next.Clear();
            var next = MakePiece(_nextIndex);
            next.style.position = Position.Relative;
            next.style.scale = new Scale(Vector2.one * 0.8f);
            _next.Add(next);
        }

        private int RandomDrop() => Random.Range(0, Mathf.Max(1, Mathf.Min(_def.DropCount, _def.Pieces.Count)));

        private float Diameter(int index) => _def.Pieces[index].Size * SizeToPixels;

        private float DropMin() => Diameter(_currentIndex) / 2f;

        private float DropMax() => BoxWidth - Diameter(_currentIndex) / 2f;

        /// <summary>ちびの丸（地の色の丸に、墨のふちと、ちびの絵）。</summary>
        private VisualElement MakePiece(int index)
        {
            var d = Diameter(index);
            var circle = new VisualElement { pickingMode = PickingMode.Ignore };
            circle.AddToClassList("tnk-piece");
            circle.style.position = Position.Absolute;
            circle.style.width = d;
            circle.style.height = d;
            circle.style.backgroundColor = PieceColors[Mathf.Clamp(index, 0, PieceColors.Length - 1)];
            var radius = new StyleLength(d / 2f);
            circle.style.borderTopLeftRadius = radius;
            circle.style.borderTopRightRadius = radius;
            circle.style.borderBottomLeftRadius = radius;
            circle.style.borderBottomRightRadius = radius;
            var border = Mathf.Max(3f, d * 0.04f);
            circle.style.borderTopWidth = border;
            circle.style.borderBottomWidth = border;
            circle.style.borderLeftWidth = border;
            circle.style.borderRightWidth = border;
            circle.style.borderTopColor = Ink;
            circle.style.borderBottomColor = Ink;
            circle.style.borderLeftColor = Ink;
            circle.style.borderRightColor = Ink;
            circle.style.overflow = Overflow.Hidden;

            var picture = new VisualElement { pickingMode = PickingMode.Ignore };
            picture.style.position = Position.Absolute;
            picture.style.left = Length.Percent(6);
            picture.style.right = Length.Percent(6);
            picture.style.top = Length.Percent(4);
            picture.style.bottom = Length.Percent(2);
            var texture = _art != null ? _art.Character(_def.Pieces[index].Character, "chibi") : null;
            if (texture != null)
            {
                picture.style.backgroundImage = new StyleBackground(texture);
                picture.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
            }

            circle.Add(picture);
            return circle;
        }

        private void Build()
        {
            _root = new VisualElement { name = "tanuki-game" };
            _root.AddToClassList("tnk-root");
            _root.style.position = Position.Absolute;
            _root.style.left = 0;
            _root.style.top = 0;
            _root.style.right = 0;
            _root.style.bottom = 0;
            _root.pickingMode = PickingMode.Position;

            // 後ろを暗くする（会話画面の暗転と同じ作り）。色はリニアで重なるので、見た目で半分くらい暗くなるよう 0.8 にする
            var dim = new VisualElement { pickingMode = PickingMode.Ignore };
            dim.style.position = Position.Absolute;
            dim.style.left = 0;
            dim.style.top = 0;
            dim.style.right = 0;
            dim.style.bottom = 0;
            dim.style.backgroundColor = Color.black;
            dim.style.opacity = 0.8f;
            _root.Add(dim);

            var title = new Label(_def.Name);
            title.AddToClassList("tnk-title");
            _root.Add(title);

            // 箱（墨のふち・クリーム色の地）
            _box = new VisualElement { name = "tanuki-box", pickingMode = PickingMode.Ignore };
            _box.AddToClassList("tnk-box");
            _box.style.width = BoxWidth + BoxBorder * 2f;
            _box.style.height = BoxHeight + BoxBorder * 2f;
            _root.Add(_box);

            // ここより上で止まったら終わりの線
            var limit = new VisualElement { pickingMode = PickingMode.Ignore };
            limit.AddToClassList("tnk-limit");
            limit.style.top = BoxHeight * (100 - _def.LimitLine) / 100f;
            _box.Add(limit);

            _dropper = new VisualElement { pickingMode = PickingMode.Ignore };
            _dropper.style.position = Position.Absolute;
            _dropper.style.opacity = 0.85f;
            _box.Add(_dropper);

            // 左：つぎ
            var nextPanel = new VisualElement { pickingMode = PickingMode.Ignore };
            nextPanel.AddToClassList("tnk-side");
            nextPanel.AddToClassList("tnk-side--left");
            var nextLabel = new Label("つぎ");
            nextLabel.AddToClassList("tnk-side-label");
            nextPanel.Add(nextLabel);
            _next = new VisualElement { pickingMode = PickingMode.Ignore };
            _next.AddToClassList("tnk-next");
            nextPanel.Add(_next);
            _root.Add(nextPanel);

            // 右：大きさの順（小さい順に上から）
            var ladder = new VisualElement { pickingMode = PickingMode.Ignore };
            ladder.AddToClassList("tnk-side");
            ladder.AddToClassList("tnk-side--right");
            for (var i = 0; i < _def.Pieces.Count; i++)
            {
                var piece = MakePiece(i);
                piece.style.position = Position.Relative;
                piece.style.width = 64;
                piece.style.height = 64;
                var r = new StyleLength(32f);
                piece.style.borderTopLeftRadius = r;
                piece.style.borderTopRightRadius = r;
                piece.style.borderBottomLeftRadius = r;
                piece.style.borderBottomRightRadius = r;
                piece.AddToClassList("tnk-ladder-piece");
                ladder.Add(piece);
                if (i + 1 < _def.Pieces.Count)
                {
                    var arrow = new Label("▼");
                    arrow.AddToClassList("tnk-ladder-arrow");
                    ladder.Add(arrow);
                }
            }

            _root.Add(ladder);

            _clear = new Label("クリア！");
            _clear.AddToClassList("tnk-clear");
            _clear.style.display = DisplayStyle.None;
            _root.Add(_clear);

            // マウス：左右で動かして、クリックで落とす
            _root.RegisterCallback<PointerMoveEvent>(evt =>
            {
                var local = _box.WorldToLocal(evt.position);
                _dropX = local.x;
            });
            _root.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button == 0)
                {
                    var local = _box.WorldToLocal(evt.position);
                    if (!_finished)
                    {
                        _dropX = local.x;
                    }

                    _dropRequested = true;
                }

                evt.StopPropagation();
            });

            _parent.Add(_root);

            // 物理：画面の外の遠いところに、箱の左右と底の壁を置く
            _world = new GameObject("TanukiGameWorld");
            _origin = new Vector2(5000f, 5000f);
            const float thick = 1f;
            var w = BoxWidth / PixelsPerUnit;
            var h = BoxHeight / PixelsPerUnit;
            AddWall(new Vector2(w / 2f, -thick / 2f), new Vector2(w + thick * 2f, thick));
            AddWall(new Vector2(-thick / 2f, h * 1.5f), new Vector2(thick, h * 3f));
            AddWall(new Vector2(w + thick / 2f, h * 1.5f), new Vector2(thick, h * 3f));
        }

        private void AddWall(Vector2 center, Vector2 size)
        {
            var go = new GameObject("tanuki_wall");
            go.transform.SetParent(_world.transform, false);
            go.transform.position = _origin + center;
            var collider = go.AddComponent<BoxCollider2D>();
            collider.size = size;
            collider.sharedMaterial = new PhysicsMaterial2D { friction = 0.4f, bounciness = 0f };
        }

        private void Destroy()
        {
            if (_world != null)
            {
                Object.Destroy(_world);
            }

            _pieces.Clear();
            _views.Clear();
            _root?.RemoveFromHierarchy();
        }

        private static Color Rgba(int r, int g, int b, float a = 1f) => new Color(r / 255f, g / 255f, b / 255f, a);
    }
}
