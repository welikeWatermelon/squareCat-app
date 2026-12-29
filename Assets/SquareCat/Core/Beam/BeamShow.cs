using System;
using System.Collections.Generic;

namespace SquareCat.Core
{
    /// <summary>
    /// 네모네모빔 연출의 시간표와 움직임. 화면은 매 프레임 이 값을 옮겨 그리기만 한다.
    /// 무대는 사진이 가운데(PhotoCenter)에 서 있고 카메라가 -Z에서 +Z를 본다.
    /// </summary>
    public sealed class BeamShow
    {
        public const int GridSize = 22, RingCount = 9;
        public const float PhotoSize = 2.2f, CellSize = PhotoSize / GridSize;
        public static readonly V3 PhotoCenter = new V3(0f, 0.55f, 0f);
        public static readonly V3 CatPosition = new V3(0f, -0.35f, -1.1f);

        private const float ShortestCharge = 1.2f;
        private const float CellAlpha = 0.3f;
        private static readonly V3 Muzzle = new V3(0f, -1.75f, -2.4f);
        private static readonly V3 Lump = CatPosition + new V3(0f, 0.75f, 0f);

        private readonly BeamCell[] _cells;
        private readonly V3[] _noise;
        private float _total;

        public BeamShow(IReadOnlyList<BeamCell> cells, int seed)
        {
            var random = new Random(seed);
            float Noise() => (float)random.NextDouble() * 2f - 1f;
            _cells = new BeamCell[cells.Count];
            _noise = new V3[cells.Count];
            for (int i = 0; i < cells.Count; i++)
            {
                _cells[i] = cells[i];
                _noise[i] = new V3(Noise(), Noise(), Noise());
            }
        }

        public BeamStage Stage { get; private set; }
        public float StageTime { get; private set; }

        /// <summary>서버가 얼굴을 다 그렸으면 true로 바꾼다. 그 뒤에 빔을 쏜다.</summary>
        public bool IsReady { get; set; }

        /// <summary>지금 순서가 얼마나 지났는지, 0~1.</summary>
        public float Progress => Math.Min(1f, StageTime / Duration(Stage));

        public IReadOnlyList<BeamCell> Cells => _cells;

        /// <param name="alpha">한 변이 GridSize보다 큰 누끼.</param>
        /// <param name="colorAt">누끼에서 그 자리의 색.</param>
        public static List<BeamCell> FindCells(PixelGrid<byte> alpha, Func<int, int, Rgb> colorAt)
        {
            var cells = new List<BeamCell>();
            for (int row = 0; row < GridSize; row++)
                for (int column = 0; column < GridSize; column++)
                    if (TryAverage(alpha, colorAt, column, row, out var color))
                        cells.Add(new BeamCell((column + 0.5f) / GridSize, (row + 0.5f) / GridSize, color));
            return cells;
        }

        public void Tick(float deltaTime)
        {
            float dt = Math.Min(Math.Max(deltaTime, 0f), 0.1f);
            _total += dt;
            StageTime += dt;
            if (Stage == BeamStage.Done) return;
            if (Stage == BeamStage.Charge && !IsReady) return;
            if (StageTime < Duration(Stage)) return;
            StageTime = 0f;
            Stage++;
        }

        /// <summary>기다리는 동안은 아래에서 맴돌며 모이고, 쏘면 사진으로 날아가며 커진다.</summary>
        public BeamPiece Ring(int index)
        {
            float offset = (float)index / RingCount;
            if (Stage == BeamStage.Charge)
            {
                float t = Fraction(_total * 0.55f + offset);
                return new BeamPiece(Muzzle, 1.5f * (1f - t) * Smooth(t * 4f), 90f * t + 40f * _total);
            }
            if (Stage != BeamStage.Fire && Stage != BeamStage.Extrude) return default;

            float time = StageTime + (Stage == BeamStage.Extrude ? Duration(BeamStage.Fire) : 0f);
            float flight = time / 0.45f - offset * 1.3f;
            if (flight <= 0f || flight >= 1f) return default;
            return new BeamPiece(Mix(Muzzle, PhotoCenter + new V3(0f, 0f, -0.1f), flight), 0.2f + 2.6f * flight, 0f);
        }

