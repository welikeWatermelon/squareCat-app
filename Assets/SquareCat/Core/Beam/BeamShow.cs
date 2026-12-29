using System;
using System.Collections.Generic;

namespace SquareCat.Core
{
    /// <summary>
    /// 네모네모빔 연출의 시간표와 움직임. 화면은 매 프레임 이 값을 옮겨 그리기만 한다.
    /// 조각과 고양이의 위치는 받침 가운데가 (0,0)이고 1이 화면 100pt이다. 위가 +Y, 보는 사람 쪽이 -Z다.
    /// </summary>
    public sealed class BeamShow
    {
        public const int ShardCount = 14;

        /// <summary>누끼를 그리는 한 변(100pt 단위)과 받침 가운데에서 올라간 높이.</summary>
        public const float CutoutSize = 3f, CutoutLift = 0.16f;

        /// <summary>네모냥이가 바라보는 방향. 보는 사람의 왼쪽 앞을 본다(도).</summary>
        public const float CatTurn = 206f, CatPitch = -12f;

        private const float CellSize = CutoutSize / BeamCells.GridSize * 0.9f, FlatDepth = 0.03f;
        private const float SheetDelay = 0.2f, SheetRise = 0.35f, ShortestLook = 1.2f, CalmSeconds = 0.2f;
        private const float BuildSize = 0.80f, PaintSize = 1.06f, RevealSize = 1.12f;
        private const float JoinGap = 0.08f, JoinSeconds = 0.18f;

        private readonly BeamCell[] _cells;
        private readonly CatPart[] _targets;
        private readonly V3[] _noise;
        private readonly bool _isSmallScreen, _isCalm;
        private float _total;

        /// <param name="isSmallScreen">세로가 짧은 폰이면 true. 받침을 위로 올리고 작게 한다.</param>
        /// <param name="isCalm">폰의 '동작 줄이기'가 켜져 있으면 true. 장면마다 끝 모습만 짧게 보여 준다.</param>
        public BeamShow(IReadOnlyList<BeamCell> cells, int seed, bool isSmallScreen = false, bool isCalm = false)
        {
            _isSmallScreen = isSmallScreen;
            _isCalm = isCalm;
            var random = new Random(seed);
            float Noise() => (float)random.NextDouble() * 2f - 1f;
            _cells = new BeamCell[cells.Count];
            _targets = new CatPart[cells.Count];
            _noise = new V3[cells.Count];
            for (int i = 0; i < cells.Count; i++)
            {
                _cells[i] = cells[i];
                _noise[i] = new V3(Noise(), Noise(), Noise());
                _targets[i] = PartFor(cells[i], _noise[i]);
            }
        }

        public BeamStage Stage { get; private set; }
        public float StageTime { get; private set; }

        /// <summary>이름과 체형을 다 적었으면 true로 바꾼다.</summary>
        public bool IsNamed { get; set; }

        /// <summary>서버가 그린 얼굴이 도착해서 입힐 준비가 끝났으면 true로 바꾼다.</summary>
        public bool IsDrawn { get; set; }

        /// <summary>지금 순서가 얼마나 지났는지, 0~1.</summary>
        public float Progress => _isCalm && Stage != BeamStage.Wait ? 1f : Math.Min(1f, StageTime / Duration(Stage));

        public IReadOnlyList<BeamCell> Cells => _cells;

        /// <summary>이름을 받는 창이 올라와 있어야 하는지.</summary>
        public bool IsAsking => Stage == BeamStage.Wait && !IsNamed && StageTime >= SheetDelay;

        /// <summary>단계 표시에서 지금 하는 일. 0 사진 보냄, 1 얼굴 그리는 중, 2 칠 입히기.</summary>
        public int Step => Stage < BeamStage.Wait ? 0 : Stage == BeamStage.Wait && !IsDrawn ? 1 : 2;

        public void Tick(float deltaTime)
        {
            float dt = Math.Min(Math.Max(deltaTime, 0f), 0.1f);
            _total += dt;
            StageTime += dt;
            if (Stage == BeamStage.Hold || StageTime < Duration(Stage)) return;
            if (Stage == BeamStage.Wait && !(IsNamed && IsDrawn)) return;
            StageTime = 0f;
            Stage++;
        }

