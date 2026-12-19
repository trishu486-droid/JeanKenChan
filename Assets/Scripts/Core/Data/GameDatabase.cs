using System;
using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Minigame;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;

namespace JeanKenChan.Core.Data
{
    /// <summary>
    /// 読み込み済みの固定データ一式。ゲーム中は書き換えない。
    /// プレイヤーの進行状況は <see cref="Progress.GameProgress"/> 側に持つ。
    /// </summary>
    public sealed class GameDatabase
    {
        public GameDatabase(
            IReadOnlyList<WeaponDef> weapons,
            IReadOnlyList<EventDef> events,
            IReadOnlyList<PlaceDef> places,
            IReadOnlyList<DialogueDef> dialogues,
            IReadOnlyList<EnemyDef> enemies = null,
            IReadOnlyList<CharacterDef> characters = null,
            IReadOnlyList<AbilityDef> abilities = null,
            IReadOnlyList<DateDef> dates = null,
            IReadOnlyList<MinigameDef> minigames = null)
        {
            MinigameList = minigames ?? Array.Empty<MinigameDef>();
            Minigames = Index(MinigameList, m => m.Id, "ミニゲーム");
            DateList = dates ?? Array.Empty<DateDef>();
            Dates = Index(DateList, d => d.Heroine, "デート");
            AbilityList = abilities ?? Array.Empty<AbilityDef>();
            Abilities = Index(AbilityList, a => a.Id, "特殊能力");
            WeaponList = weapons ?? Array.Empty<WeaponDef>();
            EventList = events ?? Array.Empty<EventDef>();
            PlaceList = places ?? Array.Empty<PlaceDef>();
            DialogueList = dialogues ?? Array.Empty<DialogueDef>();
            EnemyList = enemies ?? Array.Empty<EnemyDef>();
            CharacterList = characters ?? Array.Empty<CharacterDef>();

            Weapons = Index(WeaponList, w => w.Id, "ウェポン");
            Events = Index(EventList, e => e.Id, "イベント");
            Places = Index(PlaceList, p => p.Id, "ぶらつき先");
            Dialogues = Index(DialogueList, d => d.Id, "会話");
            Enemies = Index(EnemyList, e => e.Id, "対戦相手");
            Characters = Index(CharacterList, c => c.Id, "キャラ");
        }

        public IReadOnlyList<WeaponDef> WeaponList { get; }

        public IReadOnlyList<AbilityDef> AbilityList { get; }

        public IReadOnlyDictionary<string, AbilityDef> Abilities { get; }

        public AbilityDef Ability(string id)
        {
            if (id == null || !Abilities.TryGetValue(id, out var ability))
            {
                throw new DataLoadException("特殊能力 \"" + id + "\" がありません。");
            }

            return ability;
        }

        /// <summary>ミニゲーム（minigames.json）。</summary>
        public IReadOnlyList<MinigameDef> MinigameList { get; }

        public IReadOnlyDictionary<string, MinigameDef> Minigames { get; }

        public MinigameDef Minigame(string id)
        {
            if (id == null || !Minigames.TryGetValue(id, out var minigame))
            {
                throw new DataLoadException("ミニゲーム \"" + id + "\" がありません。");
            }

            return minigame;
        }

        public IReadOnlyList<EventDef> EventList { get; }

        /// <summary>デート（1人の子に1つ。dates.json）。</summary>
        public IReadOnlyList<DateDef> DateList { get; }

        /// <summary>デートを、相手の子のキャラIDで引く。</summary>
        public IReadOnlyDictionary<string, DateDef> Dates { get; }

        public IReadOnlyList<PlaceDef> PlaceList { get; }

        public IReadOnlyList<DialogueDef> DialogueList { get; }

        public IReadOnlyDictionary<string, WeaponDef> Weapons { get; }

        public IReadOnlyDictionary<string, EventDef> Events { get; }

        public IReadOnlyDictionary<string, PlaceDef> Places { get; }

        public IReadOnlyList<EnemyDef> EnemyList { get; }

        public IReadOnlyDictionary<string, DialogueDef> Dialogues { get; }

        public IReadOnlyDictionary<string, EnemyDef> Enemies { get; }

        public IReadOnlyList<CharacterDef> CharacterList { get; }

        public IReadOnlyDictionary<string, CharacterDef> Characters { get; }

        /// <summary>話し手の表示名。ナレーション（null）なら null、知らないIDならIDをそのまま返す。</summary>
        public string SpeakerName(string speakerId)
        {
            if (string.IsNullOrEmpty(speakerId))
            {
                return null;
            }

            return Characters.TryGetValue(speakerId, out var character) ? character.Name : speakerId;
        }

        public WeaponDef Weapon(string id)
        {
            if (id == null || !Weapons.TryGetValue(id, out var weapon))
            {
                throw new DataLoadException("ウェポン \"" + id + "\" がありません。");
            }

            return weapon;
        }

