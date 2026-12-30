using System;

namespace SquareCat.Core
{
    /// <summary>한 순간의 자세. 각도는 도(degree), Unity의 Euler와 같은 방향이다.</summary>
    public struct CatPose
    {
        public float Lift;      // 몸 전체가 뜬 높이
        public float Roll;      // 좌우 뒤뚱거림
        public float Stretch;   // 1보다 크면 위로 늘어나고, 작으면 납작해진다
        public float LegFL, LegFR, LegBL, LegBR;
        public float HeadPitch, HeadYaw, HeadRoll;
        public float TailPitch, TipRoll, EarPitch;
        public float Sit;

        public const float ReactSeconds = 0.9f;
        public const float ArriveSeconds = 0.8f;

        /// <summary>눌렀을 때 고개를 더 드는 각도.</summary>
        private const float ReactLookUp = 22f;
        private const float FallSeconds = 0.3f, FallHeight = 9f;
        private const float SitTilt = 20f;
        private const float Tau = (float)(Math.PI * 2);

        public static CatPose Evaluate(in CatMotion motion)
        {
            float walk = motion.Walk, still = 1f - walk, time = motion.Time;
            float step = Sin(motion.Phase), hop = Math.Abs(step), swing = 26f * walk;
            float breath = Sin(time / 1.6f);
            var pose = new CatPose
            {
                Sit = motion.Sit,
                // 뚱땅뚱땅: 한 걸음마다 통 튀고, 좌우로 번갈아 기운다.
                Lift = 0.055f * walk * hop,
                Roll = 5f * walk * step,
                Stretch = 1f + 0.04f * walk * (hop * 2f - 1f) + 0.015f * still * breath,
                // 대각선 다리가 같이 움직인다.
                LegFL = swing * step,
                LegBR = swing * step,
                LegFR = -swing * step,
                LegBL = -swing * step,
                HeadPitch = -motion.LookUp * still,
                HeadYaw = 6f * walk * Sin(motion.Phase - 0.12f) + 9f * still * Sin(time * 0.11f),
                HeadRoll = 0f,
                TailPitch = 4f * walk * Sin(motion.Phase * 2f),
                TipRoll = 13f * walk * Sin(motion.Phase - 0.2f) + 9f * still * Sin(time * 0.3f),
            };
            if (motion.React is float react && react < ReactSeconds) ApplyReact(ref pose, react);
            if (motion.Fall is float fall) ApplyFall(ref pose, fall);
            return pose;
        }

        /// <summary>터치 반응: 눌렸다가 → 한 번 폴짝 → 고개 갸웃.</summary>
        private static void ApplyReact(ref CatPose pose, float t)
        {
            float fade = Smooth(t / 0.1f) * (1f - Smooth((t - 0.75f) / 0.15f));
            pose.HeadPitch += (-ReactLookUp - pose.HeadPitch) * fade;
            pose.Sit *= 1f - fade;

            if (t < 0.10f) pose.Stretch *= Mix(1f, 0.80f, Smooth(t / 0.10f));
            else if (t < 0.20f) pose.Stretch *= Mix(0.80f, 1.12f, Smooth((t - 0.10f) / 0.10f));
            else if (t < 0.46f) pose.Stretch *= Mix(1.12f, 1f, Smooth((t - 0.20f) / 0.26f));
            else if (t < 0.52f) pose.Stretch *= Mix(1f, 0.86f, Smooth((t - 0.46f) / 0.06f));
            else pose.Stretch *= Mix(0.86f, 1f, Smooth((t - 0.52f) / 0.18f));

            if (t > 0.14f && t < 0.48f)
            {
                float h = (t - 0.14f) / 0.34f, arc = 4f * h * (1f - h);
                pose.Lift += 0.40f * arc;
                pose.LegFL -= 24f * arc;
                pose.LegFR -= 24f * arc;
                pose.LegBL += 26f * arc;
                pose.LegBR += 26f * arc;
                pose.TailPitch += 22f * arc;
                pose.EarPitch -= 14f * arc;
            }
            if (t > 0.50f) pose.HeadRoll += 12f * (float)Math.Sin(Math.PI * (t - 0.50f) / 0.40f);
        }