        public BeamTile Tile
        {
            get
            {
                float lift = _isSmallScreen ? -50f : 0f;
                var beam = new BeamTile(388f + lift, 1f);
                var build = new BeamTile(364f + lift, 1f);
                var wait = _isSmallScreen ? new BeamTile(94f, 0.37f) : new BeamTile(156.5f, 0.55f);
                var paint = new BeamTile(412f + lift, 1f);
                var reveal = new BeamTile(364f + lift, 0.93f);
                switch (Stage)
                {
                    case BeamStage.Build: return BeamTile.Mix(beam, build, Ease.Smooth(Progress * 3f));
                    case BeamStage.Wait:
                        float up = _isCalm ? 1f : Ease.Smooth((StageTime - SheetDelay) / SheetRise);
                        return BeamTile.Mix(build, wait, up);
                    case BeamStage.Return: return BeamTile.Mix(wait, paint, Ease.Smooth(Progress));
                    case BeamStage.Assemble:
                    case BeamStage.Coat:
                    case BeamStage.Face: return paint;
                    case BeamStage.Reveal: return BeamTile.Mix(paint, reveal, Ease.Smooth(Progress * 3f));
                    case BeamStage.Hold: return reveal;
                    default: return beam;
                }
            }
        }

        /// <summary>
        /// 발사대에서 사진으로 올라가는 조각. 위치는 0~1로, X는 좌우 흔들림(-1~1), Y는 발사대(0)에서 사진(1)까지다.
        /// </summary>
        public BeamPiece Shard(int index)
        {
            float offset = (float)index / ShardCount, wave = (float)Math.Sin(index * 2.4f);
            if (Stage == BeamStage.Charge)
            {
                // 둘레에서 발사대로 모여든다.
                float t = Ease.Smooth(Progress * 1.4f - offset * 0.4f);
                double angle = offset * Math.PI * 2;
                var around = new V3((float)Math.Cos(angle) * 1.6f, (float)Math.Sin(angle) * 0.35f, 0f);
                return new BeamPiece(around * (1f - t), t >= 1f ? 0f : 0.5f + 0.4f * (1f - t), 0f, 180f * t);
            }
            if (Stage != BeamStage.Fire && Stage != BeamStage.Flatten || _isCalm) return default;

            float time = Stage == BeamStage.Fire ? StageTime : Duration(BeamStage.Fire) + StageTime;
            float flight = time / 0.45f - offset * 1.6f;
            if (flight < 0f || flight > 1f) return default;
            return new BeamPiece(new V3(wave * (0.3f + 0.7f * flight), flight, 0f), 1f - 0.45f * flight, 0f, index * 47f);
        }

        /// <summary>아직 사진으로 남아 있는 누끼의 아래쪽 경계(0~1). 1이면 모두 조각이 됐다.</summary>
        public float FlattenLine => Stage < BeamStage.Flatten ? 0f : Stage > BeamStage.Flatten ? 1f : Progress;

        public BeamPiece Cell(int index)
        {
            var cell = _cells[index];
            var noise = _noise[index];
            var home = new V3((cell.U - 0.5f) * CutoutSize, (cell.V - 0.5f) * CutoutSize + CutoutLift, -0.5f);
            if (Stage == BeamStage.Flatten)
            {
                float t = Ease.Clamp((FlattenLine - cell.V) / 0.08f + 0.5f);
                return t <= 0f ? default : new BeamPiece(home, CellSize * Ease.Pop(t, 0.4f, 1.15f), FlatDepth, 0f);
            }
            if (Stage != BeamStage.Build) return default;

            float go = Ease.Smooth(Progress * 1.6f - 0.35f * (0.5f + 0.5f * noise.X));
            var target = PlaceOnStage(PartCenter(_targets[index]) + new V3(noise.X * 0.3f, noise.Y * 0.2f, noise.Z * 0.3f));
            var swing = new V3(noise.X * 0.5f, 0.35f * noise.Y, -0.8f) * (4f * go * (1f - go));
            float melt = Ease.Smooth((Progress - 0.6f - 0.15f * Math.Abs(noise.Y)) * 5f);
            float size = CellSize * (1f - 0.15f * go) * (1f - melt);
            return new BeamPiece(
                Ease.Mix(home, target, go) + swing, size, Ease.Mix(FlatDepth, size, Ease.Smooth(Progress * 5f)), noise.Z * 220f * go);
        }

