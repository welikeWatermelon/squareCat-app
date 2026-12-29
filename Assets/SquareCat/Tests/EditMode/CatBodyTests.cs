using System;
using System.Linq;
using NUnit.Framework;
using SquareCat.Core;

namespace SquareCat.Tests
{
    public class CatBodyTests
    {
        [Test]
        public void 악세사리는_기본이_없음이고_고른_것만_붙는다()
        {
            int Worn(CatLook look) => CatBody.Create(BodyType.Normal, look).Parts.Count(p => !p.Painted);
            Assert.That(Worn(new CatLook()), Is.EqualTo(0));
            Assert.That(Worn(new CatLook { Accessory = Accessory.Collar }), Is.EqualTo(1));
            foreach (var a in new[] { Accessory.CollarBell, Accessory.NameTag, Accessory.Scarf })
                Assert.That(Worn(new CatLook { Accessory = a }), Is.EqualTo(2), a.ToString());
        }

        [Test]
        public void 왼쪽_귀만_잘리면_오른쪽_귀는_그대로다()
        {
            float Height(EarStyle e, CatPart p) =>
                CatBody.Create(BodyType.Normal, new CatLook { Ears = e }).Parts.Single(x => x.Part == p).Size.Y;
            Assert.That(Height(EarStyle.TippedLeft, CatPart.EarL), Is.LessThan(Height(EarStyle.Pointy, CatPart.EarL)));
            Assert.That(Height(EarStyle.TippedLeft, CatPart.EarR), Is.EqualTo(Height(EarStyle.Pointy, CatPart.EarR)));
        }

        [Test]
        public void 메시의_모든_삼각형이_바깥을_본다([Values] BodyType type, [Values] EarStyle ears, [Values] Accessory accessory)
        {
            foreach (var spec in CatBody.Create(type, new CatLook { Ears = ears, Accessory = accessory }).Parts)
            {
                var m = RoundedBox.Build(spec);
                for (int i = 0; i < m.Triangles.Count; i += 3)
                {
                    int a = m.Triangles[i], b = m.Triangles[i + 1], c = m.Triangles[i + 2];
                    var n = V3.Cross(m.Positions[b] - m.Positions[a], m.Positions[c] - m.Positions[a]);
                    if (n.Length < 1e-9f) continue;
                    Assert.That(V3.Dot(n, m.Normals[a] + m.Normals[b] + m.Normals[c]), Is.GreaterThan(0f), $"{spec.Part}");
                }
            }
        }

        [Test]
        public void 발이_땅에_닿고_체형마다_몸통_너비가_다르다()
        {
            float Width(BodyType t) => CatBody.Create(t, new CatLook()).Parts.Single(p => p.Part == CatPart.Body).Size.X;
            Assert.That(Width(BodyType.Chubby), Is.GreaterThan(Width(BodyType.Normal)));
            Assert.That(Width(BodyType.Normal), Is.GreaterThan(Width(BodyType.Slim)));
            foreach (BodyType type in Enum.GetValues(typeof(BodyType)))
            {
                var leg = CatBody.Create(type, new CatLook()).Parts.Single(p => p.Part == CatPart.LegFL);
                Assert.That(leg.Pivot.Y + leg.Center.Y - leg.Size.Y / 2f, Is.EqualTo(0f).Within(1e-5));
            }
        }
    }
}
