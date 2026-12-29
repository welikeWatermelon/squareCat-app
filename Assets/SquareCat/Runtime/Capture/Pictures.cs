using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>그림 파일, Texture2D, PixelGrid 사이를 오간다.</summary>
    public static class Pictures
    {
        private const int JpegQuality = 88;

        /// <summary>그림 파일을 연다. 읽지 못하면 null. 다 쓰면 만든 쪽이 Destroy한다.</summary>
        public static Texture2D Open(byte[] file)
        {
            if (file == null || file.Length == 0) return null;
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            if (texture.LoadImage(file)) return texture;
            Object.Destroy(texture);
            return null;
        }

        public static PixelGrid<Color32> Read(Texture2D texture) =>
            new PixelGrid<Color32>(texture.GetPixels32(), texture.width, texture.height);

        public static Texture2D ToTexture(PixelGrid<Color32> picture)
        {
            var texture = new Texture2D(picture.Width, picture.Height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
            };
            texture.SetPixels32(picture.Pixels);
            texture.Apply(false);
            return texture;
        }

        /// <summary>긴 쪽이 maxSide를 넘지 않게 줄인다. 이미 작으면 그대로 돌려준다.</summary>
        public static PixelGrid<Color32> Shrink(PixelGrid<Color32> picture, int maxSide)
        {
            int longSide = Mathf.Max(picture.Width, picture.Height);
            if (longSide <= maxSide) return picture;

            float scale = (float)maxSide / longSide;
            int width = Mathf.Max(1, Mathf.RoundToInt(picture.Width * scale));
            int height = Mathf.Max(1, Mathf.RoundToInt(picture.Height * scale));
            var source = ToTexture(picture);
            // sRGB로 맞추지 않으면 Linear 프로젝트에서 사진이 어두워진다.
            var target = RenderTexture.GetTemporary(
                width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var previous = RenderTexture.active;
            var result = new Texture2D(width, height, TextureFormat.RGBA32, false);
            try
            {
                Graphics.Blit(source, target);
                RenderTexture.active = target;
                result.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                return new PixelGrid<Color32>(result.GetPixels32(), width, height);
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                Object.Destroy(source);
                Object.Destroy(result);
            }
        }

        /// <summary>새로 만든 JPEG이라 촬영 위치 같은 정보가 들어 있지 않다.</summary>
        public static byte[] ToJpeg(PixelGrid<Color32> picture)
        {
            var texture = ToTexture(picture);
            byte[] file = texture.EncodeToJPG(JpegQuality);
            Object.Destroy(texture);
            return file;
        }

        public static byte[] ToPng(PixelGrid<Color32> picture)
        {
            var texture = ToTexture(picture);
            byte[] file = texture.EncodeToPNG();
            Object.Destroy(texture);
            return file;
        }
    }
}
