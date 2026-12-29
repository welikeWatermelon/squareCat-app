using System;

namespace SquareCat.Core
{
    /// <summary>모서리가 둥근 상자. 픽셀 복셀이 아니라 매끈한 블록 느낌을 내려고 쓴다.</summary>
    public static class RoundedBox
    {
        public static MeshData Build(PartSpec spec, int cornerSegments = 4)
        {
            var mesh = new MeshData();
            var half = spec.Size * 0.5f;
            float r = Math.Min(spec.Radius, Math.Min(half.X, Math.Min(half.Y, half.Z)));

            for (int f = 0; f < 6; f++)
            {
                var face = (BoxFace)f;
                var frame = FaceFrame.Get(face);
                var uv = spec.Painted ? PaintAtlas.TileUv(spec.Part, face) : new UvRect(0, 0, 1, 1);
                float[] aSteps = Steps(Extent(half, frame.Right), r, cornerSegments);
                float[] bSteps = Steps(Extent(half, frame.Up), r, cornerSegments);
                int start = mesh.Positions.Count, n = aSteps.Length;

                foreach (float b in bSteps)
                    foreach (float a in aSteps)
                    {
                        var cube = frame.PointAt(a, b);
                        var p = new V3(cube.X * half.X, cube.Y * half.Y, cube.Z * half.Z);
                        var inner = new V3(Limit(p.X, half.X - r), Limit(p.Y, half.Y - r), Limit(p.Z, half.Z - r));
                        var d = p - inner;
                        var normal = d.Length > 1e-6f ? d * (1f / d.Length) : frame.Normal;
                        var pos = inner + normal * r;
                        float up = (pos.Y / half.Y + 1f) * 0.5f;
                        mesh.Positions.Add(new V3(
                            pos.X * (1f + (spec.TopWidth - 1f) * up), pos.Y, pos.Z * (1f + (spec.TopDepth - 1f) * up)));
                        mesh.Normals.Add(normal);
                        mesh.U.Add(uv.X + (a + 1f) * 0.5f * uv.W);
                        mesh.V.Add(uv.Y + (b + 1f) * 0.5f * uv.H);
                    }

                for (int j = 0; j < n - 1; j++)
                    for (int i = 0; i < n - 1; i++)
                    {
                        int v00 = start + j * n + i, v10 = v00 + 1, v01 = v00 + n, v11 = v01 + 1;
                        mesh.Triangles.AddRange(new[] { v00, v11, v10, v00, v01, v11 });
                    }
            }
            return mesh;
        }

        /// <summary>둥근 모서리 구간에만 점을 촘촘히 두고, 평평한 가운데는 한 칸으로 둔다.</summary>
        private static float[] Steps(float half, float r, int segments)
        {
            var steps = new float[(segments + 1) * 2];
            for (int i = 0; i <= segments; i++)
            {
                // 각도를 고르게 나눠야 곡면이 매끈하다.
                float t = (float)Math.Tan(i * Math.PI / 4 / segments);
                float inner = (half - r) / half, edge = inner + (1f - inner) * t;
                steps[segments + 1 + i] = edge;
                steps[segments - i] = -edge;
            }
            return steps;
        }

        private static float Extent(V3 half, V3 axis) => Math.Abs(V3.Dot(half, axis));
        private static float Limit(float v, float max) => v < -max ? -max : v > max ? max : v;
    }
}
