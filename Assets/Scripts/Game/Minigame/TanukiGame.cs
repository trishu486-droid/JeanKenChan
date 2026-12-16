using System.Collections;
using System.Collections.Generic;
using JeanKenChan.Core.Minigame;
using JeanKenChan.Game.Art;
using JeanKenChan.Game.Audio;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Minigame
{
    /// <summary>
    /// 夏祭りの屋台。顔を落とし、同じ顔を合わせてたぬきを作る。
    /// 線を超えて止まるか、たぬきができたら終了。
    /// 景品（経験値・好感度）は呼ぶ側で <c>DialoguePlayer.FinishMinigame</c> を呼んで入れる。メニューから遊ぶときは景品なし。
    ///
    /// 見た目は会話画面の上に重ねる（画面を少し暗くして、まんなかに箱。左に「つぎ」、右に大きさの順）。
    /// 物理は画面の外の遠いところに置いた見えないオブジェクトで動かし、毎フレーム、絵の位置と回転を合わせる（1 単位 = 100px）。
    /// </summary>
    public sealed class TanukiGame
    {
        /// <summary>撮影用：今遊んでいるたぬきゲーム（無ければ null）。</summary>
        public static TanukiGame Current { get; private set; }

        private const float BoxWidth = 700f;
        private const float BoxHeight = 880f;
        private const float PixelsPerUnit = 100f;

        /// <summary>箱の墨のふちの太さ（USS の .tnk-box と同じ）。</summary>
        private const float BoxBorder = 6f;

        /// <summary>顔の長辺（px）＝ minigames.json の size × これ。</summary>
        private const float SizeToPixels = 0.62f;

        private const float DropCooldown = 0.6f;
        private const float MoveSpeed = 760f;

        /// <summary>線より上で、これだけ止まっていたら終わり（秒）。</summary>
        private const float OverflowSeconds = 1.0f;

        /// <summary>落としてすぐの顔は、線より上にいても数えない（秒）。</summary>
        private const float GraceSeconds = 1.2f;

        private readonly List<Vector2[]> _outlines = new List<Vector2[]>();
        private readonly List<Vector2> _sizes = new List<Vector2>();
        private PhysicsMaterial2D _faceMaterial;
        private PhysicsMaterial2D _wallMaterial;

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

        /// <summary>いちばん大きく作れた顔の番号（0 から）。</summary>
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
                case "final":
                    // たぬきの1つ前の顔を2つ、まん中に重ねて落とす（最後の合体と景品を確かめる用）
                    for (var i = 0; i < _sizes.Count; i++)
                    {
                        var bigger = _def.MergeOf(i);
                        if (bigger >= 0 && _def.MergeOf(bigger) < 0)
                        {
                            var half = _sizes[i] / 2f;
                            Spawn(i, new Vector2(BoxWidth / 2f, half.y + 2f));
                            Spawn(i, new Vector2(BoxWidth / 2f + 20f, half.y * 3f + 10f)).Age = GraceSeconds;
                            break;
                        }
                    }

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

            // 線より上で止まっている顔がいたら終わり
            var limitY = BoxHeight * _def.LimitLine / 100f;
            var over = false;
            foreach (var piece in _pieces)
            {
                if (piece.Merged || piece.Age < GraceSeconds)
                {
                    continue;
                }

                var top = (piece.GetComponent<PolygonCollider2D>().bounds.max.y - _origin.y) * PixelsPerUnit;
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
            var y = BoxHeight - _sizes[_currentIndex].y / 2f - 6f;
            Spawn(_currentIndex, new Vector2(_dropX, y));
            SePlayer.Play(SeIds.Cursor);
            _currentIndex = _nextIndex;
            _nextIndex = RandomDrop();
            _cooldown = DropCooldown;
            _dropX = Mathf.Clamp(_dropX, DropMin(), DropMax());
            ShowDropper();
        }

        /// <summary>同じ顔が2つふれた：ふれた所に1つ大きい顔を出す（<see cref="TanukiPiece"/> から呼ぶ）。</summary>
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
            var half = _sizes[bigger] / 2f;
            local.x = Mathf.Clamp(local.x, half.x, BoxWidth - half.x);
            local.y = Mathf.Max(local.y, half.y);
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
            var collider = go.AddComponent<PolygonCollider2D>();
            collider.SetPath(0, _outlines[index]);
            collider.sharedMaterial = _faceMaterial;
            body.mass = Mathf.Pow(LongSide(index) / 100f, 2f);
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
                var half = _sizes[piece.Index] / 2f;
                view.style.left = local.x - half.x;
                view.style.top = BoxHeight - local.y - half.y;
                view.style.rotate = new Rotate(new Angle(-piece.Body.rotation, AngleUnit.Degree));
            }

            var size = _sizes[_currentIndex];
            _dropper.style.left = _dropX - size.x / 2f;
        }

        private void ShowDropper()
        {
            _dropper.Clear();
            var piece = MakePiece(_currentIndex);
            piece.style.position = Position.Relative;
            _dropper.Add(piece);
            var size = _sizes[_currentIndex];
            _dropper.style.width = size.x;
            _dropper.style.height = size.y;
            _dropper.style.top = 6f;

            _next.Clear();
            var next = MakePiece(_nextIndex);
            next.style.position = Position.Relative;
            next.style.scale = new Scale(Vector2.one * 0.8f);
            _next.Add(next);
        }

        private int RandomDrop() => Random.Range(0, Mathf.Max(1, Mathf.Min(_def.DropCount, _def.Pieces.Count)));

        private float LongSide(int index) => _def.Pieces[index].Size * SizeToPixels;

        private float DropMin() => _sizes[_currentIndex].x / 2f;

        private float DropMax() => BoxWidth - _sizes[_currentIndex].x / 2f;

        // 透明部分を除いた外周を、中心から放射状に拾う。座標は画像も物理も上が正。
        // 細い髪の隙間は埋め、顔ごとに一度だけ計算して使い回す。
        private void PrepareFaces()
        {
            for (var i = 0; i < _def.Pieces.Count; i++)
            {
                var texture = Face(i);
                var size = new Vector2(texture.width, texture.height);
                var scale = LongSide(i) / Mathf.Max(size.x, size.y);
                _sizes.Add(size * scale);
                var pixels = texture.GetPixels32();
                var width = texture.width;
                var points = new List<Vector2>();
                const int samples = 96;
                for (var ray = 0; ray < samples; ray++)
                {
                    var angle = 2f * Mathf.PI * ray / samples;
                    var dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                    var edge = Mathf.Min(size.x / Mathf.Abs(dir.x), size.y / Mathf.Abs(dir.y)) / 2f;
                    for (var r = edge - 0.5f; r > 0f; r -= 1f)
                    {
                        var pixel = size / 2f + dir * r;
                        if (pixels[(int)pixel.y * width + (int)pixel.x].a < 128)
                        {
                            continue;
                        }

                        points.Add(dir * (r * scale / PixelsPerUnit));
                        break;
                    }
                }

                points.Add(points[0]);
                var outline = new List<Vector2>();
                LineUtility.Simplify(points, LongSide(i) * 0.009f / PixelsPerUnit, outline);
                outline.RemoveAt(outline.Count - 1);
                _outlines.Add(outline.ToArray());
            }
        }

        private Texture2D Face(int index) => _art.Character(_def.Pieces[index].Character, "tanuki");

        private VisualElement MakePiece(int index)
        {
            var face = new VisualElement { pickingMode = PickingMode.Ignore };
            face.AddToClassList("tnk-piece");
            face.style.position = Position.Absolute;
            face.style.width = _sizes[index].x;
            face.style.height = _sizes[index].y;
            face.style.backgroundImage = new StyleBackground(Face(index));
            face.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
            return face;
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

            PrepareFaces();
            _root.style.backgroundImage = new StyleBackground(_art.Background("festival"));
            _root.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            var dim = new VisualElement { pickingMode = PickingMode.Ignore };
            dim.AddToClassList("tnk-dim");
            _root.Add(dim);

            var title = new Label(Kinsoku.Apply(_def.Name));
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
            var nextLabel = new Label(Kinsoku.Apply("つぎ"));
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
            var order = new Label(Kinsoku.Apply("大きさの順"));
            order.AddToClassList("tnk-order");
            ladder.Add(order);
            for (var i = 0; i < _def.Pieces.Count; i++)
            {
                var piece = MakePiece(i);
                piece.style.position = Position.Relative;
                piece.style.width = 56;
                piece.style.height = 56;
                ladder.Add(piece);
                if (i + 1 < _def.Pieces.Count)
                {
                    var arrow = new Label(Kinsoku.Apply("▼"));
                    arrow.AddToClassList("tnk-ladder-arrow");
                    ladder.Add(arrow);
                }
            }

            _root.Add(ladder);

            _clear = new Label(Kinsoku.Apply("クリア！"));
            _clear.AddToClassList("tnk-clear");
            _clear.style.display = DisplayStyle.None;
            _root.Add(_clear);

            // マウス：左右で動かして、クリックで落とす
            _root.RegisterCallback<PointerMoveEvent>(evt =>
            {
                var local = _box.WorldToLocal(evt.position);
                _dropX = local.x - BoxBorder;
            });
            _root.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button == 0)
                {
                    var local = _box.WorldToLocal(evt.position);
                    if (!_finished)
                    {
                        _dropX = local.x - BoxBorder;
                    }

                    _dropRequested = true;
                }

                evt.StopPropagation();
            });

            _parent.Add(_root);

            // 物理：画面の外の遠いところに、箱の左右と底の壁を置く
            _world = new GameObject("TanukiGameWorld");
            _faceMaterial = new PhysicsMaterial2D { friction = 0.35f, bounciness = 0.08f };
            _wallMaterial = new PhysicsMaterial2D { friction = 0.4f, bounciness = 0f };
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
            collider.sharedMaterial = _wallMaterial;
        }

        private void Destroy()
        {
            if (_world != null)
            {
                Object.Destroy(_world);
            }

            Object.Destroy(_faceMaterial);
            Object.Destroy(_wallMaterial);
            _sizes.Clear();
            _outlines.Clear();
            _pieces.Clear();
            _views.Clear();
            _root?.RemoveFromHierarchy();
        }
    }
}
