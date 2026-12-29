using System;

namespace SquareCat.Core
{
    /// <summary>
    /// 고양이별 칠의 재료. 지금은 코드로 그린 임시 무늬이고,
    /// 나중에는 서버가 Gemini로 뽑은 색·무늬가 이 자리에 들어온다.
    /// </summary>
    public sealed class CatPaint
    {
        public string Name;
        public Pattern Pattern;
        public Rgb Base, Mark, Patch, Chest, Eye;
        /// <summary>사진으로 만든 얼굴 그림. 없으면 코드로 그린 임시 얼굴을 쓴다.</summary>
        public FaceImage Face;

        private static readonly Rgb Pink = new Rgb(0xE0A098);
        private static readonly Rgb Line = new Rgb(0x3B2E2A);

        public static readonly CatPaint[] Presets =
        {
            new CatPaint { Name = "크림", Pattern = Pattern.Tabby, Base = new Rgb(0xEBCB9C), Mark = new Rgb(0xC9995F), Chest = new Rgb(0xFBF4E6), Eye = new Rgb(0x8A8B45) },
            new CatPaint { Name = "치즈", Pattern = Pattern.Tabby, Base = new Rgb(0xE39A4A), Mark = new Rgb(0xB9682A), Chest = new Rgb(0xFFF3E2), Eye = new Rgb(0xB58A2B) },
            new CatPaint { Name = "턱시도", Pattern = Pattern.Tuxedo, Base = new Rgb(0x35353B), Mark = new Rgb(0x35353B), Chest = new Rgb(0xF6F4EF), Eye = new Rgb(0xC7B23C) },
            new CatPaint { Name = "삼색", Pattern = Pattern.Calico, Base = new Rgb(0xF7F1E7), Mark = new Rgb(0x453C39), Patch = new Rgb(0xDB8F45), Chest = new Rgb(0xF7F1E7), Eye = new Rgb(0x7F9A4E) },
            new CatPaint { Name = "고등어", Pattern = Pattern.Tabby, Base = new Rgb(0x9C9A94), Mark = new Rgb(0x57544F), Chest = new Rgb(0xEDEBE6), Eye = new Rgb(0x90A04A) },
            new CatPaint { Name = "까망", Pattern = Pattern.Solid, Base = new Rgb(0x2C2A2E), Mark = new Rgb(0x2C2A2E), Chest = new Rgb(0x2C2A2E), Eye = new Rgb(0xD6B740) },
        };

        /// <summary>상자 위의 점 p(-1..1)에 칠할 색. 3차원 위치로 정해서 무늬가 모서리에서 이어진다.</summary>
        public Rgb ColorAt(CatPart part, BoxFace face, V3 p)
        {
            if (part == CatPart.Head && face == BoxFace.PosZ && TryFace(p, out var detail)) return detail;
            return CoatAt(part, face, p);
        }

        /// <summary>
        /// 얼굴 그림이 있을 때 머리 앞면의 색. 가장자리에서는 털색으로 서서히 넘어가서
        /// 그림과 머리 옆면의 경계가 보이지 않게 한다.
        /// </summary>
        public Rgb FaceColorAt(float a, float b, float footprint, V3 p)
        {
            // 머리 앞면은 옆으로 넓다. 정사각형 그림이 눌리지 않게 위아래를 조금 잘라 쓴다.
            var drawn = Face.Sample(a, b * CatBody.HeadFrontRatio, footprint);
            float edge = Math.Max(Math.Abs(a), Math.Abs(b));
            if (edge <= FaceBlendStart) return drawn;
            float t = (edge - FaceBlendStart) / (1f - FaceBlendStart);
            return Rgb.Mix(drawn, CoatAt(CatPart.Head, BoxFace.PosZ, p), t * t * (3f - 2f * t));
        }

        // 한 변에 8%만 섞는다. 더 넓히면 눈꼬리가 흐려진다.
        private const float FaceBlendStart = 0.84f;

        private Rgb CoatAt(CatPart part, BoxFace face, V3 p)
        {
            if ((part == CatPart.EarL || part == CatPart.EarR) && face == BoxFace.PosZ
                && Math.Abs(p.X) < 0.62f && p.Y < 0.55f) return Pink;

            switch (Pattern)
            {
                case Pattern.Tabby: return IsChest(part, p) ? Chest : IsStripe(part, p) ? Mark : Base;
                case Pattern.Tuxedo: return IsTuxedoWhite(part, p) ? Chest : Base;
                case Pattern.Calico: return CalicoColor(part, p);
                default: return Base;
            }
        }

