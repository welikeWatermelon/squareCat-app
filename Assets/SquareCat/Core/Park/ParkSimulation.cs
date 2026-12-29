using System;
using System.Collections.Generic;

namespace SquareCat.Core
{
    /// <summary>
    /// 공원 안에서 고양이들이 스스로 돌아다니는 규칙.
    /// 쉬기 → 갈 곳 고르기 → 걷기를 반복하고, 터치하면 반응한 뒤 다시 쉰다.
    /// 같은 seed면 항상 같은 결과가 나와서 테스트할 수 있다.
    /// </summary>
    public sealed class ParkSimulation
    {
        private const float TurnSpeed = 2.6f;       // 라디안/초
        private const float ArriveDistance = 0.25f;
        private const float GiveUpSeconds = 2f;     // 이만큼 가까워지지 못하면 다른 곳을 고른다.
        private const float MaxStep = 0.05f;

        private const float SitChance = 0.4f;
        private const float RestingLookUp = 15f;    // 위에서 내려다보는 카메라에 얼굴이 보이게 한다.

        public readonly ParkArea Area;

        /// <summary>공원에서 고양이를 그리는 크기 배율. 몸 크기와 걷는 속도에 함께 곱한다.</summary>
        public readonly float CatScale;
        public readonly List<Cat> Cats = new List<Cat>();
        public readonly List<Obstacle> Obstacles = new List<Obstacle>();
        private readonly Random _random;
        private int _nextId = 1;

        public ParkSimulation(ParkArea area, float catScale, int seed)
        {
            Area = area;
            CatScale = catScale;
            _random = new Random(seed);
        }

        public Cat AddCat(BodyType body, CatPaint paint, CatLook look)
        {
            var cat = new Cat { Id = _nextId++, Body = CatBody.Create(body, look), Paint = paint, Look = look };
            PickFreePoint(cat, out cat.X, out cat.Z);
            cat.Heading = Range(-(float)Math.PI, (float)Math.PI);
            cat.LookUp = RestingLookUp;
            cat.Age = Range(0f, 10f); // 모두 같은 박자로 숨 쉬지 않게 어긋나게 한다.
            Rest(cat, 0.1f, 1.2f);
            Cats.Add(cat);
            return cat;
        }

        public void RemoveCat(Cat cat) => Cats.Remove(cat);

        /// <summary>고양이가 (x, z)로 떨어져서 카메라(-Z)를 바라본다.</summary>
        public void DropIn(Cat cat, float x, float z)
        {
            cat.X = x;
            cat.Z = z;
            cat.Heading = (float)Math.PI;
            cat.WalkBlend = 0f;
            Enter(cat, CatState.Arrive);
        }

        /// <summary>터치 반응. 카메라(-Z) 쪽으로 돌아본다. 떨어지거나 이미 반응하는 중이면 무시한다.</summary>
        public void Touch(Cat cat)
        {
            if (IsPinned(cat)) return;
            Enter(cat, CatState.React);
        }

        public void Tick(float deltaTime)
        {
            // 앱이 잠깐 멈췄다 돌아와도 고양이가 순간이동하지 않게 한 번에 최대 0.25초만 나아간다.
            float left = Math.Min(Math.Max(deltaTime, 0f), 0.25f);
            while (left > 1e-6f)
            {
                float dt = Math.Min(left, MaxStep);
                foreach (var cat in Cats) Step(cat, dt);
                KeepApart();
                left -= dt;
            }
        }

        private void Step(Cat cat, float dt)
        {
            cat.StateTime += dt;
            cat.Age += dt;
            float blendTarget = cat.State == CatState.Walk ? 1f : 0f;
            cat.WalkBlend = Toward(cat.WalkBlend, blendTarget, dt * 5f);
            bool sits = cat.State == CatState.Idle && cat.WantsToSit;
            cat.SitBlend = Toward(cat.SitBlend, sits ? 1f : 0f, dt * 3f);

            switch (cat.State)
            {
                case CatState.Idle:
                    if (cat.StateTime >= cat.Wait)
                    {
                        PickFreePoint(cat, out cat.TargetX, out cat.TargetZ);
                        Enter(cat, CatState.Walk);
                        cat.NearestToTarget = float.MaxValue;
                        cat.NoProgressTime = 0f;
                    }
                    break;

                case CatState.Walk:
                    float dx = cat.TargetX - cat.X, dz = cat.TargetZ - cat.Z;
                    float left = (float)Math.Sqrt(dx * dx + dz * dz);
                    if (left < ArriveDistance)
                    {
                        Rest(cat, 1.5f, 5f);
                        break;
                    }
                    if (IsBlocked(cat, left, dt))
                    {
                        Rest(cat, 0.2f, 0.8f);
                        break;
                    }
                    float off = TurnTo(cat, (float)Math.Atan2(dx, dz), TurnSpeed * dt);
                    // 많이 돌아야 하면 천천히 걸어서 제자리를 빙빙 도는 걸 막는다.
                    float slow = Math.Max(0.15f, (float)Math.Cos(Math.Min(Math.Abs(off), Math.PI / 2)));
                    float distance = cat.Body.WalkSpeed * CatScale * cat.WalkBlend * (1f - cat.SitBlend) * slow * dt;
                    cat.X += (float)Math.Sin(cat.Heading) * distance;
                    cat.Z += (float)Math.Cos(cat.Heading) * distance;
                    cat.WalkPhase += distance / (cat.Body.StrideLength * CatScale);
                    break;

                case CatState.React:
                    TurnTo(cat, (float)Math.PI, 9f * dt);
                    if (cat.StateTime >= CatPose.ReactSeconds) Rest(cat, 0.5f, 1.5f);
                    break;

                case CatState.Arrive:
                    if (cat.StateTime >= CatPose.ArriveSeconds) Rest(cat, 0.5f, 1.5f);
                    break;
            }
        }

