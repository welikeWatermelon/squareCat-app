using System;
using System.Collections.Generic;

namespace SquareCat.Core
{
    /// <summary>
    /// 소품의 모양과 색. 숫자는 디자인팀 기준(claude/design/park-topview-spec.md) 5번과 6번이다.
    /// 디자인팀이 FBX를 주면 이 파일 대신 그 모델을 놓는다(DSN-9).
    /// </summary>
    public static class PropShapes
    {
        private static readonly Rgb Grass = new Rgb(0x8ED06B), LightGrass = new Rgb(0xA5DC80), Tuft = new Rgb(0xB4E48E);
        private static readonly Rgb Stone = new Rgb(0xF1E6C8), Water = new Rgb(0x79CCE4), Shine = new Rgb(0xB5E8F2);
        private static readonly Rgb LilyDark = new Rgb(0x57B56A), LilyLight = new Rgb(0x69C277);
        private static readonly Rgb Trunk = new Rgb(0x9A6A44), BlossomTrunk = new Rgb(0x8A5E44), FruitRed = new Rgb(0xFF6F59);
        private static readonly Rgb BushDark = new Rgb(0x5CB565), BushLight = new Rgb(0x6FC473), Stem = new Rgb(0x5BAF58);
        private static readonly Rgb White = new Rgb(0xFFFFFF), Yellow = new Rgb(0xFFD95A), Pink = new Rgb(0xFF9DB5);
        private static readonly Rgb BenchLeg = new Rgb(0xA9743F);
        private static readonly Rgb[] BenchSlats = { new Rgb(0xD9A566), new Rgb(0xCE9A5B), new Rgb(0xE0AE72) };
        private static readonly Rgb Wall = new Rgb(0xEBC48E), Roof = new Rgb(0xEC7459), Door = new Rgb(0x59402F);
        private static readonly Rgb BowlBlue = new Rgb(0x6BBFE6), Food = new Rgb(0xC98D4F);

        private static readonly Rgb[][] Leaves =
        {
            new[] { new Rgb(0x4FA65B), new Rgb(0x63B968), new Rgb(0x419655) },
            new[] { new Rgb(0x419655), new Rgb(0x55AD5F), new Rgb(0x4FA65B) },
            new[] { new Rgb(0x55AD5F), new Rgb(0x6BC070), new Rgb(0x4FA65B) },
            new[] { new Rgb(0xFFB3C6), new Rgb(0xFFC6D4), new Rgb(0xFF9FB7) },
        };

        public static List<PropPiece> Build(Prop prop)
        {
            switch (prop.Kind)
            {
                case PropKind.Ground: return new List<PropPiece> { Slab(0f, -0.05f, 0f, 40f, 40f, 0.1f, 0f, Grass) };
                case PropKind.GrassPatch: return GrassPatch(prop);
                case PropKind.SteppingStone: return new List<PropPiece> { Slab(0f, 0.05f, 0f, 1f, 1f, 0.1f, 0.3f, Stone) };
                case PropKind.Pond: return Pond();
                case PropKind.House: return House();
                case PropKind.Bowl: return Bowl();
                case PropKind.Bench: return Bench();
                case PropKind.Tree: return Tree(prop.Variant);
                case PropKind.Bush: return Bush(prop.Variant);
                case PropKind.Flower: return Flower(prop);
                default: return GrassTuft();
            }
        }

        private static List<PropPiece> GrassPatch(Prop prop)
        {
            // 겹치는 조각의 높이가 같으면 깜빡여서 자리마다 조금씩 다르게 한다. 크기는 배율로 정한다.
            float height = 0.008f + Math.Abs(prop.X * 7f + prop.Z) % 9f * 0.001f;
            float depth = 0.8f + Math.Abs(prop.X + prop.Z * 3f) % 4f * 0.075f;
            return new List<PropPiece> { Slab(0f, height / 2f, 0f, 1f, depth, height, 0.28f, LightGrass) };
        }

        private static List<PropPiece> Pond()
        {
            var water = Slab(0f, 0.045f, 0f, 3.3f, 2.5f, 0.09f, 0.76f, Water);
            water.Surface = SurfaceKind.Water;
            return new List<PropPiece>
            {
                Slab(0f, 0.035f, 0f, 4f, 3.2f, 0.07f, 1.05f, Stone),
                water,
                Slab(-0.75f, 0.095f, 0.55f, 0.72f, 0.5f, 0.02f, 0.18f, Shine),
                Slab(0.05f, 0.095f, 0.75f, 0.4f, 0.32f, 0.02f, 0.12f, Shine),
                Slab(-0.95f, 0.105f, -0.65f, 0.56f, 0.56f, 0.04f, 0.18f, LilyLight),
                Slab(1.1f, 0.105f, 0.35f, 0.52f, 0.52f, 0.04f, 0.17f, LilyLight),
                Slab(0.7f, 0.105f, -0.5f, 0.65f, 0.65f, 0.04f, 0.2f, LilyDark),
                Box(0.72f, 0.22f, -0.46f, 0.24f, 0.2f, 0.24f, 0.06f, Pink),
            };
        }

        private static List<PropPiece> House()
        {
            var window = Box(0.72f, 1.15f, -1.16f, 0.5f, 0.5f, 0.08f, 0.03f, White);
            window.Surface = SurfaceKind.Window;
            return new List<PropPiece>
            {
                Box(0f, 0.9f, 0f, 2.7f, 1.8f, 2.3f, 0.16f, Wall),
                Box(0f, 1.98f, 0f, 3.2f, 0.46f, 2.8f, 0.2f, Roof),
                Box(0f, 2.36f, 0f, 2.1f, 0.42f, 2.8f, 0.2f, Roof),
                Box(-0.3f, 0.575f, -1.14f, 1.1f, 1.15f, 0.1f, 0.03f, Door),
                window,
            };
        }

