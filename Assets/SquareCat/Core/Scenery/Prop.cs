namespace SquareCat.Core
{
    /// <summary>공원에 놓인 소품 하나.</summary>
    public readonly struct Prop
    {
        public readonly PropKind Kind;
        public readonly float X, Z, Scale, Turn;

        /// <summary>같은 종류 안에서의 차이. 나무의 잎 색, 꽃의 색 등. 뜻은 PropShapes가 정한다.</summary>
        public readonly int Variant;

        public Prop(PropKind kind, float x, float z, float scale = 1f, float turn = 0f, int variant = 0)
        {
            Kind = kind;
            X = x;
            Z = z;
            Scale = scale;
            Turn = turn;
            Variant = variant;
        }
    }
}
