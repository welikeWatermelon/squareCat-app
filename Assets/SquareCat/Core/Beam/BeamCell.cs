namespace SquareCat.Core
{
    /// <summary>사진을 바둑판으로 나눴을 때 고양이가 있는 칸.</summary>
    public readonly struct BeamCell
    {
        /// <summary>사진 안의 가운데 위치, 0~1. 왼쪽 아래가 (0,0)이다.</summary>
        public readonly float U, V;

        /// <summary>칸 안에서 고양이 부분만 평균 낸 색.</summary>
        public readonly Rgb Color;

        public BeamCell(float u, float v, Rgb color)
        {
            U = u;
            V = v;
            Color = color;
        }
    }
}
