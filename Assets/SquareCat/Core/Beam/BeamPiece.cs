namespace SquareCat.Core
{
    /// <summary>빔 연출에서 네모 조각 하나의 자리.</summary>
    public readonly struct BeamPiece
    {
        public readonly V3 Position;

        /// <summary>한 변의 길이. 0이면 보이지 않는다.</summary>
        public readonly float Size;

        /// <summary>두께. 처음에는 납작하고 점점 도톰해진다.</summary>
        public readonly float Depth;

        /// <summary>도(degree).</summary>
        public readonly float Turn;

        public BeamPiece(V3 position, float size, float depth, float turn)
        {
            Position = position;
            Size = size;
            Depth = depth;
            Turn = turn;
        }
    }
}
