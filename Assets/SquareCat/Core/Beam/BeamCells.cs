using System;
using System.Collections.Generic;

namespace SquareCat.Core
{
    /// <summary>누끼를 바둑판으로 나눠 고양이가 있는 칸만 고른다.</summary>
    public static class BeamCells
    {
        /// <summary>누끼 둘레의 여백을 빼면 고양이 너비가 12칸쯤 된다.</summary>
        public const int GridSize = 14;
        private const float MinimumAlpha = 0.3f;

        /// <param name="alpha">한 변이 GridSize보다 큰 누끼.</param>
        /// <param name="colorAt">누끼에서 그 자리의 색.</param>
        public static List<BeamCell> Find(PixelGrid<byte> alpha, Func<int, int, Rgb> colorAt)
        {
            var cells = new List<BeamCell>();
            for (int row = 0; row < GridSize; row++)
                for (int column = 0; column < GridSize; column++)
                    if (TryAverage(alpha, colorAt, column, row, out var color))
                        cells.Add(new BeamCell((column + 0.5f) / GridSize, (row + 0.5f) / GridSize, color));
            return cells;
        }

        private static bool TryAverage(
            PixelGrid<byte> alpha, Func<int, int, Rgb> colorAt, int column, int row, out Rgb color)
        {
            int left = column * alpha.Width / GridSize, right = (column + 1) * alpha.Width / GridSize;
            int bottom = row * alpha.Height / GridSize, top = (row + 1) * alpha.Height / GridSize;
            float r = 0f, g = 0f, b = 0f, weight = 0f;
            for (int y = bottom; y < top; y++)
                for (int x = left; x < right; x++)
                {
                    float a = alpha[x, y] / 255f; // 투명한 자리의 색은 검정인 경우가 많아 투명도만큼만 섞는다.
                    var pixel = colorAt(x, y);
                    r += pixel.R * a;
                    g += pixel.G * a;
                    b += pixel.B * a;
                    weight += a;
                }
            color = default;
            if (weight / ((right - left) * (top - bottom)) < MinimumAlpha) return false;
            color = new Rgb((int)(r / weight) << 16 | (int)(g / weight) << 8 | (int)(b / weight));
            return true;
        }
    }
}