        /// <summary>소품이나 다른 고양이에 막혀서 갈 곳에 가까워지지 못하고 있는지.</summary>
        private static bool IsBlocked(Cat cat, float distanceLeft, float dt)
        {
            if (distanceLeft < cat.NearestToTarget - 0.1f)
            {
                cat.NearestToTarget = distanceLeft;
                cat.NoProgressTime = 0f;
                return false;
            }
            cat.NoProgressTime += dt;
            return cat.NoProgressTime > GiveUpSeconds;
        }

        /// <summary>고양이끼리, 나무와, 공원 밖으로 겹치지 않게 위치를 밀어낸다.</summary>
        private void KeepApart()
        {
            for (int i = 0; i < Cats.Count; i++)
                for (int j = i + 1; j < Cats.Count; j++)
                {
                    Cat a = Cats[i], b = Cats[j];
                    float min = RadiusOf(a) + RadiusOf(b), dx = b.X - a.X, dz = b.Z - a.Z;
                    float d = (float)Math.Sqrt(dx * dx + dz * dz);
                    if (d >= min) continue;
                    if (d < 1e-4f) { dx = 1f; dz = 0f; d = 1f; min += 1f; }
                    // 반응하거나 떨어지는 고양이는 제자리에 두고 상대만 비켜 준다.
                    float shareA = IsPinned(a) ? 0f : IsPinned(b) ? 1f : 0.5f;
                    float push = (min - d) / d;
                    a.X -= dx * push * shareA; a.Z -= dz * push * shareA;
                    b.X += dx * push * (1f - shareA); b.Z += dz * push * (1f - shareA);
                }

            foreach (var cat in Cats)
            {
                foreach (var o in Obstacles)
                {
                    float min = o.Radius + cat.Body.FootRadius * CatScale, dx = cat.X - o.X, dz = cat.Z - o.Z;
                    float d = (float)Math.Sqrt(dx * dx + dz * dz);
                    if (d >= min) continue;
                    if (d < 1e-4f) { dx = 1f; dz = 0f; d = 1f; }
                    // 살짝 옆으로도 밀어서 나무 앞에 서 있지 않고 돌아가게 한다.
                    float k = min / d;
                    cat.X = o.X + dx * k - dz / d * 0.004f;
                    cat.Z = o.Z + dz * k + dx / d * 0.004f;
                }
                cat.X = Clamp(cat.X, Area.Left, Area.Right);
                cat.Z = Clamp(cat.Z, Area.Front, Area.Back);
            }
        }

        private void PickFreePoint(Cat cat, out float x, out float z)
        {
            x = z = 0f;
            for (int attempt = 0; attempt < 30; attempt++)
            {
                x = Range(Area.Left, Area.Right);
                z = Range(Area.Front, Area.Back);
                if (IsFree(cat, x, z)) return;
            }
        }

        private bool IsFree(Cat self, float x, float z)
        {
            foreach (var o in Obstacles)
                if (Closer(x - o.X, z - o.Z, o.Radius + self.Body.FootRadius * CatScale + 0.1f)) return false;
            foreach (var c in Cats)
                if (c != self && Closer(x - c.X, z - c.Z, RadiusOf(c) + RadiusOf(self))) return false;
            return true;
        }

        private void Rest(Cat cat, float min, float max)
        {
            cat.Wait = Range(min, max);
            cat.WantsToSit = cat.Wait > 1.5f && Range(0f, 1f) < SitChance;
            Enter(cat, CatState.Idle);
        }

        private float RadiusOf(Cat cat) => cat.Body.Radius * CatScale;

        private static bool IsPinned(Cat cat) => cat.State == CatState.React || cat.State == CatState.Arrive;

        private static void Enter(Cat cat, CatState state) { cat.State = state; cat.StateTime = 0f; }

        /// <summary>목표 방향으로 돌리고, 남은 각도를 돌려준다.</summary>
        private static float TurnTo(Cat cat, float target, float maxTurn)
        {
            float diff = WrapAngle(target - cat.Heading);
            float turn = Clamp(diff, -maxTurn, maxTurn);
            cat.Heading = WrapAngle(cat.Heading + turn);
            return diff - turn;
        }

        private static float WrapAngle(float a) => (float)Math.IEEERemainder(a, Math.PI * 2);
        private static bool Closer(float dx, float dz, float r) => dx * dx + dz * dz < r * r;
        private static float Clamp(float v, float min, float max) => v < min ? min : v > max ? max : v;
        private static float Toward(float v, float target, float step) =>
            v < target ? Math.Min(v + step, target) : Math.Max(v - step, target);
        private float Range(float min, float max) => min + (float)_random.NextDouble() * (max - min);
    }
}
