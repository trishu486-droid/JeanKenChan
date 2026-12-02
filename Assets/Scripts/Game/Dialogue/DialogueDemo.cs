using JeanKenChan.Core.Data;
using JeanKenChan.Core.Progress;
using JeanKenChan.Game.Data;
using UnityEngine;

namespace JeanKenChan.Game.Dialogue
{
    /// <summary>
    /// 会話画面を試すための仮の起動役。インスペクタで選んだ会話を流し、終わったら最初からもう一度。
    /// ぶらつき画面ができて、ゲームの流れから会話を呼ぶようになったら消す。
    /// </summary>
    public sealed class DialogueDemo : MonoBehaviour
    {
        [SerializeField]
        private DialogueScreen _screen;

        [Tooltip("流す会話のID（StreamingAssets/Data/dialogues のファイル名）")]
        [SerializeField]
        private string _dialogueId = "dlg_prologue";

        [Tooltip("背景にする行き先のID（Art/Backgrounds のファイル名）。空なら背景なし")]
        [SerializeField]
        private string _backgroundId = "shopping_street";

        private GameDatabase _database;

        public DialogueScreen Screen => _screen;

        /// <summary>別の会話に切り替えて最初から流す。</summary>
        public void Play(string dialogueId, string backgroundId)
        {
            _dialogueId = dialogueId;
            _backgroundId = backgroundId;
            Play();
        }

        private void Start()
        {
            _screen.Finished += OnFinished;
            Play();
        }

        private void OnDestroy()
        {
            if (_screen != null)
            {
                _screen.Finished -= OnFinished;
            }
        }

        private void Play()
        {
            try
            {
                _database ??= StreamingAssetsDataSource.LoadDatabase();
            }
            catch (DataLoadException exception)
            {
                Debug.LogError("データを読めませんでした: " + exception.Message);
                _screen.ShowSystemMessage("データを読めませんでした:\n" + exception.Message);
                return;
            }

            if (!_database.Dialogues.TryGetValue(_dialogueId, out var dialogue))
            {
                _screen.SetBackground(_backgroundId);
                _screen.ShowSystemMessage(
                    "会話「" + _dialogueId + "」が見つかりません。インスペクタの Dialogue Id を確かめてください。");
                return;
            }

            _screen.Play(_database, dialogue, new GameProgress(), _backgroundId);
        }

        private void OnFinished()
        {
            _screen.ShowSystemMessage("（会話はここまで。クリックで最初から）", Play);
        }
    }
}