        public PlaceDef Place(string id)
        {
            if (id == null || !Places.TryGetValue(id, out var place))
            {
                throw new DataLoadException("ぶらつき先 \"" + id + "\" がありません。");
            }

            return place;
        }

        public DialogueDef Dialogue(string id)
        {
            if (id == null || !Dialogues.TryGetValue(id, out var dialogue))
            {
                throw new DataLoadException("会話 \"" + id + "\" がありません。");
            }

            return dialogue;
        }

        public EnemyDef Enemy(string id)
        {
            if (id == null || !Enemies.TryGetValue(id, out var enemy))
            {
                throw new DataLoadException("対戦相手 \"" + id + "\" がありません。");
            }

            return enemy;
        }

        /// <summary>
        /// イベントの相手に書くと「主人公が相手になる」id（<see cref="Events.EventDef.PlayAs"/> のあるイベントだけ）。
        /// </summary>
        public const string PlayerAsEnemyId = "player";

        /// <summary>
        /// 相手の <see cref="Fighter"/>。<see cref="PlayerAsEnemyId"/> なら、今の主人公（おまかせ編成）を相手にする。
        /// 画面で主人公の手組みを使うなら、Unity 側でジャケッチの編成から作ってよい。
        /// </summary>
        public Fighter BuildOpponentFighter(string enemyId, GameProgress progress)
        {
            if (enemyId == PlayerAsEnemyId)
            {
                return BuildPlayerFighter(progress, progress.PlayerDisplayName);
            }

            return BuildEnemyFighter(enemyId);
        }

        /// <summary>
        /// 固定データから対戦相手の <see cref="Fighter"/> を組み立てる。
        /// 「ランダムにいくつものチャームが発動する」チャーム（決勝の井上）なら、ここで上乗せのチャームを選んで付ける（<paramref name="random"/>。省略時は毎回ちがう）。
        /// </summary>
        public Fighter BuildEnemyFighter(string enemyId, IRandomSource random = null)
        {
            var def = Enemy(enemyId);
            var deck = BuildDeck(def.DeckWeaponIds);
            if (def.AbilityId != null)
            {
                deck.Ability = Ability(def.AbilityId);
            }

            var fighter = new Fighter(def.Name, def.ToStats(), deck);
            if (deck.Ability != null && deck.Ability.Trigger == AbilityTrigger.RandomCharms)
            {
                RandomCharms.Apply(fighter, AbilityList, random ?? new XorShiftRandom(Environment.TickCount));
            }

            return fighter;
        }

        /// <summary>
        /// 進行状況から、今のステータスとデッキで戦う主人公を作る。
        /// デッキは <see cref="BuildPlayerDeck"/>。
        /// </summary>
        public Fighter BuildPlayerFighter(GameProgress progress, string name = "主人公")
        {
            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            return new Fighter(name, progress.Stats, BuildPlayerDeck(progress));
        }

        /// <summary>
        /// 進行状況から主人公のデッキを組む（おまかせ編成）。
        /// 特殊能力は、装備を選んでいれば（<see cref="GameProgress.EquippedAbilityId"/>）それを、
        /// 選んでいなければ持っている中でコスト上限に入るいちばん強いものを付ける。
        /// </summary>
        public Deck BuildPlayerDeck(GameProgress progress)
        {
            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            var owned = new List<WeaponDef>();
            foreach (var id in progress.OwnedWeaponIds)
            {
                owned.Add(Weapon(id));
            }

            var capacity = progress.Stats.CostCapacity;
            if (progress.EquippedAbilityId != null)
            {
                return DeckBuilder.BuildWithinCost(owned, capacity, null, Ability(progress.EquippedAbilityId));
            }

            var abilities = new List<AbilityDef>();
            foreach (var id in progress.OwnedAbilityIds)
            {
                abilities.Add(Ability(id));
            }

            return DeckBuilder.BuildWithinCost(owned, capacity, abilities);
        }

        /// <summary>デッキを組む。所持していないウェポンや存在しないIDは例外。</summary>
        public Deck BuildDeck(IEnumerable<string> weaponIds)
        {
            var deck = new Deck();
            if (weaponIds == null)
            {
                return deck;
            }

            foreach (var id in weaponIds)
            {
                deck.Set(Weapon(id));
            }

            return deck;
        }

        private static IReadOnlyDictionary<string, T> Index<T>(
            IReadOnlyList<T> items,
            Func<T, string> idOf,
            string label)
        {
            var map = new Dictionary<string, T>(StringComparer.Ordinal);
            foreach (var item in items)
            {
                var id = idOf(item);
                if (map.ContainsKey(id))
                {
                    throw new DataLoadException(label + "のID \"" + id + "\" が重複しています。");
                }

                map[id] = item;
            }

            return map;
        }
    }
}
