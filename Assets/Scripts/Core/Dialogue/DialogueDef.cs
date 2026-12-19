using System;
using System.Collections.Generic;
using JeanKenChan.Core.Events;

namespace JeanKenChan.Core.Dialogue
{
    /// <summary>会話の選択肢。</summary>
    public sealed class DialogueChoice
    {
        public string Text { get; set; }

        /// <summary>選んだあとに進むノードID。null なら会話終了。</summary>
        public string Next { get; set; }

        /// <summary>選んだときの効果（好感度の増減・フラグなど）。</summary>
        public EventEffects Effects { get; set; }

        /// <summary>
        /// このフラグが全部立っているときだけ、この選択肢を出す（"flagsRequired"。2026-12-18）。
        /// 峠に誰を連れて行くか、のように、話を最後まで見た人だけを候補に出すときに使う。
        /// </summary>
        public IReadOnlyList<string> FlagsRequired { get; set; } = Array.Empty<string>();

        /// <summary>このフラグが1つでも立っていたら、この選択肢を出さない（"flagsForbidden"）。</summary>
        public IReadOnlyList<string> FlagsForbidden { get; set; } = Array.Empty<string>();

        public bool HasConditions =>
            (FlagsRequired != null && FlagsRequired.Count > 0) || (FlagsForbidden != null && FlagsForbidden.Count > 0);
    }

    /// <summary>会話の1単位。セリフ1つ、または選択肢の提示。</summary>
    public sealed class DialogueNode
    {
        public string Id { get; set; }

        /// <summary>話し手のID。ナレーションなら null。</summary>
        public string Speaker { get; set; }

        public string Text { get; set; }

        /// <summary>
        /// ゲームからのお知らせ（2026-12-10）。true なら、かっこ書き・緑の字・ピンポーン（se_notice）で出す。
        /// 「りぼんと LIME を交換した」「ロボの顔のカバーを手に入れた」のような、仕組みの上の出来事だけに使う。
        /// 話し手は書かない。
        /// </summary>
        public bool IsNotice { get; set; }

        /// <summary>立ち絵の表情差分ID。</summary>
        public string Expression { get; set; }

        /// <summary>
        /// このノードから背景を切り替える（背景のID）。null なら直前の背景のまま。
        /// プロローグのように、1本の会話の途中で場面が変わるときに使う。
        /// </summary>
        public string Background { get; set; }

        /// <summary>
        /// 背景を切り替えるときの演出（2026-12-10）。"dash" なら、ちび主人公ダッシュ（行き先へ移動するときと同じ）。
        /// null ならいつものフェード。会話の途中で別の場所へ移るとき（ゲーセン → 河川敷 など）に "dash" を書く。
        /// <see cref="Background"/> のあるノードにだけ書ける。
        /// </summary>
        public string Transition { get; set; }

        /// <summary><see cref="Transition"/> に書ける値：ちび主人公ダッシュ。</summary>
        public const string TransitionDash = "dash";

        /// <summary>
        /// その場で時間がたつだけの演出（2026-12-10。2026-12-11 にちびすず＋ロゴに変えた）。true なら、背景のまま白い縁の枠を出し、
        /// 中でジャンブレのロゴ（Art/UI/logo_janbre.png）にちびすずがからむ（枠の中は白。枠が出始めて0.4秒あとに se_scene を鳴らす）。会話の欄は「・・・・」がのびるだけ（ジムと同じ）。
        /// ゲーセンで何曲か遊ぶ・課題でなやむ、のような場面に使う。話し手・本文・選択肢は書かない。
        /// データでは "timePass": true か、すずの動きの名前（<see cref="TimePassMotions"/>）を書く。
        /// </summary>
        public bool IsTimePass { get; set; }

        /// <summary>
        /// 時間の経過で出す、すずの動き（<see cref="TimePassMotions"/> のどれか）。null なら画面の方で適当に選ぶ。
        /// </summary>
        public string TimePassMotion { get; set; }

        /// <summary>
        /// このノードを出したときに1回鳴らす効果音の id（<see cref="Progress.SeIds"/>）。null なら鳴らさない。
        /// </summary>
        public string Se { get; set; }

        /// <summary>
        /// このノードから流す背景の音（ループ）の id（<see cref="Progress.SeIds.Ambience"/>）。
        /// "none" なら止める。null なら今の音のまま。会話が終わったら止める。
        /// </summary>
        public string Ambience { get; set; }

        /// <summary>
        /// このノードから流す曲の id（<see cref="Progress.MusicIds.Dialogue"/>）。
        /// "day" ならその日の曲（朝・夜）に戻す。null なら今の曲のまま。会話が終わったら、その日の曲に戻る。
        /// </summary>
        public string Music { get; set; }

        /// <summary>
        /// LIME の電話（2026-12-06：LIME のやりとりは電話だけ。メッセージは無し）。
        /// キャラの id なら、このノードでその人から電話がかかってくる（着信。スマホの枠が出て呼び出し音、出たら通話中）。
        /// <see cref="CallEnd"/>（"end"）なら、このノードを出す前に電話が切れる。null なら今のまま。
        /// 通話中のまま会話が終わったら、そこで切れる。
        /// </summary>
        public string Call { get; set; }

        /// <summary><see cref="Call"/> に書くと電話が切れる値。</summary>
        public const string CallEnd = "end";

