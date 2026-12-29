using System;
using System.Collections.Generic;

namespace SquareCat.Core
{
    /// <summary>
    /// 임시 네모냥이 몸. 디자인팀 기준서(DSN-1)가 나오면 이 숫자들과 메시만 바꾼다.
    /// 머리는 체형과 상관없이 같고, 몸통·다리·꼬리만 달라진다.
    /// </summary>
    public sealed class CatBody
    {
        private const float HeadWidthNormal = 0.66f, HeadHeight = 0.56f;

        /// <summary>머리 앞면의 세로/가로 비율.</summary>
        public const float HeadFrontRatio = HeadHeight / HeadWidthNormal;

        public BodyType Type { get; private set; }
        public IReadOnlyList<PartSpec> Parts { get; private set; }
        public float WalkSpeed { get; private set; }
        /// <summary>발이 미끄러져 보이지 않게, 다리 한 바퀴에 나아가는 거리.</summary>
        public float StrideLength { get; private set; }
        /// <summary>서로 겹치지 않게 밀어낼 때 쓰는 반지름. 앞으로 나온 머리까지 고려해 몸통보다 넉넉하다.</summary>
        public float Radius { get; private set; }
        /// <summary>터치 판정 상자.</summary>
        public V3 HitSize { get; private set; }
        public V3 HitCenter { get; private set; }

        public static CatBody Create(BodyType type, CatLook look)
        {
            switch (type)
            {
                case BodyType.Chubby: return Build(type, look, new V3(0.74f, 0.56f, 0.80f), 0.15f, 0.19f, 0.45f);
                case BodyType.Slim: return Build(type, look, new V3(0.36f, 0.32f, 0.70f), 0.29f, 0.12f, 0.80f);
                default: return Build(type, look, new V3(0.52f, 0.42f, 0.72f), 0.21f, 0.16f, 0.62f);
            }
        }

        private static CatBody Build(BodyType type, CatLook look, V3 body, float legHeight, float legWidth, float speed)
        {
            const float overlap = 0.03f; // 상자 사이에 틈이 보이지 않게 살짝 겹친다.
            float headWidth = look.Head == HeadWidth.Narrow ? 0.60f : look.Head == HeadWidth.Wide ? 0.74f : HeadWidthNormal;
            var head = new V3(headWidth, HeadHeight, 0.54f);
            var bodyCenter = new V3(0f, legHeight + body.Y / 2f, 0f);
            float bodyTop = legHeight + body.Y;
            var headPivot = new V3(0f, bodyTop - 0.10f, body.Z / 2f - 0.02f);
            float legX = body.X / 2f - legWidth / 2f - 0.01f;
            float legZ = body.Z / 2f - legWidth / 2f - 0.05f;
            float legLen = legHeight + overlap;

            PartSpec Leg(CatPart part, float x, float z) => new PartSpec
            {
                Part = part,
                Pivot = new V3(x, legLen, z),
                Center = new V3(0f, -legLen / 2f, 0f),
                Size = new V3(legWidth, legLen, legWidth),
                Radius = 0.035f,
            };

            // 고양이는 +Z를 보므로 고양이 자신의 왼쪽이 -X다.
            PartSpec Ear(CatPart part, float side)
            {
                bool folded = look.Ears == EarStyle.Folded;
                bool tipped = look.Ears == (side < 0f ? EarStyle.TippedLeft : EarStyle.TippedRight);
                float height = folded ? 0.13f : tipped ? 0.14f : 0.20f;
                return new PartSpec
                {
                    Part = part,
                    Parent = CatPart.Head,
                    Pivot = new V3(side * (head.X / 2f - 0.13f), 0.24f + head.Y / 2f - overlap, folded ? 0.10f : -0.02f),
                    Center = new V3(0f, height / 2f - 0.01f, 0f),
                    Size = new V3(0.22f, height, 0.12f),
                    Radius = 0.03f,
                    // 끝이 잘린 귀는 뾰족해지기 전에 평평하게 끝난다.
                    TopScale = folded ? 0.45f : tipped ? 0.58f : 0.22f,
                    Tilt = new V3(folded ? 58f : 0f, 0f, side * -8f),
                };
            }

            PartSpec Worn(CatPart part, V3 center, V3 size, float radius, float topScale = 1f) => new PartSpec
            {
                Part = part,
                Parent = CatPart.Head,
                Pivot = new V3(0f, 0f, 0f),
                Center = center,
                Size = size,
                Radius = radius,
                TopScale = topScale,
                Painted = false,
            };

            float tailWidth = type == BodyType.Slim ? 0.10f : 0.13f;
            var parts = new List<PartSpec>
            {
                new PartSpec
                {
                    Part = CatPart.Head, Pivot = headPivot, Center = new V3(0f, 0.24f, 0.12f),
                    Size = head, Radius = 0.11f,
                },
                new PartSpec
                {
                    Part = CatPart.Body, Pivot = bodyCenter, Center = new V3(0f, 0f, 0f),
                    Size = body, Radius = type == BodyType.Slim ? 0.08f : 0.12f,
                },
                Leg(CatPart.LegFL, -legX, legZ),
                Leg(CatPart.LegFR, legX, legZ),
                Leg(CatPart.LegBL, -legX, -legZ),
                Leg(CatPart.LegBR, legX, -legZ),
                new PartSpec
                {
                    Part = CatPart.Tail, Pivot = new V3(0f, bodyTop - 0.10f, -body.Z / 2f + 0.04f),
                    Center = new V3(0f, 0.22f, 0f), Size = new V3(tailWidth, 0.48f, tailWidth), Radius = 0.045f,
                },
                Ear(CatPart.EarL, -1f),
                Ear(CatPart.EarR, 1f),
            };

            switch (look.Accessory)
            {
                case Accessory.Collar:
                case Accessory.CollarBell:
                case Accessory.NameTag:
                    parts.Add(Worn(CatPart.Collar, new V3(0f, -0.055f, 0.10f), new V3(0.50f, 0.09f, 0.42f), 0.04f));
                    if (look.Accessory == Accessory.CollarBell)
                        parts.Add(Worn(CatPart.Charm, new V3(0f, -0.085f, 0.33f), new V3(0.11f, 0.11f, 0.11f), 0.05f));
                    if (look.Accessory == Accessory.NameTag)
                        parts.Add(Worn(CatPart.Charm, new V3(0f, -0.13f, 0.325f), new V3(0.12f, 0.14f, 0.03f), 0.015f));
                    break;
                case Accessory.Scarf:
                    parts.Add(Worn(CatPart.Collar, new V3(0f, -0.07f, 0.11f), new V3(0.56f, 0.13f, 0.48f), 0.06f));
                    parts.Add(Worn(CatPart.ScarfTip, new V3(0f, -0.19f, 0.36f), new V3(0.10f, 0.20f, 0.02f), 0.01f, 3.6f));
                    break;
            }

            float height = bodyTop - 0.10f + 0.24f + head.Y / 2f + 0.17f;
            float length = body.Z + 0.40f;
            float width = Math.Max(body.X, head.X);
            return new CatBody
            {
                Type = type,
                Parts = parts,
                WalkSpeed = speed,
                StrideLength = legHeight * 2.2f + 0.12f,
                Radius = Math.Max(width, body.Z) / 2f + 0.25f,
                HitSize = new V3(width + 0.12f, height + 0.08f, length + 0.08f),
                HitCenter = new V3(0f, height / 2f, 0.12f),
            };
        }
    }
}
