using System;
using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;
using JeanKenChan.Game.Data;
using JeanKenChan.Game.Jakecchi;
using UnityEngine;
using Random = UnityEngine.Random;

namespace JeanKenChan.Game.Battle
{
    /// <summary>
    /// 確認用の簡易バトル画面（OnGUI）。空の GameObject にこれを付けて再生すれば、それだけで戦える。
    /// 相手（Enemy Id）や鍛えた量（Train Actions）を変えて、バランスをすぐ試すために使う。
    /// ゲームの中のバトルは <see cref="BattleScreen"/>（UI Toolkit）。こちらは要らなくなったら消してよい。
    /// </summary>
    public sealed class BattleDebugScreen : MonoBehaviour
    {
        // 画面の基準の高さ。これを画面の高さに合わせて拡大する（文字が小さくなりすぎないように）
        private const float ReferenceHeight = 720f;

        [Tooltip("再生したらすぐ戦う（このコンポーネントだけで試すとき）。1日の進行から呼ぶときは外す")]
        [SerializeField]
        private bool _startOnPlay = true;

        [SerializeField]
        private string _enemyId = "en_yankee";

        [SerializeField]
        private int _seed = 0;

        [Tooltip("先に鍛えた状態で試したいときに増やす（1＝1行動）")]
        [SerializeField]
        private int _trainActions = 0;

        [Tooltip("未設定なら色付きの四角で代用する")]
        [SerializeField]
        private Texture2D _playerPortrait;

        [SerializeField]
        private Texture2D _enemyPortrait;

        private GameDatabase _database;
        private BattleEngine _engine;
        private BattleState _state;
        private Fighter _player;
        private Fighter _enemy;
        private SimpleStrategy _enemyStrategy;
        private BattleRecord _record;
        private Action<bool, BattleRecord> _onFinished;
        private readonly List<string> _log = new List<string>();
        private string _error;
        private Vector2 _logScroll;

        /// <summary>戦っている最中か（決着後、「つづける」を押すまでを含む）。</summary>
        public bool IsActive => _state != null;

        /// <summary>
        /// 1戦を始める。決着して「つづける」が押されたら、onFinished に勝ったかどうかと戦いの記録を渡す。
        /// 連戦（大会）のときは、同じ record を渡すと全試合の記録がまとまる。
        /// </summary>
        public void Begin(
            GameDatabase database,
            Fighter player,
            string enemyId,
            IRandomSource random,
            Texture2D playerPortrait,
            Texture2D enemyPortrait,
            Action<bool, BattleRecord> onFinished,
            BattleRecord record = null)
        {
            _database = database ?? throw new ArgumentNullException(nameof(database));
            _onFinished = onFinished;
            _playerPortrait = playerPortrait;
            _enemyPortrait = enemyPortrait;
            _enemyId = enemyId;
            _log.Clear();
            _error = null;
            _record = record ?? new BattleRecord();
            _engine = new BattleEngine(random);
            _enemyStrategy = new SimpleStrategy(random);
            _player = player;
            _enemy = _database.BuildEnemyFighter(enemyId);
            _state = _engine.Start(_player, _enemy);
            _log.Add(_enemy.Name + "が勝負を仕掛けてきた！");
            DescribeAbility(_player);
            DescribeAbility(_enemy);
        }

        /// <summary>開発用：その場で決着したことにする（自動撮影で使う）。</summary>
        public void DevFinish(bool won)
        {
            if (_state != null)
            {
                Close(won);
            }
        }

        private void Start()
        {
            if (_startOnPlay && _state == null)
            {
                StartStandalone();
            }
        }

        private void StartStandalone()
        {
            _log.Clear();
            _error = null;

            try
            {
                if (_database == null)
                {
                    _database = StreamingAssetsDataSource.LoadDatabase();
                }

                var random = new XorShiftRandom(_seed == 0 ? Random.Range(1, int.MaxValue) : _seed);
                Begin(_database, CreateTrainedPlayer(), _enemyId, random, _playerPortrait, _enemyPortrait, null);
            }
            catch (DataLoadException exception)
            {
                _error = exception.Message;
                Debug.LogError("データを読めませんでした: " + exception.Message);
            }
        }

        private Fighter CreateTrainedPlayer()
        {
            var progress = new GameProgress();
            WeaponUnlockService.GrantInitial(_database.WeaponList, progress);
            AbilityUnlockService.GrantInitial(_database.AbilityList, progress);
            progress.AutoDeck = true; // 試し用のバトルは、持っているアーツをおまかせで付けて戦う

            var rotation = new List<PlaceDef>();
            foreach (var id in new[] { "gym_bench", "gym_sandbag", "gym_sparring", "gym_running" })
            {
                if (_database.Places.TryGetValue(id, out var place))
                {
                    rotation.Add(place);
                }
            }

            for (var i = 0; i < _trainActions && rotation.Count > 0; i++)
            {
                TrainingService.Train(progress, rotation[i % rotation.Count]);
                WeaponUnlockService.GrantByLevel(_database.WeaponList, progress);
                AbilityUnlockService.GrantByLevel(_database.AbilityList, progress);
            }

            return PlayerLoadout.BuildFighter(_database, progress);
        }

