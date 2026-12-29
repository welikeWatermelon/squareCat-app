using System;
using System.Linq;
using NUnit.Framework;
using SquareCat.Core;

namespace SquareCat.Tests
{
    public class ParkSimulationTests
    {
        private static ParkSimulation NewPark(int cats, int seed = 7)
        {
            var park = new ParkSimulation(3f, 4f, seed);
            park.Obstacles.Add(new Obstacle(-2.4f, 3.5f, 0.32f));
            park.Obstacles.Add(new Obstacle(2.3f, 3.3f, 0.32f));
            park.Obstacles.Add(new Obstacle(-2.4f, -1.4f, 0.34f));
            park.Obstacles.Add(new Obstacle(2.5f, 0.2f, 0.34f));
            for (int i = 0; i < cats; i++)
                park.AddCat((BodyType)(i % 3), CatPaint.Presets[i % CatPaint.Presets.Length],
                    CatLook.Presets[i % CatLook.Presets.Length]);
            return park;
        }

        private static float Distance(float x1, float z1, float x2, float z2) =>
            (float)Math.Sqrt((x1 - x2) * (x1 - x2) + (z1 - z2) * (z1 - z2));

        [Test]
        public void 모든_고양이가_20초_안에_스스로_돌아다닌다()
        {
            var park = NewPark(5);
            var walked = new float[5];
            for (int f = 0; f < 60 * 20; f++)
            {
                var before = park.Cats.Select(c => (c.X, c.Z)).ToArray();
                park.Tick(1f / 60f);
                for (int i = 0; i < 5; i++)
                    walked[i] += Distance(before[i].X, before[i].Z, park.Cats[i].X, park.Cats[i].Z);
            }
            foreach (float d in walked) Assert.That(d, Is.GreaterThan(1.5f));
        }

        [Test]
        public void 십분_동안_공원_밖이나_나무_속으로_들어가지_않는다([Values(1, 2, 3, 4)] int seed)
        {
            var park = NewPark(8, seed);
            for (int f = 0; f < 30 * 600; f++)
            {
                park.Tick(1f / 30f);
                foreach (var c in park.Cats)
                {
                    Assert.That(Math.Abs(c.X), Is.LessThanOrEqualTo(3f));
                    Assert.That(Math.Abs(c.Z), Is.LessThanOrEqualTo(4f));
                    foreach (var o in park.Obstacles)
                        Assert.That(Distance(c.X, c.Z, o.X, o.Z), Is.GreaterThan(o.Radius + 0.1f));
                }
            }
        }

        [Test]
        public void 길이_막혀도_한자리에_오래_갇히지_않는다([Values(1, 2, 3, 4)] int seed)
        {
            var park = NewPark(8, seed);
            var anchor = park.Cats.Select(c => (c.X, c.Z, T: 0f)).ToArray();
            for (int f = 0; f < 30 * 300; f++)
            {
                park.Tick(1f / 30f);
                for (int i = 0; i < park.Cats.Count; i++)
                {
                    var c = park.Cats[i];
                    if (Distance(c.X, c.Z, anchor[i].X, anchor[i].Z) > 0.5f) anchor[i] = (c.X, c.Z, 0f);
                    else anchor[i].T += 1f / 30f;
                    Assert.That(anchor[i].T, Is.LessThan(30f), $"고양이 {c.Id}가 갇혔어요");
                }
            }
        }

