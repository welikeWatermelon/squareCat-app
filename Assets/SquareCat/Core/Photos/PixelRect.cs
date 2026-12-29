namespace SquareCat.Core
{
    /// <summary>그림 안의 정사각형 자리.</summary>
    public readonly struct PixelRect
    {
        public readonly int X, Y, Size;

        public PixelRect(int x, int y, int size)
        {
            X = x;
            Y = y;
            Size = size;
        }
    }
}
