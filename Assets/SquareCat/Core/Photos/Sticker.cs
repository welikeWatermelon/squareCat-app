using System;

namespace SquareCat.Core
{
    /// <summary>누끼 둘레에 스티커처럼 흰 테두리를 두른다.</summary>
    public static class Sticker
    {
        private const float Diagonal = 1.4142135f;

        /// <summary>테두리까지 포함한 투명도. 값이 0보다 크고 누끼가 비치지 않는 자리가 흰 테두리다.</summary>
        public static PixelGrid<byte> Outline(PixelGrid<byte> alpha, float width)
        {
            var distance = DistanceToCat(alpha);
            var result = new byte[distance.Length];
            for (int i = 0; i < result.Length; i++)
            {
                float cover = Math.Max(0f, Math.Min(1f, width - distance[i] + 0.5f)); // 가장자리 1픽셀은 부드럽게
                result[i] = Math.Max(alpha.Pixels[i], (byte)(cover * 255f));
            }
            return new PixelGrid<byte>(result, alpha.Width, alpha.Height);
        }

        /// <summary>앞뒤로 두 번만 훑어서 모든 픽셀의 거리를 어림한다. 픽셀 수에만 비례해서 빠르다.</summary>
        private static float[] DistanceToCat(PixelGrid<byte> alpha)
        {
            int width = alpha.Width, height = alpha.Height;
            var d = new float[width * height];
            for (int i = 0; i < d.Length; i++) d[i] = alpha.Pixels[i] >= 128 ? 0f : 1e6f;

            void Near(int x, int y, int dx, int dy, float step)
            {
                int nx = x + dx, ny = y + dy;
                if (nx < 0 || ny < 0 || nx >= width || ny >= height) return;
                d[y * width + x] = Math.Min(d[y * width + x], d[ny * width + nx] + step);
            }

            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    Near(x, y, -1, 0, 1f);
                    Near(x, y, 0, -1, 1f);
                    Near(x, y, -1, -1, Diagonal);
                    Near(x, y, 1, -1, Diagonal);
                }
            for (int y = height - 1; y >= 0; y--)
                for (int x = width - 1; x >= 0; x--)
                {
                    Near(x, y, 1, 0, 1f);
                    Near(x, y, 0, 1, 1f);
                    Near(x, y, 1, 1, Diagonal);
                    Near(x, y, -1, 1, Diagonal);
                }
            return d;
        }
    }
}
