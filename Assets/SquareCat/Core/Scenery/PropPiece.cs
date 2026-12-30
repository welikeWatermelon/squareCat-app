namespace SquareCat.Core
{
    /// <summary>소품을 이루는 덩어리 하나. 위치는 소품의 바닥 가운데 기준이다.</summary>
    public sealed class PropPiece
    {
        public V3 Center, Size;
        public float Radius;

        /// <summary>true면 위에서 본 모양만 둥근 납작한 판, false면 모든 모서리가 둥근 상자.</summary>
        public bool IsSlab;

        public Rgb Color;
        public SurfaceKind Surface = SurfaceKind.Matte;
        public float Turn;
    }
}