        [Test]
        public void 터치하면_멈춰서_돌아보고_반응한_뒤_다시_걷는다()
        {
            var park = NewPark(3);
            var cat = park.Cats[0];
            while (cat.State != CatState.Walk) park.Tick(1f / 60f);
            park.Touch(cat, 0f, -20f);
            Assert.That(cat.State, Is.EqualTo(CatState.React));

            float x = cat.X, z = cat.Z, highest = 0f;
            for (float t = 0f; t < CatPose.ReactSeconds - 0.1f; t += 1f / 60f)
            {
                park.Tick(1f / 60f);
                highest = Math.Max(highest, cat.Pose.Lift);
            }
            Assert.That(Distance(x, z, cat.X, cat.Z), Is.LessThan(0.01f), "반응 중에는 제자리");
            Assert.That(highest, Is.GreaterThan(0.25f), "폴짝 뛴다");
            Assert.That(Math.Cos(cat.Heading), Is.LessThan(-0.95f), "카메라 쪽(-Z)을 본다");

            bool walkedAgain = false;
            for (int f = 0; f < 60 * 5; f++)
            {
                park.Tick(1f / 60f);
                walkedAgain |= cat.State == CatState.Walk;
            }
            Assert.That(walkedAgain, Is.True);
        }

        [Test]
        public void 자세는_상태가_바뀌어도_뚝_끊기지_않는다()
        {
            var park = NewPark(5);
            var last = park.Cats.Select(c => c.Pose).ToArray();
            for (int f = 0; f < 60 * 120; f++)
            {
                if (f % 400 == 0) park.Touch(park.Cats[f / 400 % 5], 0f, -20f);
                park.Tick(1f / 60f);
                for (int i = 0; i < 5; i++)
                {
                    var now = park.Cats[i].Pose;
                    Assert.That(Math.Abs(now.Lift - last[i].Lift), Is.LessThan(0.09f));
                    Assert.That(Math.Abs(now.Stretch - last[i].Stretch), Is.LessThan(0.09f));
                    Assert.That(Math.Abs(now.LegFL - last[i].LegFL), Is.LessThan(14f));
                    last[i] = now;
                }
            }
        }

        [Test]
        public void 오래_멈췄다_돌아와도_순간이동하지_않는다()
        {
            var park = NewPark(1);
            var cat = park.Cats[0];
            while (cat.State != CatState.Walk) park.Tick(1f / 60f);
            float x = cat.X, z = cat.Z;
            park.Tick(3600f);
            Assert.That(Distance(x, z, cat.X, cat.Z), Is.LessThan(0.3f));
        }

        [Test]
        public void 같은_seed면_같은_결과가_나온다()
        {
            ParkSimulation a = NewPark(5), b = NewPark(5);
            for (int f = 0; f < 3000; f++) { a.Tick(1f / 60f); b.Tick(1f / 60f); }
            for (int i = 0; i < 5; i++)
            {
                Assert.That(a.Cats[i].X, Is.EqualTo(b.Cats[i].X));
                Assert.That(a.Cats[i].Z, Is.EqualTo(b.Cats[i].Z));
            }
        }

        [Test]
        public void 입양한_고양이가_떨어져서_착지한_뒤_돌아다닌다()
        {
            var park = NewPark(8);
            var cat = park.Cats[3];
            park.DropIn(cat, 0f, -10f);
            Assert.That(cat.Pose.Lift, Is.GreaterThan(5f));

            float x = cat.X, z = cat.Z;
            for (int f = 0; f < 60; f++)
            {
                park.Touch(cat, 0f, 0f); // 떨어지는 동안 눌러도 끝까지 떨어진다.
                park.Tick(1f / 60f);
            }
            Assert.That(cat.Pose.Lift, Is.LessThan(0.1f));
            Assert.That(Distance(cat.X, cat.Z, x, z), Is.LessThan(0.05f));

            for (int f = 0; f < 60 * 20; f++) park.Tick(1f / 60f);
            Assert.That(Distance(cat.X, cat.Z, x, z), Is.GreaterThan(0.1f));
        }

        [Test]
        public void 내보낸_고양이는_공원에서_사라진다()
        {
            var park = NewPark(3);
            var gone = park.Cats[1];
            park.RemoveCat(gone);
            park.Tick(0.1f);

            Assert.That(park.Cats.Count, Is.EqualTo(2));
            Assert.That(park.Cats, Has.No.Member(gone));
        }
    }
}
