namespace JeanKenChan.Game.Dialogue
{
    /// <summary>
    /// ジムの特訓の演出で、メニューごとに出すもの（decisions.md「ジムの特訓の演出」）。
    /// 「休む」の河原の昼寝（<see cref="Nap"/>）も、同じ白い縁の枠で出す。
    /// 枠の中の背景、ちびのコマと順番、擬音、下の会話の欄の一言。
    /// ちびのコマの絵が無いメニューは、<see cref="FallbackChibi"/> を弾ませる。
    /// </summary>
    public sealed class GymTrainingLook
    {
        /// <summary>ジムの行き先（エリア）の id。この子の行き先が特訓のメニュー。</summary>
        public const string GymAreaId = "training";

        /// <summary>ちびのコマが無いときに弾ませる絵（player_chibi）。</summary>
        public const string FallbackChibi = "chibi";

        /// <summary>2コマを入れ替える間隔（秒）。</summary>
        public const float TwoFrameSeconds = 0.28f;

        /// <summary>ランニングの3コマを回す間隔（秒）。</summary>
        public const float RunFrameSeconds = 0.18f;

        /// <summary>特訓の長さ（秒。いつも同じ）。</summary>
        public const float TrainSeconds = 0.9f;

        private static readonly int[] TwoFrameOrder = { 0, 1 };
        private static readonly int[] RunOrder = { 0, 1, 2, 1 };

        /// <summary>枠の中の背景の id（Art/Backgrounds）。</summary>
        public string PanelBackground { get; private set; }

        /// <summary>ちびのコマ（player_〇〇 の 〇〇）。</summary>
        public string[] Frames { get; private set; }

        /// <summary>コマを出す順番（Frames の番号）。</summary>
        public int[] Order { get; private set; }

        public float FrameSeconds { get; private set; }

        /// <summary>擬音（無ければ null）。</summary>
        public string Shout { get; private set; }

        /// <summary>下の会話の欄に出す一言。</summary>
        public string Message { get; private set; }

        /// <summary>枠の中でちびが動いている長さ（秒）。</summary>
        public float Seconds { get; private set; } = TrainSeconds;

        /// <summary>力を入れたコマで汗のしずくを出すか。</summary>
        public bool Sweat { get; private set; } = true;

        /// <summary>ちびと擬音の置き方を変える USS のクラスの名前の後ろ（「--nap」など）。null ならジムと同じ置き方。</summary>
        public string Variant { get; private set; }

        /// <summary>昼寝の2コマを入れ替える間隔（秒。夜に寝る場面と同じく、ゆっくり息をする）。</summary>
        public const float NapFrameSeconds = 0.75f;

        /// <summary>
        /// 「休む」の演出（2026-12-08・本人「河川敷というか、河原で昼寝かな」）：
        /// 草原の枠（rest_panel）の中で、昼寝のちび（player_nap1・nap2）が息をする。吐くコマで「Zz」。
        /// </summary>
        public static GymTrainingLook Nap()
        {
            return new GymTrainingLook
            {
                PanelBackground = "rest_panel",
                Frames = new[] { "nap1", "nap2" },
                Order = TwoFrameOrder,
                FrameSeconds = NapFrameSeconds,
                Shout = "Zz",
                Message = "河原で、1日ゆっくり昼寝した。",
                Seconds = 1.8f,
                Sweat = false,
                Variant = "--nap",
            };
        }

        /// <summary>擬音を出しているコマか。2コマは2枚目だけ、ランニングは2コマ分ずつ出したり消したり。</summary>
        public bool ShoutVisible(int step)
        {
            return Order.Length == 2 ? step % 2 == 1 : step % 4 < 2;
        }

        /// <summary>このコマ（何回目に入れ替えたか）で出す絵（player_〇〇 の 〇〇）。</summary>
        public string FrameAt(int step)
        {
            return Frames[Order[step % Order.Length]];
        }

        /// <summary>ジムのメニューなら演出の中身、ほかの行き先なら null。</summary>
        public static GymTrainingLook For(string placeId, string parentId, string placeName)
        {
            switch (placeId)
            {
                case "gym_bench":
                    return Two("gym_panel_bench", "bench", "フンッ！", "ベンチプレスで、みっちり鍛えた。");
                case "gym_sandbag":
                    return Two("gym_panel_sandbag", "sandbag", "ドスッ！", "サンドバッグに、ひたすら打ちこんだ。");
                case "gym_sparring":
                    return Two("gym_panel_sparring", "sparring", "シュッ！", "スパーリングで、汗を流した。");
                case "gym_running":
                    return new GymTrainingLook
                    {
                        PanelBackground = "gym_panel_running",
                        Frames = new[] { "treadmill1", "treadmill2", "treadmill3" },
                        Order = RunOrder,
                        FrameSeconds = RunFrameSeconds,
                        Shout = "タッタッ",
                        Message = "ランニングマシンで、体力をつけた。",
                    };
            }

            if (parentId != GymAreaId)
            {
                return null;
            }

            // まだ演出を決めていないジムのメニュー：ジムの絵の中で、ちびを弾ませる
            return new GymTrainingLook
            {
                PanelBackground = GymAreaId,
                Frames = new[] { FallbackChibi },
                Order = TwoFrameOrder,
                FrameSeconds = TwoFrameSeconds,
                Message = placeName + "で、みっちり鍛えた。",
            };
        }

        private static GymTrainingLook Two(string panel, string frame, string shout, string message)
        {
            return new GymTrainingLook
            {
                PanelBackground = panel,
                Frames = new[] { frame + "1", frame + "2" },
                Order = TwoFrameOrder,
                FrameSeconds = TwoFrameSeconds,
                Shout = shout,
                Message = message,
            };
        }
    }
}
