using System;
using System.Collections.Generic;
using System.Linq;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;

namespace JeanKenChan.Game.Jakecchi
{
    /// <summary>
    /// 主人公のジャケッチ（中のデータでは「デッキ」）に入っているアーツとチャーム。
    ///
    /// - はじめから始めたときは、何もセットしていない（アーツなしで始める。2026-12-06）。メインアーツの枠が空の手は素手で戦う
    /// - 選んだアーツは <see cref="GameProgress.DeckWeaponIds"/>、チャームは <see cref="GameProgress.EquippedAbilityId"/> に入れる（どちらもセーブされる）
    /// - 「おまかせ」（<see cref="GameProgress.AutoDeck"/>）にすると、持っているものから自動で組む（<see cref="GameDatabase.BuildPlayerDeck"/>）。
    ///   おまかせのあいだに1つでも付け替えたら、そのときのおまかせの組み合わせを写して、以後は選んだとおりにする
    /// - スペシャルアーツは、ふつうはどれか1つの手にだけ（Deck.SpecialLimit。2026-12-07）。別の手のスペシャルをセットすると、前のものと入れ替わる
    /// </summary>
    public static class PlayerLoadout
    {
        /// <summary>選んだ組み合わせを使っているか（false ならおまかせ）。</summary>
        public static bool IsManual(GameProgress progress)
        {
            return !progress.AutoDeck;
        }

        /// <summary>今のジャケッチの中身。</summary>
        public static Deck Build(GameDatabase database, GameProgress progress)
        {
            if (!IsManual(progress))
            {
                return database.BuildPlayerDeck(progress);
            }

            var deck = new Deck();
            foreach (var id in progress.DeckWeaponIds)
            {
                if (progress.OwnedWeaponIds.Contains(id))
                {
                    deck.Set(database.Weapon(id));
                }
            }

            if (progress.EquippedAbilityId != null && progress.OwnedAbilityIds.Contains(progress.EquippedAbilityId))
            {
                deck.Ability = database.Ability(progress.EquippedAbilityId);
            }

            // 古いセーブでスペシャルが多すぎるときは、威力の低いものから使わない（セットし直したときに保存される）
            deck.TrimSpecials();
            return deck;
        }

        /// <summary>今のジャケッチで戦う主人公。name を省くと、名前入力で決めた名前（無ければ「主人公」）。</summary>
        public static Fighter BuildFighter(GameDatabase database, GameProgress progress, string name = null)
        {
            return new Fighter(name ?? progress.PlayerDisplayName, progress.Stats, Build(database, progress));
        }

        /// <summary>覚えているアーツのうち、その手・その枠に入るもの（メモリの大きい順）。</summary>
        public static List<WeaponDef> LearnedArts(GameDatabase database, GameProgress progress, Hand hand, WeaponSlot slot)
        {
            return progress.OwnedWeaponIds
                .Select(database.Weapon)
                .Where(w => w.Hand == hand && w.Slot == slot)
                .OrderByDescending(w => w.Cost)
                .ThenBy(w => w.Id, StringComparer.Ordinal)
                .ToList();
        }

        /// <summary>持っているチャーム（メモリの大きい順）。</summary>
        public static List<AbilityDef> OwnedCharms(GameDatabase database, GameProgress progress)
        {
            return progress.OwnedAbilityIds
                .Select(database.Ability)
                .OrderByDescending(a => a.Cost)
                .ThenBy(a => a.Id, StringComparer.Ordinal)
                .ToList();
        }

        /// <summary>このアーツをセットしたら、メモリの上限に収まるか。null は「はずす」。</summary>
        public static bool FitsArt(GameDatabase database, GameProgress progress, Hand hand, WeaponSlot slot, WeaponDef weapon)
        {
            return CostAfterArt(database, progress, hand, slot, weapon) <= progress.Stats.CostCapacity;
        }

        /// <summary>このアーツをセットしたあとのメモリの合計（スペシャルの入れ替えで外れる分も引く）。null は「はずす」。</summary>
        public static int CostAfterArt(GameDatabase database, GameProgress progress, Hand hand, WeaponSlot slot, WeaponDef weapon)
        {
            var deck = Build(database, progress);
            Put(deck, hand, slot, weapon);
            return deck.TotalCost;
        }

