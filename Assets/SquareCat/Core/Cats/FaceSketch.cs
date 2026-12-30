using System;

namespace SquareCat.Core
{
    /// <summary>
    /// 코드로 그리는 얼굴. Gemini가 그린 얼굴이 없는 연습용 고양이에만 쓴다.
    /// 크기는 디자인팀 기준서 6번이고, 단위는 u, 머리 가운데가 (0,0)이다.
    /// </summary>
    public static class FaceSketch
    {
        /// <summary>머리 앞면의 절반 크기(u). 면 위의 위치(-1..1)에 곱해서 쓴다.</summary>
        public const float HalfWidth = 5f, HalfHeight = 4.5f;

        private const float EyeX = 2.35f, EyeY = -0.35f, OutlineWidth = 0.16f;
        private static readonly Rgb Line = new Rgb(0x2A2020), Pupil = new Rgb(0x17120F), White = new Rgb(0xFFFFFF);
        private static readonly Rgb Nose = new Rgb(0xC9776B);

        /// <summary>눈·코·입 자리면 그 색을 돌려준다. 털이 보이는 자리면 null.</summary>
        public static Rgb? ColorAt(float x, float y, Rgb iris, Lid lid)
        {
            float outward = Math.Abs(x) - EyeX, up = y - EyeY;
            float eye = RoundedSquare(outward, up, 1.15f, 1.15f, 0.72f);
            float cover = up - (lid.Height + lid.Slope * outward); // 0보다 크면 눈꺼풀이 덮은 자리
            float edge = Math.Max(eye, cover);
            if (edge < 0f)
            {
                // 반짝임은 두 눈 모두 보는 사람의 오른쪽 위에 있다.
                float shineX = (x > 0f ? outward : -outward) - 0.30f;
                if (RoundedSquare(shineX, up - 0.10f, 0.23f, 0.23f, 0.15f) < 0f) return White;
                if (RoundedSquare(outward, up + 0.1f, 0.39f, 0.78f, 0.34f) < 0f) return Pupil;
                return up < 0f ? Rgb.Mix(iris, White, 0.22f) : iris;
            }
            if (edge < OutlineWidth) return Line;

            float side = Math.Abs(x);
            if (RoundedSquare(x, y + 1.95f, 0.62f + (y + 1.95f) * 0.25f, 0.39f, 0.2f) < 0f) return Nose;
            if (side < 0.10f && y < -2.3f && y > -2.75f) return Line;
            bool isMouth = side < 0.95f && Math.Abs(y + 2.72f + side * 0.36f) < 0.11f;
            return isMouth ? Line : (Rgb?)null;
        }

        /// <summary>모서리가 둥근 네모까지의 거리. 안쪽이면 음수.</summary>
        private static float RoundedSquare(float x, float y, float halfWidth, float halfHeight, float radius)
        {
            float dx = Math.Abs(x) - halfWidth + radius, dy = Math.Abs(y) - halfHeight + radius;
            float outside = (float)Math.Sqrt(Math.Max(dx, 0f) * Math.Max(dx, 0f) + Math.Max(dy, 0f) * Math.Max(dy, 0f));
            return outside + Math.Min(Math.Max(dx, dy), 0f) - radius;
        }
    }
}
