using UnityEngine;

namespace JeanKenChan.Game.Minigame
{
    /// <summary>
    /// たぬきゲームのちび1つ（2D の物理の丸）。同じちびにふれたら、<see cref="TanukiGame"/> にくっつけてもらう。
    /// </summary>
    public sealed class TanukiPiece : MonoBehaviour
    {
        /// <summary>何番のちびか（0 が主人公、いちばん大きいのがたぬき）。</summary>
        public int Index;

        /// <summary>もうくっついて消えることになった。</summary>
        public bool Merged;

        /// <summary>落としてからの時間（秒。箱からあふれたかを見るのに使う）。</summary>
        public float Age;

        public Rigidbody2D Body;

        internal TanukiGame Game;

        private void OnCollisionEnter2D(Collision2D collision) => Touch(collision);

        private void OnCollisionStay2D(Collision2D collision) => Touch(collision);

        private void Touch(Collision2D collision)
        {
            if (Game == null || Merged)
            {
                return;
            }

            var other = collision.collider.GetComponent<TanukiPiece>();
            if (other == null || other.Merged || other.Index != Index || other.GetInstanceID() < GetInstanceID())
            {
                return;
            }

            var point = collision.contactCount > 0 ? collision.GetContact(0).point : (Vector2)transform.position;
            Game.Merge(this, other, point);
        }
    }
}
