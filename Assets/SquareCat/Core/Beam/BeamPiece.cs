namespace SquareCat.Core
{
    /// <summary>빔 연출에서 네모 하나(고리나 조각)의 자리.</summary>
    public readonly struct BeamPiece
    {
        public readonly V3 Position;

        /// <summary>0이면 보이지 않는다.</summary>
        public readonly float Size;

        /// <summary>도(degree). 고리는 화면 안에서, 조각은 세로축으로 돈다.</summary>
        public readonly float Turn;

        public BeamPiece(V3 position, float size, float turn)
        {
            Position = position;
            Size = size;
            Turn = turn;
        }
    }
}
