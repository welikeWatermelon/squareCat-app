namespace SquareCat.Core
{
    /// <summary>눈매. 눈 가운데에서 잰 눈꺼풀 선의 높이와, 바깥쪽으로 갈수록 올라가는 정도(u).</summary>
    public readonly struct Lid
    {
        public static readonly Lid Frown = new Lid(0.42f, 0.30f), Sharp = new Lid(0.62f, 0.34f);
        public static readonly Lid Round = new Lid(9f, 0f), Sleepy = new Lid(0.05f, 0f), Droopy = new Lid(0.72f, -0.34f);

        public readonly float Height, Slope;

        public Lid(float height, float slope)
        {
            Height = height;
            Slope = slope;
        }
    }
}