        public BeamPiece Cell(int index)
        {
            var noise = _noise[index];
            var home = new V3(
                PhotoCenter.X + (_cells[index].U - 0.5f) * PhotoSize,
                PhotoCenter.Y + (_cells[index].V - 0.5f) * PhotoSize,
                0f);
            float near = (home - PhotoCenter).Length / PhotoSize; // 가운데 조각부터 움직인다.
            var popped = home + new V3(noise.X * 0.12f, noise.Y * 0.12f, -0.75f - noise.Z * 0.35f);

            switch (Stage)
            {
                case BeamStage.Extrude:
                    {
                        float t = Smooth(Progress * 1.7f - near);
                        return new BeamPiece(Mix(home, popped, t), CellSize * (1f - 0.1f * t), 40f * noise.X * t);
                    }
                case BeamStage.Gather:
                    {
                        float t = Smooth(Progress * 1.35f - near * 0.5f);
                        var target = Lump + new V3(noise.X * 0.42f, noise.Y * 0.5f, noise.Z * 0.4f);
                        var straight = Mix(popped, target, t);
                        var swirl = Spin(straight - Lump, 300f * t);
                        return new BeamPiece(Lump + swirl, CellSize * (0.9f + 0.5f * t), 40f * noise.X + 360f * t);
                    }
                case BeamStage.Reveal:
                    {
                        float t = Smooth(Progress * 2.2f);
                        var target = Lump + Spin(new V3(noise.X * 0.42f, noise.Y * 0.5f, noise.Z * 0.4f), 300f);
                        return new BeamPiece(
                        target + noise * (1.8f * t), CellSize * 1.4f * (1f - t), 40f * noise.X + 200f * t);
                    }
                default:
                    return default;
            }
        }

        /// <summary>네모냥이의 크기 배율. 한 번 커졌다가 제 크기로 돌아온다.</summary>
        public float CatScale
        {
            get
            {
                if (Stage < BeamStage.Reveal || Stage == BeamStage.Done) return 0f;
                if (Stage > BeamStage.Reveal) return 1f;
                float t = Clamp01(Progress * 1.25f - 0.1f) - 1f;
                return Math.Max(0f, 1f + 2.7f * t * t * t + 1.7f * t * t);
            }
        }

        /// <summary>한 바퀴 돌면서 나타나 카메라를 본다(도).</summary>
        public float CatTurn => Stage == BeamStage.Reveal ? 180f + 360f * (1f - Smooth(Progress)) : 180f;

        public float CatLift => Stage == BeamStage.Leave ? 7f * Progress * Progress : 0f;

        /// <summary>사진의 크기 배율. 빔을 맞으면 움찔하고, 조각이 모이면 사라진다.</summary>
        public float PhotoScale
        {
            get
            {
                switch (Stage)
                {
                    case BeamStage.Charge: return 1f + 0.012f * (float)Math.Sin(_total * 5f);
                    case BeamStage.Fire: return 1f - 0.06f * Smooth(Progress * 2f - 1f);
                    case BeamStage.Extrude: return 0.94f + 0.06f * Smooth(Progress);
                    case BeamStage.Gather: return 1f - Smooth(Progress * 1.4f);
                    default: return 0f;
                }
            }
        }

        /// <summary>화면을 하얗게 덮는 정도. 눈이 부시지 않게 짧고 약하게 한다.</summary>
        public float Flash => Stage == BeamStage.Reveal ? 0.7f * Math.Max(0f, 1f - Progress * 3f) : 0f;

        /// <summary>사진에서 고양이가 빠져나갔는지. 그때부터 빈 자리가 보인다.</summary>
        public bool HasLeftPhoto => Stage >= BeamStage.Extrude;

        private static float Duration(BeamStage stage)
        {
            switch (stage)
            {
                case BeamStage.Charge: return ShortestCharge;
                case BeamStage.Fire: return 0.6f;
                case BeamStage.Extrude: return 0.7f;
                case BeamStage.Gather: return 0.8f;
                case BeamStage.Reveal: return 0.8f;
                case BeamStage.Hold: return 1.4f;
                case BeamStage.Leave: return 0.6f;
                default: return 1f;
            }
        }

        private static bool TryAverage(
            PixelGrid<byte> alpha, Func<int, int, Rgb> colorAt, int column, int row, out Rgb color)
        {
            int left = column * alpha.Width / GridSize, right = (column + 1) * alpha.Width / GridSize;
            int bottom = row * alpha.Height / GridSize, top = (row + 1) * alpha.Height / GridSize;
            float r = 0f, g = 0f, b = 0f, weight = 0f;
            for (int y = bottom; y < top; y++)
                for (int x = left; x < right; x++)
                {
                    float a = alpha[x, y] / 255f; // 투명한 자리의 색은 검정인 경우가 많아 투명도만큼만 섞는다.
                    var pixel = colorAt(x, y);
                    r += pixel.R * a;
                    g += pixel.G * a;
                    b += pixel.B * a;
                    weight += a;
                }
            color = default;
            if (weight / ((right - left) * (top - bottom)) < CellAlpha) return false;
            color = new Rgb((int)(r / weight) << 16 | (int)(g / weight) << 8 | (int)(b / weight));
            return true;
        }

        private static V3 Spin(V3 v, float degrees)
        {
            double angle = degrees * Math.PI / 180;
            float sin = (float)Math.Sin(angle), cos = (float)Math.Cos(angle);
            return new V3(v.X * cos + v.Z * sin, v.Y, v.Z * cos - v.X * sin);
        }

        private static V3 Mix(V3 a, V3 b, float t) => a + (b - a) * t;
        private static float Fraction(float v) => v - (float)Math.Floor(v);
        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;

        private static float Smooth(float v)
        {
            float t = Clamp01(v);
            return t * t * (3f - 2f * t);
        }
    }
}
