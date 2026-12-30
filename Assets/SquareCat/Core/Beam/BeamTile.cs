namespace SquareCat.Core
{
    /// <summary>
    /// 고양이 뒤에 깔리는 둥근 네모 받침의 자리. 단위는 화면 pt이고 가로는 늘 화면 가운데다.
    /// 3D 고양이 그림도 이 자리와 크기를 따라 움직인다.
    /// </summary>
    public readonly struct BeamTile
    {
        /// <summary>크기가 1일 때 받침의 한 변.</summary>
        public const float FullSize = 300f;

        public readonly float CenterY, Scale;

        public BeamTile(float centerY, float scale)
        {
            CenterY = centerY;
            Scale = scale;
        }

        internal static BeamTile Mix(BeamTile a, BeamTile b, float t) =>
            new BeamTile(Ease.Mix(a.CenterY, b.CenterY, t), Ease.Mix(a.Scale, b.Scale, t));
    }
}