        private static List<PropPiece> Bowl() => new List<PropPiece>
        {
            Slab(0f, 0.12f, 0f, 0.78f, 0.78f, 0.16f, 0.39f, BowlBlue),
            Slab(0f, 0.195f, 0f, 0.58f, 0.58f, 0.03f, 0.29f, Food),
        };

        private static List<PropPiece> Bench()
        {
            var pieces = new List<PropPiece>();
            for (int i = 0; i < 3; i++)
                pieces.Add(Box(0f, 0.86f, -0.38f + i * 0.37f, 3f, 0.14f, 0.33f, 0.05f, BenchSlats[i]));
            for (int i = 0; i < 2; i++)
                pieces.Add(Box(0f, 1.22f + i * 0.42f, 0.66f + i * 0.08f, 3f, 0.34f, 0.15f, 0.05f, BenchSlats[i]));
            foreach (float x in new[] { -1.25f, 1.25f })
            {
                pieces.Add(Box(x, 0.4f, -0.36f, 0.24f, 0.8f, 0.24f, 0.05f, BenchLeg));
                pieces.Add(Box(x, 0.9f, 0.56f, 0.24f, 1.8f, 0.24f, 0.05f, BenchLeg));
            }
            return pieces;
        }

        private static List<PropPiece> Tree(int variant)
        {
            const int blossom = 3, fruit = 4;
            var leaves = Leaves[variant == fruit ? 2 : variant];
            var pieces = new List<PropPiece>
            {
                Box(0f, 1.1f, 0f, 0.55f, 2.2f, 0.55f, 0.12f, variant == blossom ? BlossomTrunk : Trunk),
                Box(0f, 3.2f, 0f, 3f, 2.6f, 3f, 0.8f, leaves[0]),
                Box(0.5f, 5.1f, -0.3f, 2.1f, 1.8f, 2.1f, 0.56f, leaves[1]),
                Box(-1.2f, 4.1f, 0.6f, 1.6f, 1.4f, 1.6f, 0.43f, leaves[2]),
            };
            if (variant < blossom) return pieces;

            var color = variant == blossom ? White : FruitRed;
            var spots = new[]
            {
                new V3(-0.9f, 3.9f, -1.35f), new V3(0.2f, 3.3f, -1.5f), new V3(1.1f, 2.7f, -1.42f), new V3(-0.6f, 2.5f, -1.45f),
                new V3(-0.1f, 5.6f, -1.2f), new V3(1.1f, 5.2f, -1.3f), new V3(-1.5f, 3.2f, -0.5f), new V3(0.6f, 6.0f, -0.5f),
            };
            foreach (var spot in spots) pieces.Add(Box(spot.X, spot.Y, spot.Z, 0.34f, 0.34f, 0.34f, 0.09f, color));
            return pieces;
        }

        private static List<PropPiece> Bush(int flower)
        {
            var pieces = new List<PropPiece>
            {
                Box(0f, 0.5f, 0f, 1.7f, 1f, 1.4f, 0.32f, BushDark),
                Box(0.45f, 1.05f, 0.25f, 1.1f, 0.9f, 1.1f, 0.28f, BushLight),
            };
            if (flower == 0) return pieces;
            var spots = new[]
            {
                new V3(-0.6f, 0.95f, 0.3f), new V3(-0.35f, 0.75f, -0.62f), new V3(0.35f, 0.45f, -0.7f),
                new V3(0.75f, 1.45f, 0.1f), new V3(0.85f, 0.95f, -0.3f),
            };
            foreach (var spot in spots) pieces.Add(Box(spot.X, spot.Y, spot.Z, 0.28f, 0.24f, 0.28f, 0.07f, Petal(flower)));
            return pieces;
        }

        private static List<PropPiece> Flower(Prop prop)
        {
            float stem = 0.44f + Math.Abs(prop.X * 5f + prop.Z * 3f) % 4f * 0.04f;
            var center = prop.Variant == 2 ? White : Yellow;
            return new List<PropPiece>
            {
                Box(0f, stem / 2f, 0f, 0.09f, stem, 0.09f, 0.03f, Stem),
                Box(0f, stem + 0.08f, 0f, 0.38f, 0.22f, 0.38f, 0.09f, Petal(prop.Variant)),
                Box(0f, stem + 0.21f, 0f, 0.16f, 0.12f, 0.16f, 0.04f, center),
            };
        }

        private static List<PropPiece> GrassTuft() => new List<PropPiece>
        {
            Box(-0.15f, 0.15f, 0.08f, 0.2f, 0.3f, 0.2f, 0.06f, Tuft),
            Box(0.17f, 0.19f, 0.1f, 0.2f, 0.38f, 0.2f, 0.06f, Tuft),
            Box(0.02f, 0.13f, -0.17f, 0.2f, 0.26f, 0.2f, 0.06f, Tuft),
        };

        private static Rgb Petal(int color) => color == 1 ? White : color == 2 ? Yellow : Pink;

        private static PropPiece Box(
            float x, float y, float z, float width, float height, float depth, float radius, Rgb color) =>
            new PropPiece { Center = new V3(x, y, z), Size = new V3(width, height, depth), Radius = radius, Color = color };

        private static PropPiece Slab(
            float x, float y, float z, float width, float depth, float height, float radius, Rgb color)
        {
            var piece = Box(x, y, z, width, height, depth, radius, color);
            piece.IsSlab = true;
            return piece;
        }
    }
}
