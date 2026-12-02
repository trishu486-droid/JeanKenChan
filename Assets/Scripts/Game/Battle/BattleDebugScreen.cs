using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;
using JeanKenChan.Game.Data;
using UnityEngine;

namespace JeanKenChan.Game.Battle
{
    /// <summary>
    /// 仮のバトル画面。空の GameObject にこれを付けて再生すれば、それだけで戦える。
    /// Prefab も UI の配置も要らないので、見た目を作る前に「遊んで確かめる」ために使う。
    /// 本番の UI ができたら、この画面は消してよい（ロジックは Core 側にあるので何も失われない）。
    /// </summary>
    public sealed class BattleDebugScreen : MonoBehaviour
    {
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
        private readonly List<string> _log = new List<string>();
        private string _error;
        private Vector2 _logScroll;

        private void Start()
        {
            StartBattle();
        }

        private void StartBattle()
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
                _engine = new BattleEngine(random);
                _enemyStrategy = new SimpleStrategy(random);
                _player = CreatePlayer();
                _enemy = _database.BuildEnemyFighter(_enemyId);
                _state = _engine.Start(_player, _enemy);
                _log.Add(_enemy.Name + "が勝負を仕掛けてきた！");
            }
            catch (DataLoadException exception)
            {
                _error = exception.Message;
                Debug.LogError("データを読めませんでした: " + exception.Message);
            }
        }

        private Fighter CreatePlayer()
        {
            var progress = new GameProgress();
            WeaponUnlockService.GrantInitial(_database.WeaponList, progress);
            AbilityUnlockService.GrantInitial(_database.AbilityList, progress);

            var rotation = new List<PlaceDef>();
            foreach (var id in new[] { "boxing_gym", "sewing_class", "sumo_dojo", "gym" })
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

            var owned = new List<WeaponDef>();
            foreach (var id in progress.OwnedWeaponIds)
            {
                owned.Add(_database.Weapon(id));
            }

            var abilities = new List<AbilityDef>();
            foreach (var id in progress.OwnedAbilityIds)
            {
                abilities.Add(_database.Ability(id));
            }

            var deck = DeckBuilder.BuildWithinCost(owned, progress.Stats.CostCapacity, abilities);
            return new Fighter("主人公", progress.Stats, deck);
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(20, 20, Screen.width - 40, Screen.height - 40));

            if (_error != null)
            {
                GUILayout.Label("データを読めませんでした:\n" + _error);
                GUILayout.EndArea();
                return;
            }

            if (_state == null)
            {
                GUILayout.Label("準備中…");
                GUILayout.EndArea();
                return;
            }

            DrawFighters();
            GUILayout.Space(12);

            if (_state.IsFinished)
            {
                GUILayout.Label(_state.Status == BattleStatus.PlayerWin ? "勝利！" : "敗北……");
                if (GUILayout.Button("もう一度", GUILayout.Width(160), GUILayout.Height(32)))
                {
                    StartBattle();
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
            GUILayout.BeginVertical(GUILayout.Width(220));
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
