using System;

namespace SquareCat.Core
{
    /// <summary>누끼의 투명도를 보고 고양이가 있는 자리를 찾는다.</summary>
    public static class CatFrame
    {
        private const byte Solid = 128;
        private const float Margin = 0.08f;

        /// <summary>고양이가 가운데 오는 정사각형. 고양이를 못 찾으면 사진 가운데를 쓴다.</summary>
        public static PixelRect Around(PixelGrid<byte> alpha)
        {
            int left = alpha.Width, right = -1, bottom = alpha.Height, top = -1;
            for (int y = 0; y < alpha.Height; y++)
                for (int x = 0; x < alpha.Width; x++)
                {
                    if (alpha[x, y] < Solid) continue;
                    left = Math.Min(left, x);
                    right = Math.Max(right, x);
                    bottom = Math.Min(bottom, y);
                    top = Math.Max(top, y);
                }

            int biggest = Math.Min(alpha.Width, alpha.Height);
            if (right < 0) return new PixelRect((alpha.Width - biggest) / 2, (alpha.Height - biggest) / 2, biggest);

            int catSize = Math.Max(right - left, top - bottom) + 1;
            int size = Math.Min(biggest, (int)(catSize * (1f + Margin * 2f)));
            return new PixelRect(
                Clamp((left + right + 1 - size) / 2, alpha.Width - size),
                Clamp((bottom + top + 1 - size) / 2, alpha.Height - size),
                size);
        }

        private static int Clamp(int value, int max) => Math.Max(0, Math.Min(value, max));
    }
}