        private bool TryFace(V3 p, out Rgb color)
        {
            float ax = Math.Abs(p.X);
            // 찡그린 눈: 안쪽으로 내려오는 사선으로 윗부분을 덮는다.
            float ex = ax - 0.46f, ey = p.Y - 0.02f;
            float lid = p.Y - (-0.02f + ax * 0.34f);
            if (ex * ex / 0.042f + ey * ey / 0.040f < 1f)
            {
                if (lid > 0.07f) { color = default; return false; }
                if (lid > 0f) { color = Line; return true; }
                color = Math.Abs(ex) < 0.055f ? Line : Eye;
                return true;
            }
            // 코와 입
            if (p.Y < -0.22f && p.Y > -0.34f && ax < (p.Y + 0.36f) * 0.85f) { color = Pink; return true; }
            if (ax < 0.02f && p.Y <= -0.34f && p.Y > -0.44f) { color = Line; return true; }
            float mouth = -0.44f - ax * 0.45f;
            if (ax < 0.20f && Math.Abs(p.Y - mouth) < 0.025f) { color = Line; return true; }
            color = default;
            return false;
        }

        private static bool IsChest(CatPart part, V3 p)
        {
            if (part == CatPart.Body) return p.Z > 0.80f && Math.Abs(p.X) < 0.75f || p.Y < -0.85f;
            if (part == CatPart.Head) return p.Z > 0.9f && p.Y < -0.12f && Math.Abs(p.X) < 0.42f - (p.Y + 0.6f) * 0.25f;
            return IsLeg(part) && p.Y < -0.45f;
        }

        private static bool IsStripe(CatPart part, V3 p)
        {
            float ax = Math.Abs(p.X);
            switch (part)
            {
                case CatPart.Head:
                    // 이마에서 정수리로 이어지는 세 줄, 뺨의 두 줄
                    if (p.Y > 0.45f && p.Z > -0.35f) return ax < 0.09f || ax > 0.24f && ax < 0.40f;
                    return ax > 0.86f && (Math.Abs(p.Y + 0.10f) < 0.07f || Math.Abs(p.Y + 0.38f) < 0.07f) && p.Z > -0.2f;
                case CatPart.Body:
                    return p.Y > -0.35f && Frac((p.Z + 1f) * 1.75f) < 0.36f;
                case CatPart.Tail:
                    return Frac((p.Y + 1f) * 2f) < 0.42f;
                default:
                    return IsLeg(part) && Math.Abs(p.Y - 0.15f) < 0.18f;
            }
        }

        private static bool IsTuxedoWhite(CatPart part, V3 p)
        {
            if (part == CatPart.Tail) return p.Y > 0.72f;
            if (part == CatPart.Head)
                return p.Z > 0.9f && (p.Y < -0.10f && Math.Abs(p.X) < 0.55f || Math.Abs(p.X) < 0.10f && p.Y < 0.5f);
            return IsChest(part, p);
        }

        private Rgb CalicoColor(CatPart part, V3 p)
        {
            if (IsLeg(part)) return part == CatPart.LegBL && p.Y > -0.2f ? Patch : Base;
            if (part == CatPart.EarL) return Mark;
            if (part == CatPart.EarR) return Patch;
            if (part == CatPart.Tail) return p.Y > 0f ? Mark : Patch;
            if (part == CatPart.Head)
            {
                if (p.Y > 0.12f && p.X < -0.14f) return Mark;
                return p.Y > 0.05f && p.X > 0.20f ? Patch : Base;
            }
            if (Blob(p, 0.55f, 0.9f, 0.35f, 0.62f) || Blob(p, -0.95f, 0.2f, -0.55f, 0.55f)) return Patch;
            return Blob(p, -0.6f, 0.95f, 0.1f, 0.55f) || Blob(p, 0.95f, 0.3f, -0.65f, 0.5f) ? Mark : Base;
        }

        private static bool Blob(V3 p, float x, float y, float z, float r)
        {
            float dx = p.X - x, dy = p.Y - y, dz = p.Z - z;
            return dx * dx + dy * dy + dz * dz < r * r;
        }

        private static bool IsLeg(CatPart part) => part >= CatPart.LegFL && part <= CatPart.LegBR;
        private static float Frac(float v) => v - (float)Math.Floor(v);
    }
}
