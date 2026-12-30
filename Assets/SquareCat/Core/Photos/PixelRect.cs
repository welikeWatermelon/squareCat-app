namespace SquareCat.Core
{
    /// <summary>그림 안의 직사각형 자리. 그림 밖으로 나가도 된다.</summary>
    public readonly struct PixelRect
    {
        public readonly int X, Y, Width, Height;

        public PixelRect(int x, int y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }
    }
}
