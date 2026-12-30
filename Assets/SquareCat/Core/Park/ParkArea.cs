namespace SquareCat.Core
{
    /// <summary>고양이가 걸어 다닐 수 있는 직사각형.</summary>
    public readonly struct ParkArea
    {
        public readonly float Left, Right, Front, Back;

        /// <param name="front">화면 아래쪽 끝(Z).</param>
        /// <param name="back">화면 위쪽 끝(Z).</param>
        public ParkArea(float left, float right, float front, float back)
        {
            Left = left;
            Right = right;
            Front = front;
            Back = back;
        }
    }
}