        /// <summary>공원으로 떨어져서 두 번 튄다.</summary>
        private static void ApplyFall(ref CatPose pose, float t)
        {
            if (t < FallSeconds)
            {
                float f = t / FallSeconds;
                pose.Lift = FallHeight * (1f - f * f);
                pose.Stretch = 1f + 0.12f * f;
                pose.LegFL = pose.LegFR = -24f;
                pose.LegBL = pose.LegBR = 26f;
                return;
            }
            float after = t - FallSeconds;
            pose.Lift = Bounce(after, 0f, 0.28f, 0.55f) + Bounce(after, 0.28f, 0.20f, 0.2f);
            float squash = (float)Math.Exp(-after * 9f) + 0.45f * Pulse(after - 0.28f) + 0.2f * Pulse(after - 0.48f);
            pose.Stretch = 1f - 0.30f * squash;
        }

        private static float Bounce(float t, float start, float length, float height)
        {
            float h = (t - start) / length;
            return h <= 0f || h >= 1f ? 0f : height * 4f * h * (1f - h);
        }

        private static float Pulse(float t) => t < 0f ? Math.Max(0f, 1f + t * 25f) : (float)Math.Exp(-t * 12f);

        public V3 EulerFor(CatPart part)
        {
            switch (part)
            {
                case CatPart.Head: return new V3(HeadPitch, HeadYaw, HeadRoll);
                // 앉으면 몸 앞쪽이 들리고, 뒷다리는 앞으로 접힌다.
                case CatPart.Body: return new V3(-SitTilt * Sit, 0f, 0f);
                case CatPart.LegFL: return new V3(LegFL, 0f, 0f);
                case CatPart.LegFR: return new V3(LegFR, 0f, 0f);
                case CatPart.LegBL: return new V3(LegBL - 82f * Sit, 0f, 0f);
                case CatPart.LegBR: return new V3(LegBR - 82f * Sit, 0f, 0f);
                case CatPart.Tail: return new V3(TailPitch - 6f * Sit, 0f, 0f);
                case CatPart.TailTip: return new V3(0f, 0f, TipRoll);
                case CatPart.EarL:
                case CatPart.EarR: return new V3(EarPitch, 0f, 0f);
                default: return new V3(0f, 0f, 0f);
            }
        }

        /// <summary>앉을 때 관절이 옮겨 가는 거리. 기울어진 몸통을 따라간다.</summary>
        public V3 OffsetFor(CatPart part)
        {
            switch (part)
            {
                case CatPart.Head:
                case CatPart.Collar:
                case CatPart.Charm:
                case CatPart.ScarfTip: return new V3(0f, -0.02f, -0.13f) * Sit;
                case CatPart.Body: return new V3(0f, -0.08f, 0f) * Sit;
                case CatPart.LegFL:
                case CatPart.LegFR: return new V3(0f, 0f, -0.06f) * Sit;
                case CatPart.LegBL:
                case CatPart.LegBR: return new V3(0f, -0.21f, 0.02f) * Sit;
                case CatPart.Tail: return new V3(0f, -0.27f, -0.02f) * Sit;
                default: return new V3(0f, 0f, 0f);
            }
        }

        /// <summary>늘어난 만큼 옆이 줄어들게 해서 부피가 비슷해 보이게 한다.</summary>
        public V3 RigScale
        {
            get
            {
                float side = 1f / (float)Math.Sqrt(Stretch);
                return new V3(side, Stretch, side);
            }
        }

        private static float Sin(float turns) => (float)Math.Sin(turns * Tau);
        private static float Mix(float a, float b, float t) => a + (b - a) * t;

        private static float Smooth(float v)
        {
            float t = v < 0f ? 0f : v > 1f ? 1f : v;
            return t * t * (3f - 2f * t);
        }
    }
}
