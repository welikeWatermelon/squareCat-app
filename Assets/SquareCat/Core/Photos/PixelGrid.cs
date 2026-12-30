using System;

namespace SquareCat.Core
{
    /// <summary>
    /// 그림을 돌리고 뒤집고 자른다. Unity처럼 맨 아래 줄이 먼저 온다.
    /// 메서드 이름의 방향은 눈에 보이는 방향이다.
    /// </summary>
    public sealed class PixelGrid<T>
    {
        public readonly T[] Pixels;
        public readonly int Width, Height;

        public PixelGrid(T[] pixels, int width, int height)
        {
            if (pixels.Length != width * height) throw new ArgumentException("픽셀 수가 크기와 달라요.");
            Pixels = pixels;
            Width = width;
            Height = height;
        }

        public T this[int x, int y] => Pixels[y * Width + x];

        public PixelGrid<T> RotateClockwise(int degrees)
        {
            switch (((degrees % 360) + 360) % 360)
            {
                case 90: return Map(Height, Width, (x, y) => this[Width - 1 - y, x]);
                case 180: return Map(Width, Height, (x, y) => this[Width - 1 - x, Height - 1 - y]);
                case 270: return Map(Height, Width, (x, y) => this[y, Height - 1 - x]);
                default: return this;
            }
        }

        public PixelGrid<T> FlipHorizontal() => Map(Width, Height, (x, y) => this[Width - 1 - x, y]);

        public PixelGrid<T> FlipVertical() => Map(Width, Height, (x, y) => this[x, Height - 1 - y]);

        /// <summary>그림 밖으로 나간 자리는 가장 가까운 가장자리 픽셀로 채운다.</summary>
        public PixelGrid<T> Crop(PixelRect rect) => Map(
            rect.Width, rect.Height, (x, y) => this[Limit(rect.X + x, Width), Limit(rect.Y + y, Height)]);

        /// <summary>그림 밖으로 나간 자리를 outside로 채운다.</summary>
        public PixelGrid<T> Crop(PixelRect rect, T outside) => Map(rect.Width, rect.Height, (x, y) =>
        {
            int px = rect.X + x, py = rect.Y + y;
            return px < 0 || py < 0 || px >= Width || py >= Height ? outside : this[px, py];
        });

        /// <summary>EXIF 방향 값을 지워도 되게 그림 자체를 바로 세운다.</summary>
        public PixelGrid<T> Upright(int orientation)
        {
            switch (orientation)
            {
                case 2: return FlipHorizontal();
                case 3: return RotateClockwise(180);
                case 4: return FlipVertical();
                case 5: return FlipHorizontal().RotateClockwise(270);
                case 6: return RotateClockwise(90);
                case 7: return FlipHorizontal().RotateClockwise(90);
                case 8: return RotateClockwise(270);
                default: return this;
            }
        }

        private static int Limit(int value, int size) => Math.Max(0, Math.Min(value, size - 1));

        private static PixelGrid<T> Map(int width, int height, Func<int, int, T> source)
        {
            var pixels = new T[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    pixels[y * width + x] = source(x, y);
            return new PixelGrid<T>(pixels, width, height);
        }
    }
}