        /// <summary>このアーツをセットすると入れ替わって外れる、ほかの手のスペシャルアーツ（無ければ空）。</summary>
        public static List<WeaponDef> SpecialsReplacedBy(GameDatabase database, GameProgress progress, WeaponDef weapon)
        {
            if (weapon == null || weapon.IsBareHand || weapon.Slot != WeaponSlot.Special)
            {
                return new List<WeaponDef>();
            }

            return Build(database, progress).SetKeepingSpecialLimit(weapon);
        }

        /// <summary>このチャームを付けたら、メモリの上限に収まるか。null は「はずす」。</summary>
        public static bool FitsCharm(GameDatabase database, GameProgress progress, AbilityDef ability)
        {
            return CostAfterCharm(database, progress, ability) <= progress.Stats.CostCapacity;
        }

        /// <summary>このチャームを付けたあとのメモリの合計（スペシャルが多すぎになって外れる分も引く）。null は「はずす」。</summary>
        public static int CostAfterCharm(GameDatabase database, GameProgress progress, AbilityDef ability)
        {
            var deck = Build(database, progress);
            deck.Ability = ability;
            deck.TrimSpecials();
            return deck.TotalCost;
        }

        /// <summary>
        /// アーツをセットする。weapon が null なら、その枠をはずす（メインアーツをはずした手は素手で戦う）。
        /// スペシャルアーツは入れ替えになることがある。外れたほかの手のスペシャルアーツを返す（無ければ空）。
        /// </summary>
        public static List<WeaponDef> SetArt(GameDatabase database, GameProgress progress, Hand hand, WeaponSlot slot, WeaponDef weapon)
        {
            var deck = MakeManual(database, progress);
            var removed = Put(deck, hand, slot, weapon);
            Save(progress, deck);
            return removed;
        }

        /// <summary>チャームを付ける。null ならはずす。スペシャルアーツが多すぎになって外れたものを返す（無ければ空）。</summary>
        public static List<WeaponDef> SetCharm(GameDatabase database, GameProgress progress, AbilityDef ability)
        {
            var deck = MakeManual(database, progress);
            deck.Ability = ability;
            var removed = deck.TrimSpecials();
            Save(progress, deck);
            return removed;
        }

        /// <summary>外れたスペシャルアーツの一言（「グーのスペシャルアーツ『〇〇』を外した」）。無ければ空の文字。</summary>
        public static string RemovedSpecialsText(IReadOnlyList<WeaponDef> removed)
        {
            if (removed == null || removed.Count == 0)
            {
                return string.Empty;
            }

            return string.Join("・", removed.Select(w => ArtsText.HandLabel(w.Hand) + "の「" + w.Name + "」")) + "を外した";
        }

        private static List<WeaponDef> Put(Deck deck, Hand hand, WeaponSlot slot, WeaponDef weapon)
        {
            if (weapon == null || weapon.IsBareHand)
            {
                deck.Clear(hand, slot);
                return new List<WeaponDef>();
            }

            return deck.SetKeepingSpecialLimit(weapon);
        }

        /// <summary>おまかせにする（選んだ組み合わせを消して、持っているものから自動で組む）。</summary>
        public static void ResetToAuto(GameProgress progress)
        {
            progress.DeckWeaponIds.Clear();
            progress.EquippedAbilityId = null;
            progress.AutoDeck = true;
        }

        private static Deck MakeManual(GameDatabase database, GameProgress progress)
        {
            // おまかせのあいだに初めて付け替えるときは、今のおまかせの組み合わせから始める
            return Build(database, progress);
        }

        private static void Save(GameProgress progress, Deck deck)
        {
            progress.DeckWeaponIds.Clear();
            progress.DeckWeaponIds.AddRange(deck.All().Select(w => w.Id));
            progress.EquippedAbilityId = deck.Ability?.Id;
            progress.AutoDeck = false;
        }
    }
}
