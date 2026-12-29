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
        public float TailPitch, TailRoll;

        public const float ReactSeconds = 1.3f;
        public const float ArriveSeconds = 1.4f;
        private const float FallSeconds = 0.55f, FallHeight = 7f;
        private const float Tau = (float)(Math.PI * 2);

        /// <param name="phase">다리 주기. 1이 한 바퀴.</param>
        /// <param name="walk">0이면 서 있고 1이면 걷는다. 사이 값으로 부드럽게 이어진다.</param>
        /// <param name="time">숨쉬기·꼬리 흔들기에 쓰는 시간(초).</param>
        /// <param name="react">터치한 뒤 지난 시간(초). 음수면 반응 중이 아니다.</param>
        public static CatPose Evaluate(float phase, float walk, float time, float react)
        {
            float s = Sin(phase), swing = 34f * walk;
            float breath = Sin(time * 0.45f);
            var pose = new CatPose
            {
                // 뚱땅뚱땅: 한 걸음마다 통 튀고, 좌우로 번갈아 기운다.
                Lift = 0.055f * walk * Math.Abs(s),
                Roll = 5.5f * walk * s,
                Stretch = 1f + 0.035f * walk * (Math.Abs(s) * 2f - 1f) + 0.012f * (1f - walk) * breath,
                // 대각선 다리가 같이 움직인다.
                LegFL = swing * s,
                LegBR = swing * s,
                LegFR = -swing * s,
                LegBL = -swing * s,
                HeadPitch = 3f * walk * Sin(phase * 2f) + 2f * (1f - walk) * breath,
                HeadYaw = 14f * (1f - walk) * Sin(time * 0.11f),
                HeadRoll = -3.5f * walk * s,
                TailPitch = -28f + 6f * walk * Sin(phase * 2f),
                TailRoll = 16f * Sin(time * (0.35f + 0.5f * walk)),
            };
            if (react >= 0f && react < ReactSeconds) ApplyReact(ref pose, react / ReactSeconds);
            return pose;
        }

        /// <summary>터치 반응: 움찔 → 두 번 폴짝 → 고개 갸웃. 꼬리는 내내 빠르게 흔든다.</summary>
        private static void ApplyReact(ref CatPose pose, float t)
        {
            float fade = (float)Math.Sin(Math.PI * Math.Min(1f, t * 1.02f));
            pose.TailRoll += 30f * fade * Sin(t * 5f);
            pose.HeadPitch -= 12f * fade;

            if (t < 0.12f)
            {
                pose.Stretch -= 0.20f * (t / 0.12f);
            }
            else if (t < 0.72f)
            {
                float hop = (t - 0.12f) / 0.30f;
                bool second = hop >= 1f;
                float h = hop - (second ? 1f : 0f), arc = 4f * h * (1f - h);
                pose.Lift += (second ? 0.22f : 0.36f) * arc;
                pose.Stretch += -0.20f + 0.32f * arc;
                pose.LegFL -= 30f * arc; pose.LegFR -= 30f * arc;
                pose.LegBL += 30f * arc; pose.LegBR += 30f * arc;
            }
            else
            {
                float rest = (t - 0.72f) / 0.28f;
                pose.Stretch -= 0.20f * (1f - rest) * (1f - rest);
                pose.HeadRoll += 16f * (float)Math.Sin(Math.PI * rest);
            }
        }

        /// <summary>공원으로 떨어진다. 바닥에 닿으면 납작해졌다가 출렁이며 돌아온다.</summary>
        public void FallIn(float time)
        {
            if (time < FallSeconds)
            {
                float t = time / FallSeconds;
                Lift = FallHeight * (1f - t * t);
                Stretch = 1f + 0.18f * t;
                LegFL = LegFR = -35f;
                LegBL = LegBR = 35f;
                return;
            }
            float after = time - FallSeconds, settle = (float)Math.Exp(-after * 6f);
            Stretch = 1f - 0.38f * settle * (float)Math.Cos(after * 17f);
        }

        public V3 EulerFor(CatPart part)
        {
            switch (part)
            {
                case CatPart.Head: return new V3(HeadPitch, HeadYaw, HeadRoll);
                case CatPart.LegFL: return new V3(LegFL, 0, 0);
                case CatPart.LegFR: return new V3(LegFR, 0, 0);
                case CatPart.LegBL: return new V3(LegBL, 0, 0);
                case CatPart.LegBR: return new V3(LegBR, 0, 0);
                case CatPart.Tail: return new V3(TailPitch, 0, TailRoll);
                default: return new V3(0, 0, 0);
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
    }
}