        private void DescribeAbility(Fighter fighter)
        {
            var ability = fighter.Deck.Ability;
            if (ability != null)
            {
                _log.Add(fighter.Name + "のチャーム「" + ability.Name + "」：" + ability.Description);
            }
        }

        private void Close(bool won)
        {
            var callback = _onFinished;
            var record = _record;
            _onFinished = null;
            _state = null;
            callback?.Invoke(won, record);
        }

        private void OnGUI()
        {
            if (_error == null && _state == null)
            {
                return;
            }

            var scale = Screen.height / ReferenceHeight;
            var width = Screen.width / scale;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            // 下にある会話画面が透けないように塗りつぶす
            var previousColor = GUI.color;
            GUI.color = new Color(0.07f, 0.09f, 0.13f, 1f);
            GUI.DrawTexture(new Rect(0, 0, width, ReferenceHeight), Texture2D.whiteTexture);
            GUI.color = previousColor;

            GUILayout.BeginArea(new Rect(20, 20, width - 40, ReferenceHeight - 40));

            if (_error != null)
            {
                GUILayout.Label("データを読めませんでした:\n" + _error);
                GUILayout.EndArea();
                return;
            }

            DrawFighters();
            GUILayout.Space(12);

            if (_state.IsFinished)
            {
                var won = _state.Status == BattleStatus.PlayerWin;
                GUILayout.Label(won ? "勝利！" : "敗北……");
                if (_onFinished != null)
                {
                    if (GUILayout.Button("つづける", GUILayout.Width(160), GUILayout.Height(32)))
                    {
                        Close(won);
                    }
                }
                else if (GUILayout.Button("もう一度", GUILayout.Width(160), GUILayout.Height(32)))
                {
                    StartStandalone();
                }
            }
            else
            {
                DrawActions();
            }

            GUILayout.Space(12);
            DrawLog();
            GUILayout.EndArea();
        }

        private void DrawFighters()
        {
            GUILayout.BeginHorizontal();
            DrawPortrait(_player, _playerPortrait, Color.cyan);
            GUILayout.FlexibleSpace();
            DrawPortrait(_enemy, _enemyPortrait, Color.red);
            GUILayout.EndHorizontal();
        }

        private void DrawPortrait(Fighter fighter, Texture2D portrait, Color fallback)
        {
            GUILayout.BeginVertical(GUILayout.Width(260));
            var rect = GUILayoutUtility.GetRect(140, 200);
            if (portrait != null)
            {
                GUI.DrawTexture(rect, portrait, ScaleMode.ScaleToFit);
            }
            else
            {
                var previous = GUI.color;
                GUI.color = fallback;
                GUI.Box(rect, fighter.Name);
                GUI.color = previous;
            }

            GUILayout.Label(fighter.Name + "  HP " + fighter.Hp + " / " + fighter.MaxHp);
            GUILayout.Label("ゲージ " + fighter.Gauge);
            if (fighter.Deck.Ability != null)
            {
                GUILayout.Label("チャーム：" + fighter.Deck.Ability.Name);
            }

            foreach (var hand in JankenRule.AllHands())
            {
                if (fighter.IsHandSealed(hand))
                {
                    GUILayout.Label(HandLabel(hand) + " は封じられている（あと " + fighter.SealTurnsOf(hand) + "）");
                }
            }

            GUILayout.EndVertical();
        }

        private void DrawActions()
        {
            GUILayout.Label(_state.TurnNumber + 1 + "ターン目　出す手を選ぶ");
            foreach (var slot in new[] { WeaponSlot.Main, WeaponSlot.Sub, WeaponSlot.Special })
            {
                GUILayout.BeginHorizontal();
                foreach (var hand in JankenRule.AllHands())
                {
                    var action = new BattleAction(hand, slot);
                    var weapon = _player.Deck.Get(hand, slot);
                    if (weapon == null)
                    {
                        GUILayout.Space(230);
                        continue;
                    }

                    var availability = _engine.CanAct(_player, action);
                    GUI.enabled = availability.IsAvailable;
                    var label = HandLabel(hand) + " / " + weapon.Name +
                                (availability.IsAvailable ? "" : "\n" + availability.Reason);
                    if (GUILayout.Button(label, GUILayout.Width(220), GUILayout.Height(46)))
                    {
                        Resolve(action);
                    }

                    GUI.enabled = true;
                }

                GUILayout.EndHorizontal();
            }
        }

        private void Resolve(BattleAction action)
        {
            var enemyAction = _enemyStrategy.Choose(_engine, _state, _enemy, _player);
            var result = _engine.ResolveTurn(_state, action, enemyAction);
            _record.Add(result);
            _log.Add("――");
            foreach (var line in result.Log)
            {
                _log.Add(line);
            }

            if (_log.Count > 60)
            {
                _log.RemoveRange(0, _log.Count - 60);
            }

            _logScroll.y = float.MaxValue;
        }

        private void DrawLog()
        {
            _logScroll = GUILayout.BeginScrollView(_logScroll, GUILayout.Height(200));
            for (var i = 0; i < _log.Count; i++)
            {
                GUILayout.Label(_log[i]);
            }

            GUILayout.EndScrollView();
        }

        private static string HandLabel(Hand hand)
        {
            switch (hand)
            {
                case Hand.Gu:
                    return "グー";
                case Hand.Choki:
                    return "チョキ";
                default:
                    return "パー";
            }
        }
    }
}
