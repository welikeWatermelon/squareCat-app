using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>에디터에서 쓰는 가짜 누끼. 고양이를 찾지 않고 사진 가운데를 동그랗게 오린다.</summary>
    public sealed class OvalCutoutMaker : ICutoutMaker
    {
        private const float Radius = 0.42f;

        public Task<PixelGrid<byte>> FindCatAsync(PixelGrid<Color32> picture)
        {
            var alpha = new byte[picture.Width * picture.Height];
            float side = Mathf.Min(picture.Width, picture.Height) * Radius;
            for (int y = 0; y < picture.Height; y++)
                for (int x = 0; x < picture.Width; x++)
                {
                    float dx = x + 0.5f - picture.Width / 2f, dy = y + 0.5f - picture.Height / 2f;
                    float edge = side - Mathf.Sqrt(dx * dx + dy * dy);
                    alpha[y * picture.Width + x] = (byte)(255 * Mathf.Clamp01(edge / 3f));
                }
            return Task.FromResult(new PixelGrid<byte>(alpha, picture.Width, picture.Height));
        }
    }
}
