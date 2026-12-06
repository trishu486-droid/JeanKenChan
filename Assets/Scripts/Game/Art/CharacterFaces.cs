using System.Collections.Generic;
using UnityEngine;

namespace JeanKenChan.Game.Art
{
    /// <summary>
    /// 立ち絵から顔のまわりを横長（2:1）に切り抜いた絵。日常画面の LIME の「だれに？」のカードと、右下の詳細に使う。
    /// 立ち絵はどれも同じ大きさ（1696x2528）で、頭が上のまん中にあるので、同じ場所を切り抜く。
    /// 切り抜いた絵は子ごとに1枚だけ作って使い回す（RenderTexture）。
    /// </summary>
    public static class CharacterFaces
    {
        /// <summary>切り抜く幅（立ち絵の幅に対して）。</summary>
        private const float CropWidth = 0.5f;

        /// <summary>切り抜くまん中の高さ（立ち絵の上から）。</summary>
        private const float CenterFromTop = 0.145f;

        private const int Width = 512;
        private const int Height = 256;

        private static readonly Dictionary<Texture2D, RenderTexture> Cache = new Dictionary<Texture2D, RenderTexture>();

        /// <summary>その子の顔の絵（立ち絵の expression。無ければ通常顔）。立ち絵が無ければ null。</summary>
        public static Texture Get(ArtLibrary art, string characterId, string expression = ArtLibrary.DefaultExpression)
        {
            var source = art != null ? art.Character(characterId, expression) : null;
            if (source == null)
            {
                return null;
            }

            if (Cache.TryGetValue(source, out var face) && face != null && face.IsCreated())
            {
                return face;
            }

            if (face == null)
            {
                face = new RenderTexture(Width, Height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
                {
                    name = "face_" + characterId,
                    hideFlags = HideFlags.DontSave,
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp,
                };
                Cache[source] = face;
            }

            face.Create();

            // 絵の UV（下が 0）で、横 CropWidth・縦はその半分の比の範囲を切り抜く
            var cropHeight = CropWidth * source.width / source.height / 2f;
            var scale = new Vector2(CropWidth, cropHeight);
            var offset = new Vector2(0.5f - CropWidth / 2f, 1f - CenterFromTop - cropHeight / 2f);
            Graphics.Blit(source, face, scale, offset);
            return face;
        }
    }
}
