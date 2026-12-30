using System.Linq;
using NUnit.Framework;
using SquareCat.Core;

namespace SquareCat.Tests
{
    public class SceneryMeshTests
    {
        private static readonly SceneryMesh Park = SceneryMesh.Build(ParkLayout.Props);

        [Test]
        public void 재질마다_메시_하나로_합쳐진다()
        {
            Assert.That(Park.Meshes.Keys, Is.EquivalentTo(new[] { SurfaceKind.Matte, SurfaceKind.Water, SurfaceKind.Window }));
            Assert.That(Park.Meshes[SurfaceKind.Matte].Positions.Count, Is.LessThan(120000));
        }

        [Test]
        public void 모든_삼각형이_바깥을_본다()
        {
            foreach (var mesh in Park.Meshes.Values)
                for (int i = 0; i < mesh.Triangles.Count; i += 3)
                {
                    int a = mesh.Triangles[i], b = mesh.Triangles[i + 1], c = mesh.Triangles[i + 2];
                    var n = V3.Cross(mesh.Positions[b] - mesh.Positions[a], mesh.Positions[c] - mesh.Positions[a]);
                    if (n.Length < 1e-9f) continue;
                    var outward = mesh.Normals[a] + mesh.Normals[b] + mesh.Normals[c];
                    if (V3.Dot(n, outward) <= 0f) Assert.Fail($"{i / 3}번 삼각형이 뒤집혔어요");
                }
        }

        [Test]
        public void 색은_모두_팔레트_안에_있다()
        {
            Assert.That(Park.Palette.Count, Is.LessThanOrEqualTo(SceneryMesh.PaletteSize));
            Assert.That(Park.Palette.Distinct().Count(), Is.EqualTo(Park.Palette.Count));
            float last = (Park.Palette.Count - 0.5f) / SceneryMesh.PaletteSize;
            Assert.That(Park.Meshes.Values.SelectMany(m => m.U).Max(), Is.LessThanOrEqualTo(last + 1e-5f));
        }

        [Test]
        public void 새_고양이가_떨어지는_자리는_비어_있다()
        {
            foreach (var o in ParkLayout.Obstacles)
            {
                float dx = o.X - ParkLayout.ArrivalX, dz = o.Z - ParkLayout.ArrivalZ;
                Assert.That(dx * dx + dz * dz, Is.GreaterThan((o.Radius + 0.6f) * (o.Radius + 0.6f)));
            }
        }
    }
}
