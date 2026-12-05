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
            var deck = Build(database, progress);
            var current = deck.Get(hand, slot);
            var total = deck.TotalCost - (current != null ? current.Cost : 0) + (weapon != null ? weapon.Cost : 0);
            return total <= progress.Stats.CostCapacity;
        }

        /// <summary>このチャームを付けたら、メモリの上限に収まるか。null は「はずす」。</summary>
        public static bool FitsCharm(GameDatabase database, GameProgress progress, AbilityDef ability)
        {
            var deck = Build(database, progress);
            var total = deck.TotalCost - (deck.Ability != null ? deck.Ability.Cost : 0) + (ability != null ? ability.Cost : 0);
            return total <= progress.Stats.CostCapacity;
        }

        /// <summary>アーツをセットする。weapon が null なら、その枠をはずす（メインアーツをはずした手は素手で戦う）。</summary>
        public static void SetArt(GameDatabase database, GameProgress progress, Hand hand, WeaponSlot slot, WeaponDef weapon)
        {
            if (weapon != null && weapon.IsBareHand)
            {
                weapon = null;
            }

            var deck = MakeManual(database, progress);
            if (weapon != null)
            {
                deck.Set(weapon);
            }
            else
            {
                deck.Clear(hand, slot);
            }

            Save(progress, deck);
        }

        /// <summary>チャームを付ける。null ならはずす。</summary>
        public static void SetCharm(GameDatabase database, GameProgress progress, AbilityDef ability)
        {
            var deck = MakeManual(database, progress);
            deck.Ability = ability;
            Save(progress, deck);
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
