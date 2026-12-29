using System;

namespace SquareCat.Core
{
    /// <summary>위에서 본 모서리가 둥근 납작한 판. 바닥에 붙어 있어서 아랫면은 만들지 않는다.</summary>
    public static class RoundedSlab
    {
        private const int CornerSteps = 8;

        public static MeshData Build(V3 size, float radius)
        {
            var mesh = new MeshData();
            float halfX = size.X / 2f, halfZ = size.Z / 2f, top = size.Y / 2f;
            float r = Math.Min(radius, Math.Min(halfX, halfZ));
            var up = new V3(0f, 1f, 0f);
            Add(mesh, new V3(0f, top, 0f), up);

            int count = 4 * (CornerSteps + 1);
            for (int i = 0; i < count; i++)
            {
                // 모퉁이마다 가운데를 옮겨 가며 시계 방향으로 한 바퀴 돈다.
                int corner = i / (CornerSteps + 1), step = i % (CornerSteps + 1);
                double angle = (corner + (double)step / CornerSteps) * Math.PI / 2;
                float sin = (float)Math.Sin(angle), cos = (float)Math.Cos(angle);
                float centerX = (corner < 2 ? 1f : -1f) * (halfX - r);
                float centerZ = (corner == 0 || corner == 3 ? 1f : -1f) * (halfZ - r);
                var edge = new V3(centerX + sin * r, top, centerZ + cos * r);
                var outward = new V3(sin, 0f, cos);
                Add(mesh, edge, up);
                Add(mesh, edge, outward);
                Add(mesh, new V3(edge.X, -top, edge.Z), outward);
            }
            for (int i = 0; i < count; i++)
            {
                int now = 1 + i * 3, next = 1 + (i + 1) % count * 3;
                mesh.Triangles.AddRange(new[] { 0, now, next });
                mesh.Triangles.AddRange(new[] { now + 1, now + 2, next + 1, next + 1, now + 2, next + 2 });
            }
            return mesh;
        }

        private static void Add(MeshData mesh, V3 position, V3 normal)
        {
            mesh.Positions.Add(position);
            mesh.Normals.Add(normal);
            mesh.U.Add(0f);
            mesh.V.Add(0f);
        }
    }
}