        /// <summary>네모냥이의 크기. 1이면 몸의 1이 화면 100pt이다. 0이면 보이지 않는다.</summary>
        public float CatSize
        {
            get
            {
                switch (Stage)
                {
                    case BeamStage.Build:
                    case BeamStage.Wait: return BuildSize;
                    case BeamStage.Return: return Ease.Mix(BuildSize, 0.92f, Ease.Smooth(Progress));
                    case BeamStage.Assemble: return Ease.Mix(0.92f, PaintSize, Ease.Smooth(Progress));
                    case BeamStage.Coat:
                    case BeamStage.Face: return PaintSize;
                    case BeamStage.Reveal: return RevealSize * Ease.Pop(Progress, 0.6f, 1.1f);
                    case BeamStage.Hold: return RevealSize;
                    default: return 0f;
                }
            }
        }

        /// <summary>발이 닿는 높이.</summary>
        public float FloorY => Stage <= BeamStage.Return ? -1.3f : Stage < BeamStage.Reveal ? -1.2f : -1.05f;

        /// <summary>조립이 끝나며 눌렸다 펴지는 정도(세로 배율).</summary>
        public float CatStretch => Stage == BeamStage.Assemble && !_isCalm
            ? Ease.Pop(Ease.Clamp((Progress - 0.55f) / 0.45f), Progress < 0.55f ? 1f : 0.92f, 1.04f)
            : 1f;

        public float CatSit => Stage >= BeamStage.Reveal ? 1f : 0f;

        /// <summary>제자리에서 떨어져 떠 있는 거리. 조립할 때 다리 → 몸 → 머리 → 귀 → 꼬리 순으로 붙는다.</summary>
        public V3 PartOffset(CatPart part)
        {
            if (Stage < BeamStage.Build || Stage > BeamStage.Assemble) return default;
            int order = JoinOrder(part);
            float apart = 1f;
            if (Stage == BeamStage.Assemble && !_isCalm)
                apart = 1f - Ease.Smooth((StageTime - (order - 1) * JoinGap) / JoinSeconds);
            else if (Stage == BeamStage.Assemble) apart = 0f;

            float bob = Stage == BeamStage.Build || _isCalm ? 0f : 0.06f * (float)Math.Sin(_total * Math.PI * 2 / 2.4 + order);
            var gap = FloatingGap(part);
            return gap.Length <= 0f ? gap : (gap + new V3(0f, bob, 0f)) * apart;
        }

        /// <summary>부품의 크기 배율. 조각이 뭉치면서 커지고, 악세사리는 얼굴이 나온 다음에 붙는다.</summary>
        public float PartScale(CatPart part)
        {
            bool isWorn = part >= CatPart.Collar;
            if (Stage < BeamStage.Build) return 0f;
            if (Stage == BeamStage.Build)
                return isWorn ? 0f : Ease.Smooth((Progress - 0.40f - JoinOrder(part) * 0.05f) / 0.28f);
            if (isWorn && Stage < BeamStage.Face) return 0f;
            if (Stage != BeamStage.Face) return 1f;
            if (isWorn) return _isCalm ? 1f : StageTime < 0.2f ? 0f : Ease.Pop((StageTime - 0.2f) / 0.2f, 0.3f, 1.15f);
            return part == CatPart.Head ? Ease.Pop(Ease.Clamp(StageTime / 0.3f), 0.94f, 1.03f) : 1f;
        }

        /// <summary>칠이 올라온 높이. 고양이의 발끝이 0, 귀 끝이 1이다.</summary>
        public float CoatLine => Stage < BeamStage.Coat ? 0f : Stage > BeamStage.Coat ? 1f : Progress;

        public bool HasFace => Stage >= BeamStage.Face;

        /// <summary>화면을 하얗게 덮는 정도.</summary>
        public float Flash => Stage == BeamStage.Reveal && !_isCalm ? 0.85f * Math.Max(0f, 1f - StageTime / 0.12f) : 0f;

