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
        private const float GiveUpSeconds = 12f;    // 길이 막히면 다른 곳을 고른다.
        private const float MaxStep = 0.05f;

        public readonly float HalfWidth, HalfDepth;
        public readonly List<Cat> Cats = new List<Cat>();
        public readonly List<Obstacle> Obstacles = new List<Obstacle>();
        private readonly Random _random;
        private int _nextId = 1;

        public ParkSimulation(float halfWidth, float halfDepth, int seed)
        {
            HalfWidth = halfWidth;
            HalfDepth = halfDepth;
            _random = new Random(seed);
        }

        public Cat AddCat(BodyType body, CatPaint paint, CatLook look)
        {
            var cat = new Cat { Id = _nextId++, Body = CatBody.Create(body, look), Paint = paint, Look = look };
            PickFreePoint(cat, out cat.X, out cat.Z);
            cat.Heading = Range(-(float)Math.PI, (float)Math.PI);
            cat.Age = Range(0f, 10f); // 모두 같은 박자로 숨 쉬지 않게 어긋나게 한다.
            Rest(cat, 0.1f, 1.2f);
            Cats.Add(cat);
            return cat;
        }

        public void RemoveCat(Cat cat) => Cats.Remove(cat);

        /// <summary>새로 입양한 고양이가 공원 앞쪽 가운데로 떨어진다. faceX, faceZ는 바라볼 곳(카메라 위치).</summary>
        public void DropIn(Cat cat, float faceX, float faceZ)
        {
            cat.X = 0f;
            cat.Z = -HalfDepth * 0.3f;
            cat.Heading = (float)Math.Atan2(faceX - cat.X, faceZ - cat.Z);
            cat.WalkBlend = 0f;
            Enter(cat, CatState.Arrive);
        }

        /// <summary>터치 반응. faceX, faceZ는 돌아볼 곳(카메라 위치).</summary>
        public void Touch(Cat cat, float faceX, float faceZ)
        {
            if (cat.State == CatState.Arrive) return; // 떨어지는 도중에 바닥으로 순간이동하지 않게 한다.
            cat.FaceHeading = (float)Math.Atan2(faceX - cat.X, faceZ - cat.Z);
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

            switch (cat.State)
            {
                case CatState.Idle:
                    if (cat.StateTime >= cat.Wait)
                    {
                        PickFreePoint(cat, out cat.TargetX, out cat.TargetZ);
                        Enter(cat, CatState.Walk);
                    }
                    break;

                case CatState.Walk:
                    float dx = cat.TargetX - cat.X, dz = cat.TargetZ - cat.Z;
                    if (dx * dx + dz * dz < ArriveDistance * ArriveDistance || cat.StateTime > GiveUpSeconds)
                    {
                        Rest(cat, 0.8f, 3f);
                        break;
                    }
                    float off = TurnTo(cat, (float)Math.Atan2(dx, dz), TurnSpeed * dt);
                    // 많이 돌아야 하면 천천히 걸어서 제자리를 빙빙 도는 걸 막는다.
                    float slow = Math.Max(0.15f, (float)Math.Cos(Math.Min(Math.Abs(off), Math.PI / 2)));
                    float distance = cat.Body.WalkSpeed * cat.WalkBlend * slow * dt;
                    cat.X += (float)Math.Sin(cat.Heading) * distance;
                    cat.Z += (float)Math.Cos(cat.Heading) * distance;
                    cat.WalkPhase += distance / cat.Body.StrideLength;
                    break;

                case CatState.React:
                    TurnTo(cat, cat.FaceHeading, 9f * dt);
                    if (cat.StateTime >= CatPose.ReactSeconds) Rest(cat, 0.5f, 1.5f);
                    break;

                case CatState.Arrive:
                    if (cat.StateTime >= CatPose.ArriveSeconds) Rest(cat, 0.5f, 1.5f);
                    break;
            }
        }

        /// <summary>고양이끼리, 나무와, 공원 밖으로 겹치지 않게 위치를 밀어낸다.</summary>
        private void KeepApart()
        {
            for (int i = 0; i < Cats.Count; i++)
                for (int j = i + 1; j < Cats.Count; j++)
                {
                    Cat a = Cats[i], b = Cats[j];
                    float min = a.Body.Radius + b.Body.Radius, dx = b.X - a.X, dz = b.Z - a.Z;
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
                    float min = o.Radius + cat.Body.Radius, dx = cat.X - o.X, dz = cat.Z - o.Z;
                    float d = (float)Math.Sqrt(dx * dx + dz * dz);
                    if (d >= min) continue;
                    if (d < 1e-4f) { dx = 1f; dz = 0f; d = 1f; }
                    // 살짝 옆으로도 밀어서 나무 앞에 서 있지 않고 돌아가게 한다.
                    float k = min / d;
                    cat.X = o.X + dx * k - dz / d * 0.004f;
                    cat.Z = o.Z + dz * k + dx / d * 0.004f;
                }
                float r = cat.Body.Radius;
                cat.X = Clamp(cat.X, -HalfWidth + r, HalfWidth - r);
                cat.Z = Clamp(cat.Z, -HalfDepth + r, HalfDepth - r);
            }
        }

        private void PickFreePoint(Cat cat, out float x, out float z)
        {
            float r = cat.Body.Radius;
            x = z = 0f;
            for (int attempt = 0; attempt < 30; attempt++)
            {
                x = Range(-HalfWidth + r, HalfWidth - r);
                z = Range(-HalfDepth + r, HalfDepth - r);
                if (IsFree(cat, x, z)) return;
            }
        }

        private bool IsFree(Cat self, float x, float z)
        {
            foreach (var o in Obstacles)
                if (Closer(x - o.X, z - o.Z, o.Radius + self.Body.Radius + 0.1f)) return false;
            foreach (var c in Cats)
                if (c != self && Closer(x - c.X, z - c.Z, c.Body.Radius + self.Body.Radius)) return false;
            return true;
        }

        private void Rest(Cat cat, float min, float max)
        {
            cat.Wait = Range(min, max);
            Enter(cat, CatState.Idle);
        }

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
