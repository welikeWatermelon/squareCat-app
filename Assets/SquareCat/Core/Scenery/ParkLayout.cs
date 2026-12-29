using System;
using System.Collections.Generic;

namespace SquareCat.Core
{
    /// <summary>
    /// 공원 배치표. 숫자는 디자인팀 기준(claude/design/park-topview-spec.md) 4번과 7번이다.
    /// 소품을 옮기거나 더하려면 여기만 고친다. 모양과 색은 PropShapes에 있다.
    /// </summary>
    public static class ParkLayout
    {
        public const float CatScale = 1.12f;
        public static readonly ParkArea WalkArea = new ParkArea(-3f, 3f, -3.5f, 9.5f);

        /// <summary>새 네모냥이가 떨어지는 자리.</summary>
        public const float ArrivalX = -0.6f, ArrivalZ = -0.2f;

        // 나무 잎 색: 0 가, 1 나, 2 다, 3 꽃나무, 4 다(열매). 덤불과 꽃 색: 0 없음, 1 흰, 2 노랑, 3 분홍.
        private const int LeafA = 0, LeafB = 1, LeafC = 2, Blossom = 3, Fruit = 4;
        private const int White = 1, Yellow = 2, Pink = 3;

        public static IEnumerable<Prop> Props
        {
            get
            {
                yield return new Prop(PropKind.Ground, 0f, 4f);
                foreach (var prop in Fixed) yield return prop;
                for (int i = 0; i < StoneCount; i++) yield return SteppingStone(i);
                foreach (var (x, z, color) in Flowers) yield return new Prop(PropKind.Flower, x, z, 1f, x * 40f, color);
                foreach (var (x, z) in Tufts) yield return new Prop(PropKind.GrassTuft, x, z, 1f, x * 50f + z * 20f);
            }
        }

        /// <summary>고양이가 피해 가는 자리.</summary>
        public static readonly Obstacle[] Obstacles =
        {
            new Obstacle(1.2f, 6.9f, 1.45f), new Obstacle(2.9f, 6.7f, 1.45f),                               // 연못
            new Obstacle(-2.1f, 8.6f, 1.3f),                                                               // 집
            new Obstacle(-3.1f, 3.5f, 0.5f), new Obstacle(-2.3f, 3.4f, 0.5f), new Obstacle(-1.5f, 3.3f, 0.5f), // 벤치
            new Obstacle(4.3f, -0.6f, 0.5f), new Obstacle(-4f, -4f, 0.5f),                                  // 나무
            new Obstacle(3.1f, -2.4f, 0.5f), new Obstacle(-3.1f, -0.8f, 0.5f), new Obstacle(3.3f, 3.6f, 0.45f), // 덤불
            new Obstacle(-3.6f, 2f, 0.45f),
        };

