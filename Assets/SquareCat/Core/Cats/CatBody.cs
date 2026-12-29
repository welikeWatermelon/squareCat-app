using System;
using System.Collections.Generic;

namespace SquareCat.Core
{
    /// <summary>
    /// 네모냥이의 몸. 숫자는 디자인팀 기준서(claude/design/nemonyang-spec.md) 초안 0.3의 2번과 3번이다.
    /// 기준서의 단위 u는 0.1이다. 머리·귀·악세사리는 체형과 상관없이 같고 몸통·다리·꼬리만 달라진다.
    /// </summary>
    public sealed class CatBody
    {
        private const float U = 0.1f;
        private const float HeadWidthNormal = 10f * U, HeadHeight = 9f * U;

        /// <summary>정사각형 얼굴 그림에서 실제로 보이는 세로 비율. 너비를 맞추고 위아래를 5.5%씩 자른다.</summary>
        public const float HeadFrontRatio = 0.89f;

        public BodyType Type { get; private set; }
        public IReadOnlyList<PartSpec> Parts { get; private set; }

        public float WalkSpeed { get; private set; }

        /// <summary>발이 미끄러져 보이지 않게, 다리 한 바퀴에 나아가는 거리.</summary>
        public float StrideLength { get; private set; }

        /// <summary>고양이끼리 겹치지 않게 밀어낼 때 쓰는 반지름.</summary>
        public float Radius { get; private set; }

        /// <summary>소품을 피할 때 쓰는 반지름. 머리는 낮은 소품 위로 지나가도 되므로 발이 닿는 만큼만 잡는다.</summary>
        public float FootRadius { get; private set; }

        /// <summary>귀 끝까지의 높이.</summary>
        public float Height { get; private set; }

        /// <summary>터치 판정 상자.</summary>
        public V3 HitSize { get; private set; }
        public V3 HitCenter { get; private set; }

        public static CatBody Create(BodyType type, CatLook look) => new Builder(Shape.Of(type), look).Build(type);

        /// <summary>보통 체형을 1로 했을 때의 배율.</summary>
        private sealed class Shape
        {
            public V3 Body = new V3(1f, 1f, 1f), Leg = new V3(1f, 1f, 1f);
            public float TailWidth = 1f, TailLength = 1f;
            public float LegX = 2.4f * U, CollarWidth = 7.6f * U;
            public float Speed = 1.05f, Stride = 0.63f;

            public static Shape Of(BodyType type)
            {
                switch (type)
                {
                    case BodyType.Chubby:
                        return new Shape
                        {
                            Body = new V3(1.32f, 1.18f, 1.10f),
                            Leg = new V3(1.18f, 0.82f, 1.18f),
                            TailWidth = 1.20f,
                            TailLength = 0.88f,
                            LegX = 2.98f * U,
                            CollarWidth = 8.4f * U,
                            Speed = 0.76f,
                            Stride = 0.52f,
                        };
                    case BodyType.Slim:
                        return new Shape
                        {
                            Body = new V3(0.76f, 0.82f, 1f),
                            Leg = new V3(0.76f, 1.22f, 0.76f),
                            TailWidth = 0.75f,
                            TailLength = 1.10f,
                            LegX = 1.86f * U,
                            CollarWidth = 6.6f * U,
                            Speed = 1.37f,
                            Stride = 0.77f,
                        };
                    default:
                        return new Shape();
                }
            }
        }

        private sealed class Builder
        {
            private readonly Shape _shape;
            private readonly CatLook _look;
            private readonly float _bodyBottom, _bodyTop, _headZ, _headWidth;
            private readonly List<PartSpec> _parts = new List<PartSpec>();

            public Builder(Shape shape, CatLook look)
            {
                _shape = shape;
                _look = look;
                _bodyBottom = 2.8f * U * shape.Leg.Y;
                _bodyTop = _bodyBottom + 6.6f * U * shape.Body.Y;
                _headZ = (5.5f * shape.Body.Z - 2.9f) * U;
                _headWidth = look.Head == HeadWidth.Narrow ? 0.90f : look.Head == HeadWidth.Wide ? 1.12f : 1f;
            }

            public CatBody Build(BodyType type)
            {
                AddHead();
                AddBody();
                AddLeg(CatPart.LegFL, -1f, 3.8f * U);
                AddLeg(CatPart.LegFR, 1f, 3.8f * U);
                AddLeg(CatPart.LegBL, -1f, -3.7f * U);
                AddLeg(CatPart.LegBR, 1f, -3.7f * U);
                AddTail();
                AddEar(CatPart.EarL, -1f, _look.Ears == EarStyle.TippedLeft);
                AddEar(CatPart.EarR, 1f, _look.Ears == EarStyle.TippedRight);
                AddAccessory();

                float height = _bodyTop + 12f * U, length = 11f * U * _shape.Body.Z + 4f * U;
                float width = Math.Max(8f * U * _shape.Body.X, HeadWidthNormal * _headWidth);
                return new CatBody
                {
                    Type = type,
                    Parts = _parts,
                    WalkSpeed = _shape.Speed,
                    StrideLength = _shape.Stride,
                    Radius = 0.62f + 0.06f * (_shape.Body.X - 1f),
                    FootRadius = 0.38f * Math.Max(1f, _shape.Body.X * 0.85f),
                    Height = height,
                    // 손가락으로 누르기 쉽게 조금 크게 잡는다.
                    HitSize = new V3(width + 0.2f, height + 0.1f, length + 0.2f),
                    HitCenter = new V3(0f, height / 2f, 0.1f),
                };
            }

