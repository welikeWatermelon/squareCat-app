namespace SquareCat.Core
{
    /// <summary>
    /// 상자 한 면의 좌표축. 메시의 UV와 칠이 똑같은 축을 써야 무늬가 모서리에서 이어진다.
    /// Right는 그 면을 밖에서 봤을 때의 오른쪽이라, 나중에 그림을 그려 넣어도 좌우가 뒤집히지 않는다.
    /// </summary>
    public readonly struct FaceFrame
    {
        public readonly V3 Normal, Right, Up;

        private FaceFrame(V3 normal, V3 up)
        {
            Normal = normal;
            Up = up;
            // Unity는 왼손 좌표계: right = up x forward, 여기서 forward(보는 방향) = -normal
            Right = V3.Cross(up, normal * -1f);
        }

        /// <summary>a, b는 -1..1. 결과는 한 변이 -1..1인 정육면체 위의 점.</summary>
        public V3 PointAt(float a, float b) => Normal + Right * a + Up * b;

        public static FaceFrame Get(BoxFace face)
        {
            switch (face)
            {
                case BoxFace.PosX: return new FaceFrame(new V3(1, 0, 0), new V3(0, 1, 0));
                case BoxFace.NegX: return new FaceFrame(new V3(-1, 0, 0), new V3(0, 1, 0));
                case BoxFace.PosY: return new FaceFrame(new V3(0, 1, 0), new V3(0, 0, -1));
                case BoxFace.NegY: return new FaceFrame(new V3(0, -1, 0), new V3(0, 0, 1));
                case BoxFace.PosZ: return new FaceFrame(new V3(0, 0, 1), new V3(0, 1, 0));
                default: return new FaceFrame(new V3(0, 0, -1), new V3(0, 1, 0));
            }
        }
    }
}