        private static readonly Prop[] Fixed =
        {
            new Prop(PropKind.GrassPatch, -2.2f, -1.8f, 4f, 4f),
            new Prop(PropKind.GrassPatch, 2.4f, -4.6f, 3.4f, -6f),
            new Prop(PropKind.GrassPatch, -2.6f, 6f, 3.6f, 3f),
            new Prop(PropKind.GrassPatch, 2f, 10.8f, 4f, -3f),
            new Prop(PropKind.GrassPatch, 3f, 1.4f, 3f, 5f),
            new Prop(PropKind.GrassPatch, -0.4f, 3f, 2.8f, 7f),
            new Prop(PropKind.GrassPatch, -3f, 12.2f, 3.4f, -4f),
            new Prop(PropKind.GrassPatch, 0f, -7.6f, 3.4f, 2f),

            new Prop(PropKind.Pond, 2f, 6.8f, 1f, 6f),
            new Prop(PropKind.House, -2.1f, 8.6f, 0.9f, -6f),
            new Prop(PropKind.Bowl, -0.2f, 6.6f),
            new Prop(PropKind.Bench, -2.3f, 3.4f, 0.86f, -5f),

            new Prop(PropKind.Tree, -3.7f, 11.2f, 0.8f, -10f, LeafA),
            new Prop(PropKind.Tree, -1.3f, 12.8f, 0.9f, 8f, LeafB),
            new Prop(PropKind.Tree, 1f, 12.4f, 0.82f, -14f, Fruit),
            new Prop(PropKind.Tree, 3.4f, 10.8f, 0.86f, 10f, Blossom),
            new Prop(PropKind.Tree, -4.6f, 14.6f, 0.95f, 12f, LeafA),
            new Prop(PropKind.Tree, -3f, 15.3f, 0.95f, -20f, LeafB),
            new Prop(PropKind.Tree, -0.2f, 14.6f, 0.95f, 30f, LeafC),
            new Prop(PropKind.Tree, 2.2f, 15.3f, 0.95f, -8f, LeafA),
            new Prop(PropKind.Tree, 4.7f, 14.6f, 0.95f, 16f, LeafB),
            new Prop(PropKind.Tree, -4.2f, 4.6f, 0.72f, -20f, LeafC),
            new Prop(PropKind.Tree, 4.3f, -0.6f, 0.7f, 14f, LeafA),
            new Prop(PropKind.Tree, -4f, -4f, 0.74f, -6f, LeafB),
            new Prop(PropKind.Tree, 4.1f, -6.2f, 0.72f, -30f, LeafC),

            new Prop(PropKind.Bush, 3.1f, -2.4f, 0.8f, 0f, Yellow),
            new Prop(PropKind.Bush, -3.1f, -0.8f, 0.75f, 0f, Pink),
            new Prop(PropKind.Bush, 3.3f, 3.6f, 0.7f, 0f, White),
            new Prop(PropKind.Bush, -3.6f, 2f, 0.7f),
            new Prop(PropKind.Bush, -0.2f, 11.4f, 0.7f, 0f, White),
            new Prop(PropKind.Bush, -3f, -6.6f, 0.8f, 0f, White),
        };

        private static readonly (float X, float Z, int Color)[] Flowers =
        {
            (-1.6f, 1.4f, White), (-1.2f, 1f, Yellow), (-1.9f, 0.8f, White), (1.4f, -2.2f, Pink),
            (1.9f, -1.8f, White), (1.6f, -2.8f, Pink), (-0.2f, 5f, Yellow), (-0.6f, 4.6f, White),
            (3.6f, 5.6f, Pink), (-2.8f, 1.2f, Yellow), (3.4f, 9.2f, White), (3.8f, 8.8f, Yellow),
            (-3.6f, 6.6f, Pink), (-3.8f, 9.6f, White), (1.6f, 10f, White), (2f, 10.5f, Pink),
            (-1.4f, -4.4f, White), (-1.8f, -5f, Yellow), (2.2f, -6f, Pink), (1.7f, -6.6f, White),
            (-3f, 1.6f, Pink), (3f, 2f, Yellow),
        };

        private static readonly (float X, float Z)[] Tufts =
        {
            (-1f, 2.4f), (1.2f, 3f), (-2.8f, -2.6f), (2.8f, -0.6f), (1f, 5.4f), (-0.6f, 7.8f), (3.7f, 7.6f),
            (-0.8f, -2.8f), (2.6f, -4f), (-3.4f, 0.4f), (0f, 11f), (3f, 10.4f), (-1.6f, -7f), (1.4f, -5f),
            (-3.8f, 11.2f),
        };

        private const int StoneCount = 11;

        /// <summary>디딤돌은 살짝 구불거리는 길을 따라 놓인다.</summary>
        private static Prop SteppingStone(int index)
        {
            float z = -7.8f + index * 1.5f, x = 0.7f * (float)Math.Sin(z / 3f + 0.6f) + 0.2f;
            float along = (float)(Math.Atan(0.7f / 3f * Math.Cos(z / 3f + 0.6f)) * 180 / Math.PI);
            float wobble = (index * 37 % 15) - 7;
            return new Prop(PropKind.SteppingStone, x, z, 1f, along + wobble);
        }
    }
}
