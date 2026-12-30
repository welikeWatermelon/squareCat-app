namespace SquareCat.Core
{
    /// <summary>몸을 이루는 상자 하나. 위치는 부모 관절 기준이다.</summary>
    public sealed class PartSpec
    {
        public CatPart Part;
        /// <summary>null이면 몸 전체(Rig)에 바로 붙는다.</summary>
        public CatPart? Parent;
        /// <summary>회전하는 관절의 위치 (부모 기준).</summary>
        public V3 Pivot;
        /// <summary>관절에서 상자 중심까지의 거리.</summary>
        public V3 Center;
        public V3 Size;
        public float Radius;
        /// <summary>위쪽 끝의 너비와 두께 비율. 둘 다 1이면 상자, 0에 가까우면 삼각 귀.</summary>
        public float TopWidth = 1f, TopDepth = 1f;
        /// <summary>true면 고양이별 칠(아틀라스)을 입는다. 목걸이·방울은 부품이라 false.</summary>
        public bool Painted = true;
        /// <summary>가만히 있을 때의 기울기(도).</summary>
        public V3 Tilt;
    }
}