        /// <summary>등장할 때 네모 조각이 퍼진 정도(0~1).</summary>
        public float Burst => Stage < BeamStage.Reveal ? 0f : Stage > BeamStage.Reveal ? 1f : Ease.Smooth(Progress * 1.4f);

        /// <summary>몸을 기준으로 한 자리를 무대의 자리로 옮긴다.</summary>
        public V3 PlaceOnStage(V3 body)
        {
            var turned = TurnY(body * CatSize, CatTurn);
            var tilted = TurnX(turned, CatPitch);
            return new V3(tilted.X, tilted.Y + FloorY, tilted.Z);
        }

        private float Duration(BeamStage stage)
        {
            if (stage == BeamStage.Wait) return SheetDelay + SheetRise + ShortestLook;
            if (_isCalm) return CalmSeconds;
            switch (stage)
            {
                case BeamStage.Charge: return 0.5f;
                case BeamStage.Fire: return 0.5f;
                case BeamStage.Flatten: return 0.8f;
                case BeamStage.Build: return 1.0f;
                case BeamStage.Return: return 0.3f;
                case BeamStage.Assemble: return 0.5f;
                case BeamStage.Coat: return 0.9f;
                case BeamStage.Face: return 0.4f;
                default: return 0.6f;
            }
        }

        private static CatPart PartFor(BeamCell cell, V3 noise)
        {
            if (cell.V > 0.80f) return cell.U < 0.5f ? CatPart.EarR : CatPart.EarL;
            if (cell.V > 0.50f) return CatPart.Head;
            if (cell.U > 0.74f) return CatPart.TailTip;
            if (cell.V > 0.24f) return CatPart.Body;
            bool isFront = noise.Z > -0.2f;
            return cell.U < 0.5f
                ? isFront ? CatPart.LegFR : CatPart.LegBR
                : isFront ? CatPart.LegFL : CatPart.LegBL;
        }

        /// <summary>떠 있는 부품의 가운데. 조각이 날아갈 곳이라 대략이면 된다.</summary>
        private static V3 PartCenter(CatPart part)
        {
            switch (part)
            {
                case CatPart.EarL: return new V3(-0.3f, 3.25f, 0.3f);
                case CatPart.EarR: return new V3(0.3f, 3.25f, 0.3f);
                case CatPart.Head: return new V3(0f, 2.25f, 0.34f);
                case CatPart.TailTip: return new V3(0f, 1.75f, -1f);
                case CatPart.Body: return new V3(0f, 1.05f, 0f);
                case CatPart.LegFL: return new V3(-0.24f, 0.2f, 0.38f);
                case CatPart.LegFR: return new V3(0.24f, 0.2f, 0.38f);
                case CatPart.LegBL: return new V3(-0.24f, 0.2f, -0.37f);
                default: return new V3(0.24f, 0.2f, -0.37f);
            }
        }

        private static V3 FloatingGap(CatPart part)
        {
            switch (part)
            {
                case CatPart.Body: return new V3(0f, 0.45f, 0f);
                case CatPart.Head: return new V3(0f, 0.9f, 0f);
                case CatPart.EarL:
                case CatPart.EarR: return new V3(0f, 0.35f, 0f); // 머리에 붙어 있어서 머리에서 더 뜬 만큼만
                case CatPart.Tail: return new V3(0f, 0.6f, -0.25f);
                default: return default;
            }
        }

        private static int JoinOrder(CatPart part)
        {
            switch (part)
            {
                case CatPart.Body: return 1;
                case CatPart.Head: return 2;
                case CatPart.EarL:
                case CatPart.EarR: return 3;
                case CatPart.Tail:
                case CatPart.TailTip: return 4;
                default: return 0;
            }
        }

        private static V3 TurnY(V3 v, float degrees)
        {
            double angle = degrees * Math.PI / 180;
            float sin = (float)Math.Sin(angle), cos = (float)Math.Cos(angle);
            return new V3(v.X * cos + v.Z * sin, v.Y, v.Z * cos - v.X * sin);
        }

        private static V3 TurnX(V3 v, float degrees)
        {
            double angle = degrees * Math.PI / 180;
            float sin = (float)Math.Sin(angle), cos = (float)Math.Cos(angle);
            return new V3(v.X, v.Y * cos - v.Z * sin, v.Y * sin + v.Z * cos);
        }
    }
}
