using System;
using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Progress
{
    /// <summary>
    /// 効果音（SE）と背景の音（環境音）の id。
    /// 効果音は Assets/Audio/SE/&lt;id&gt;.wav、背景の音は Assets/Audio/Ambience/&lt;id&gt;.ogg のファイル名。
    /// 会話のノードの "se" / "ambience" に書けるのは、ここにある id だけ（データのテストで確かめる）。
    /// </summary>
    public static class SeIds
    {
        // ---- 画面の操作・お知らせ ----

        /// <summary>メニューでカーソルを動かした。</summary>
        public const string Cursor = "se_cursor";

        /// <summary>場面転換（走るちびの転換など）。</summary>
        public const string Scene = "se_scene";

        /// <summary>お知らせ（何かが解放された・手に入った）。</summary>
        public const string Notice = "se_notice";

        /// <summary>経験値が入った（能力が上がった）。</summary>
        public const string ExpUp = "se_exp_up";

        /// <summary>経験値が減った（能力が下がった）。</summary>
        public const string ExpDown = "se_exp_down";

        /// <summary>体力が減った（2026-12-08。ステータスが下がる音と同じ）。</summary>
        public const string StaminaDown = ExpDown;

        /// <summary>体力が戻った（2026-12-08。ステータスが上がる音と同じ）。</summary>
        public const string StaminaUp = ExpUp;

        /// <summary>手のレベルが上がった（レベルアップの演出。2026-12-07）。</summary>
        public const string LevelUp = "se_level_up";

        // ---- ジャケッチ（2026-12-06。音はまだ。本人が選んだら取り込んで All に足す） ----

        /// <summary>ジャケッチの画面に切り替わる（開く・閉じる。横じまのノイズの転換に合わせる）。</summary>
        public const string Jakecchi = "se_jakecchi";

        /// <summary>
        /// ジャケッチの画面に切り替わる（開く）。2026-12-07：開くと閉じるで別の音にできるようにした。
        /// 無ければ <see cref="Jakecchi"/>、それも無ければ <see cref="Scene"/> を鳴らす。
        /// </summary>
        public const string JakecchiOpen = "se_jakecchi_open";

        /// <summary>ジャケッチから戻る（閉じる）。無ければ <see cref="Jakecchi"/>、それも無ければ <see cref="Scene"/>。</summary>
        public const string JakecchiClose = "se_jakecchi_close";

        /// <summary>ジャケッチでアーツ・チャームをセットした（はずしたときも）。</summary>
        public const string ArtSet = "se_art_set";

        // ---- LIME ----

        /// <summary>LIME にメッセージが来た。今は使わない（LIME のやりとりは電話だけにした。2026-12-06）。</summary>
        public const string LimeMessage = "se_lime_message";

        /// <summary>LIME で電話をかけて、呼び出している（相手が出るまでループ）。</summary>
        public const string LimeCall = "se_lime_call";

        /// <summary>LIME の電話に相手が出た。</summary>
        public const string LimeAnswer = "se_lime_answer";

        /// <summary>LIME の電話が切れた。</summary>
        public const string LimeHangup = "se_lime_hangup";

        // ---- バトルの技 ----

        public const string GuMain = "se_gu_main";
        public const string GuSub = "se_gu_sub";

        /// <summary>グーとパーのスペシャル（同じ音）。</summary>
        public const string GuPaSpecial = "se_gu_pa_special";

        public const string ChokiMain = "se_choki_main";
        public const string ChokiSub = "se_choki_sub";
        public const string ChokiSpecial = "se_choki_special";

        /// <summary>パーのメインとサブ（同じ音）。</summary>
        public const string PaMainSub = "se_pa_main_sub";

        /// <summary>
        /// 「ぽん！」で手を出した瞬間（2026-12-07・本人「じゃんけんぽんと、出してぶつかった瞬間も効果音あってもいい」）。
        /// 音のファイルは無い（2026-12-07・本人「じゃんけんぽんの効果音は一旦なしでいい」。Assets/Audio/SE/se_janken_pon.wav を入れれば鳴る。無いあいだは鳴らない）。ファイルを入れたら <see cref="All"/> にも足す。
        /// </summary>
        public const string JankenPon = "se_janken_pon";

        /// <summary>出した手の札がぶつかった瞬間（効果音ラボ「パンチを受け止める」。2026-12-07）。</summary>
        public const string Clash = "se_clash";

        // ---- 会話の場面 ----

        /// <summary>だれかが倒れる・へたりこむ。</summary>
        public const string Fall = "se_fall";

        /// <summary>走って逃げる（足音。長いので、次のセリフに進んだら止めてよい）。</summary>
        public const string RunAway = "se_run_away";

        /// <summary>たぬきが泥棒に入る（こそこそ）。</summary>
        public const string TanukiSneak = "se_tanuki_sneak";

        /// <summary>パトカーのサイレン（遠くから近づく。7.5秒。自作の音。2026-12-10）。</summary>
        public const string Siren = "se_siren";

        /// <summary>洗脳された人のジャケッチが鳴る「ピピッ」（不協和音。自作の音。2026-12-10）。</summary>
        public const string JakecchiBeep = "se_jakecchi_beep";

        /// <summary>缶を開ける（プシュ）（2026-12-10。効果音ラボ または Springin' Sound Stock）。</summary>
        public const string CanOpen = "se_can_open";

        /// <summary>飲む（2026-12-10。効果音ラボ または Springin' Sound Stock）。</summary>
        public const string Drink = "se_drink";

        /// <summary>アリーナの歓声（本戦の場面の始まり）（2026-12-10。効果音ラボ または Springin' Sound Stock）。</summary>
        public const string StadiumStart = "se_stadium_start";

        /// <summary>アリーナで勝ちが決まった歓声（本戦）（2026-12-10。効果音ラボ または Springin' Sound Stock）。</summary>
        public const string StadiumWin = "se_stadium_win";

        /// <summary>スモークの中から登場（2026-12-10。効果音ラボ または Springin' Sound Stock）。</summary>
        public const string Smoke = "se_smoke";

        /// <summary>シャッターを叩く（2026-12-10。効果音ラボ または Springin' Sound Stock）。</summary>
        public const string ShutterKnock = "se_shutter_knock";

        /// <summary>車で走る（フライの車）（2026-12-10。効果音ラボ または Springin' Sound Stock）。</summary>
        public const string CarDrive = "se_car_drive";

        /// <summary>急ブレーキ（2026-12-10。効果音ラボ または Springin' Sound Stock）。</summary>
        public const string Brake = "se_brake";

        /// <summary>車の事故（BONBORI の回想）（2026-12-10。効果音ラボ または Springin' Sound Stock）。</summary>
        public const string CarCrash = "se_car_crash";

        /// <summary>スマホで写真を撮る（2026-12-10。効果音ラボ または Springin' Sound Stock）。</summary>
        public const string PhonePhoto = "se_phone_photo";

        /// <summary>メイドカフェに入る（ドアのベル）（2026-12-10。効果音ラボ または Springin' Sound Stock）。</summary>
        public const string CafeDoor = "se_cafe_door";

        /// <summary>チェキを撮る（2026-12-10。効果音ラボ または Springin' Sound Stock）。</summary>
        public const string Cheki = "se_cheki";

        /// <summary>玄関のドアを開ける（2026-12-10。効果音ラボ または Springin' Sound Stock）。</summary>
        public const string DoorOpen = "se_door_open";

        /// <summary>小銭をばらまく（2026-12-10。効果音ラボ「小銭をばらまいた音3」）。</summary>
        public const string CoinScatter = "se_coin_scatter";

        /// <summary>スタスタ歩いて去る（遠ざかる足音。4.8秒。2026-12-10。効果音ラボ「アスファルトの上を歩く1」）。</summary>
        public const string WalkAway = "se_walk_away";

        /// <summary>ジェットコースターがカタカタ上っていく（4.4秒。2026-12-10。効果音ラボ「電車通過2」の頭）。</summary>
        public const string CoasterUp = "se_coaster_up";

        /// <summary>ジェットコースターが下る、みんなの叫び声（2026-12-10。魔王魂の叫び声を8人分に重ねた）。</summary>
        public const string CoasterScream = "se_coaster_scream";

        // ---- 背景の音（ループ） ----

        /// <summary>プロローグの雨。</summary>
        public const string PrologueRain = "amb_prologue_rain";

        /// <summary>会話のノードの "ambience" に書くと、流れている背景の音を止める。</summary>
        public const string AmbienceStop = "none";

        /// <summary>効果音の id すべて。</summary>
        public static readonly IReadOnlyList<string> All = new[]
        {
            Cursor, Scene, Notice, ExpUp, ExpDown, LevelUp,
            LimeMessage, LimeCall, LimeAnswer, LimeHangup,
            GuMain, GuSub, GuPaSpecial, ChokiMain, ChokiSub, ChokiSpecial, PaMainSub,
            Clash,
            JakecchiOpen, JakecchiClose, ArtSet,
            Fall, RunAway, TanukiSneak, Siren, JakecchiBeep,
            CanOpen, Drink, StadiumStart, StadiumWin, Smoke, ShutterKnock, CarDrive, Brake, CarCrash, PhonePhoto, CafeDoor, Cheki, DoorOpen,
            CoinScatter, WalkAway, CoasterUp, CoasterScream,
        };

        /// <summary>背景の音の id すべて（<see cref="AmbienceStop"/> は含まない）。</summary>
        public static readonly IReadOnlyList<string> Ambience = new[] { PrologueRain };

        public static bool IsSe(string id) => id != null && Array.IndexOf((string[])All, id) >= 0;

        /// <summary>会話の "ambience" に書ける値か（背景の音の id か <see cref="AmbienceStop"/>）。</summary>
        public static bool IsAmbience(string id) =>
            id == AmbienceStop || (id != null && Array.IndexOf((string[])Ambience, id) >= 0);

        /// <summary>技を出したときの音。手とスロットで決まる。</summary>
        public static string Attack(Hand hand, WeaponSlot slot)
        {
            switch (hand)
            {
                case Hand.Gu:
                    return slot == WeaponSlot.Main ? GuMain : slot == WeaponSlot.Sub ? GuSub : GuPaSpecial;
                case Hand.Choki:
                    return slot == WeaponSlot.Main ? ChokiMain : slot == WeaponSlot.Sub ? ChokiSub : ChokiSpecial;
                case Hand.Pa:
                    return slot == WeaponSlot.Special ? GuPaSpecial : PaMainSub;
                default:
                    throw new ArgumentOutOfRangeException(nameof(hand), hand, "未知の手です。");
            }
        }
    }
}