            private void AddHead()
            {
                // 목걸이가 없으면 목에 틈이 보여서 머리를 조금 내린다.
                float drop = _look.Accessory == Accessory.None ? 0.8f * U : 0f;
                _parts.Add(new PartSpec
                {
                    Part = CatPart.Head,
                    Pivot = new V3(0f, _bodyTop + 0.3f * U - drop, _headZ),
                    Center = new V3(0f, 4.5f * U, 0.8f * U),
                    Size = new V3(HeadWidthNormal * _headWidth, HeadHeight, 9f * U),
                    Radius = 2f * U,
                });
            }

            private void AddBody() => _parts.Add(new PartSpec
            {
                Part = CatPart.Body,
                Pivot = new V3(0f, (_bodyBottom + _bodyTop) / 2f, 0f),
                Center = new V3(0f, 0f, 0f),
                Size = new V3(8f * U * _shape.Body.X, _bodyTop - _bodyBottom, 11f * U * _shape.Body.Z),
                Radius = 1.8f * U * Math.Min(1f, _shape.Body.X),
            });

            private void AddLeg(CatPart part, float side, float z)
            {
                var size = new V3(2.8f * U * _shape.Leg.X, 4.2f * U * _shape.Leg.Y, 2.8f * U * _shape.Leg.Z);
                float pivot = 3.6f * U * _shape.Leg.Y;
                _parts.Add(new PartSpec
                {
                    Part = part,
                    Pivot = new V3(side * _shape.LegX, pivot, z * _shape.Body.Z),
                    Center = new V3(0f, size.Y / 2f - pivot, 0f),
                    Size = size,
                    Radius = 0.8f * U * Math.Min(1f, _shape.Leg.X),
                });
            }

            private void AddTail()
            {
                float width = 2f * U * _shape.TailWidth, tip = 5f * U * _shape.TailLength;
                _parts.Add(new PartSpec
                {
                    Part = CatPart.Tail,
                    Pivot = new V3(0f, _bodyTop - 1.8f * U * _shape.Body.Y, -4.9f * U * _shape.Body.Z),
                    Center = new V3(0f, 0f, -1.7f * U),
                    Size = new V3(width, width, 4.4f * U),
                    Radius = 0.7f * U * _shape.TailWidth,
                    Tilt = new V3(28f, 0f, 0f),
                });
                _parts.Add(new PartSpec
                {
                    Part = CatPart.TailTip,
                    Parent = CatPart.Tail,
                    Pivot = new V3(0f, 0f, -2.9f * U),
                    Center = new V3(0f, tip / 2f - 0.8f * U, 0f),
                    Size = new V3(width, tip, width),
                    Radius = 0.7f * U * _shape.TailWidth,
                    // 첫 마디의 기울기를 되돌리고 뒤로 12도 눕힌다.
                    Tilt = new V3(-40f, 0f, 0f),
                });
            }

            // 고양이는 +Z를 보므로 고양이 자신의 왼쪽이 -X다.
            private void AddEar(CatPart part, float side, bool isTipped)
            {
                bool isFolded = _look.Ears == EarStyle.Folded;
                float height = isFolded ? 3.2f * 0.74f * U : isTipped ? 2.05f * U : 3.2f * U;
                float cut = isTipped ? 2.05f / 3.2f : 1f; // 잘린 자리에서 평평하게 끝난다.
                _parts.Add(new PartSpec
                {
                    Part = part,
                    Parent = CatPart.Head,
                    Pivot = new V3(side * 3f * U * _headWidth, (isFolded ? 8.95f : 8.7f) * U, (isFolded ? 0.9f : 0.4f) * U),
                    Center = new V3(0f, height / 2f - 0.5f * U, 0f),
                    Size = new V3((isFolded ? 4f : 3.8f) * U, height, 1.7f * U),
                    Radius = 0.6f * U,
                    TopWidth = 1f - 0.8f * cut,
                    TopDepth = 1f - 0.35f * cut,
                    Tilt = new V3(isFolded ? 66f : 0f, 0f, side * -7f),
                });
            }

            private void AddAccessory()
            {
                switch (_look.Accessory)
                {
                    case Accessory.Collar:
                    case Accessory.CollarBell:
                    case Accessory.NameTag:
                        AddWorn(CatPart.Collar, -0.05f, 0f, new V3(_shape.CollarWidth, 1.3f * U, 6.6f * U), 0.5f);
                        if (_look.Accessory == Accessory.CollarBell)
                            AddWorn(CatPart.Charm, -0.75f, 3.75f, new V3(1.7f * U, 1.7f * U, 1.7f * U), 0.72f);
                        if (_look.Accessory == Accessory.NameTag)
                            AddWorn(CatPart.Charm, -1.35f, 3.62f, new V3(2.4f * U, 2.4f * U, 0.45f * U), 0.2f);
                        break;
                    case Accessory.Scarf:
                        AddWorn(CatPart.Collar, -0.1f, 0f, new V3(_shape.CollarWidth + 0.8f * U, 1.9f * U, 7.4f * U), 0.9f);
                        AddWorn(CatPart.ScarfTip, -1.5f, 3.55f, new V3(4.6f * U, 4.6f * U, 0.8f * U), 0.38f)
                            .Tilt = new V3(-6f, 0f, 45f);
                        break;
                }
            }

            /// <summary>높이는 몸통 윗면에서, 앞뒤는 목에서 잰다(u).</summary>
            private PartSpec AddWorn(CatPart part, float up, float forward, V3 size, float radius)
            {
                var spec = new PartSpec
                {
                    Part = part,
                    Pivot = new V3(0f, _bodyTop + up * U, _headZ + forward * U),
                    Center = new V3(0f, 0f, 0f),
                    Size = size,
                    Radius = radius * U,
                    Painted = false,
                };
                _parts.Add(spec);
                return spec;
            }
        }
    }
}
