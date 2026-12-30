namespace SquareCat.Core
{
    /// <summary>연출에서 쓰는 움직임 곡선. 입력은 모두 0~1로 잘라 쓴다.</summary>
    internal static class Ease
    {
        public static float Clamp(float t) => t < 0f ? 0f : t > 1f ? 1f : t;

        public static float Smooth(float t)
        {
            t = Clamp(t);
            return t * t * (3f - 2f * t);
        }

        /// <summary>from에서 시작해 over를 지나 1로 돌아온다. 눌렸다 튀어나오는 느낌.</summary>
        public static float Pop(float t, float from, float over)
        {
            const float peak = 0.65f;
            return t < peak ? Mix(from, over, Smooth(t / peak)) : Mix(over, 1f, Smooth((t - peak) / (1f - peak)));
        }

        public static float Mix(float a, float b, float t) => a + (b - a) * t;
        public static V3 Mix(V3 a, V3 b, float t) => a + (b - a) * t;
    }
}