        /// <summary>
        /// 立ち絵を並べる人（左から。最大 <see cref="MaxCast"/> 人。2026-12-13）。null なら直前の並びのまま。
        /// 空の並びなら、並びをやめて今までどおり1人ずつ（話した人を真ん中）に戻る。
        /// 並びから外された人は、少しずつ薄くなって消える（立ち去る）。
        /// "mea:casual_smile" のように「:」のあとに表情を書くと、その表情で並ぶ（話す前から私服で出すときなど）。
        /// </summary>
        public IReadOnlyList<string> Cast { get; set; }

        /// <summary>並びの1人分（"id" か "id:表情"）から id を取り出す。</summary>
        public static string CastId(string entry)
        {
            var colon = entry.IndexOf(':');
            return colon < 0 ? entry : entry.Substring(0, colon);
        }

        /// <summary>並びの1人分から表情を取り出す。書いていなければ null。</summary>
        public static string CastExpression(string entry)
        {
            var colon = entry.IndexOf(':');
            return colon < 0 || colon == entry.Length - 1 ? null : entry.Substring(colon + 1);
        }

        /// <summary>並べられる人数。</summary>
        public const int MaxCast = 3;

        /// <summary>
        /// ジャケッチの案内（"jakecchiGuide"。2026-12-07）。空でなければ、このノードのセリフから進めたところでジャケッチが開き、
        /// 吹き出しで1歩ずつ操作してもらう。全部済んでジャケッチをとじたら、会話の次のノードへ進む。
        /// </summary>
        /// <summary>
        /// このノードのセリフのあとに遊ぶミニゲームの id（minigames.json）。画面はミニゲームを出し、
        /// 終わったら <see cref="DialoguePlayer.FinishMinigame"/> に点数を渡す（2026-12-11）。
        /// </summary>
        public string Minigame { get; set; }

        public bool HasMinigame => !string.IsNullOrEmpty(Minigame);

        /// <summary>
        /// 映像（2026-12-19）。そのノードに来たら、会話の窓をしまって
        /// <c>StreamingAssets/Movies/&lt;id&gt;.mp4</c> を全画面で流し、終わったら（決定キーで飛ばしても）次のノードへ進む。
        /// 音は付いていない映像なので、流れている曲は止めない。speaker・text・notice・choices・timePass・minigame とは一緒に書けない。
        /// </summary>
        public string Movie { get; set; }

        public bool HasMovie => !string.IsNullOrEmpty(Movie);

        /// <summary>映像のファイルを置く場所（StreamingAssets から見た道筋）。</summary>
        public static string MoviePath(string movieId) => "Movies/" + movieId + ".mp4";

        public IReadOnlyList<JakecchiGuideStep> JakecchiGuide { get; set; } = Array.Empty<JakecchiGuideStep>();

        public bool HasJakecchiGuide => JakecchiGuide != null && JakecchiGuide.Count > 0;

        /// <summary>次に進むノードID。null なら定義順で次のノードへ。</summary>
        public string Next { get; set; }

        /// <summary>
        /// ここで会話が終わる。
        /// 分岐して合流しない会話では、定義順で次のノードに流れてしまうのを防ぐために使う。
        /// </summary>
        public bool IsEnd { get; set; }

        public IReadOnlyList<DialogueChoice> Choices { get; set; } = Array.Empty<DialogueChoice>();

        /// <summary>
        /// このフラグが全部立っているときだけ、このノードを出す。足りなければ飛ばして次へ進む。
        /// 決勝の客席に、ファンクラブに入った王子が来ている、のような小さな差分に使う。
        /// </summary>
        public IReadOnlyList<string> FlagsRequired { get; set; } = Array.Empty<string>();

        /// <summary>このフラグが1つでも立っていたら、このノードを飛ばす。</summary>
        public IReadOnlyList<string> FlagsForbidden { get; set; } = Array.Empty<string>();

        /// <summary>
        /// このチャームを付けているときだけ出す（"charmEquipped"。2026-12-12）。
        /// 決勝の井上が「そのチャーム、まだ付けてくれてるんだ」と言う場面など。
        /// </summary>
        public string CharmEquipped { get; set; }

        /// <summary>このチャームを付けていたら飛ばす（"charmNotEquipped"）。</summary>
        public string CharmNotEquipped { get; set; }

        public bool HasChoices => Choices != null && Choices.Count > 0;

        /// <summary>選択肢だけを入れかえた写し（条件で出せない選択肢を外すときに使う）。</summary>
        internal DialogueNode WithChoices(IReadOnlyList<DialogueChoice> choices)
        {
            var copy = (DialogueNode)MemberwiseClone();
            copy.Choices = choices;
            return copy;
        }
    }

    /// <summary>会話1本。dialogues/*.json の1ファイルに対応する。</summary>
    public sealed class DialogueDef
    {
        private readonly Dictionary<string, int> _indexById = new Dictionary<string, int>(StringComparer.Ordinal);

        public DialogueDef(string id, IReadOnlyList<DialogueNode> nodes)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Nodes = nodes ?? throw new ArgumentNullException(nameof(nodes));
            for (var i = 0; i < nodes.Count; i++)
            {
                var nodeId = nodes[i].Id;
                if (string.IsNullOrEmpty(nodeId))
                {
                    continue;
                }

                _indexById[nodeId] = i;
            }
        }

        public string Id { get; }

        public IReadOnlyList<DialogueNode> Nodes { get; }

        public DialogueNode StartNode => Nodes.Count > 0 ? Nodes[0] : null;

        public DialogueNode Find(string nodeId)
        {
            return nodeId != null && _indexById.TryGetValue(nodeId, out var index) ? Nodes[index] : null;
        }

        public int IndexOf(DialogueNode node)
        {
            return node != null && node.Id != null && _indexById.TryGetValue(node.Id, out var index) ? index : -1;
        }
    }
}
