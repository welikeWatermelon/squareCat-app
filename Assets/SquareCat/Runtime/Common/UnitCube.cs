using System.Collections.Generic;
using UnityEngine;

namespace SquareCat
{
    /// <summary>한 변이 1인 정육면체의 꼭짓점. 면마다 색과 법선이 따로 필요해서 24개다.</summary>
    public sealed class UnitCube
    {
        public static readonly UnitCube Shared = new UnitCube();

        public readonly Vector3[] Vertices, Normals;
        public readonly int[] Triangles;

        private UnitCube()
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();
            var sides = new[] { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            foreach (var normal in sides)
            {
                var up = Mathf.Abs(normal.y) > 0.5f ? Vector3.forward : Vector3.up;
                var right = Vector3.Cross(normal, up); // 밖에서 볼 때 오른쪽
                int first = vertices.Count;
                vertices.Add((normal - right - up) * 0.5f);
                vertices.Add((normal - right + up) * 0.5f);
                vertices.Add((normal + right + up) * 0.5f);
                vertices.Add((normal + right - up) * 0.5f);
                for (int i = 0; i < 4; i++) normals.Add(normal);
                triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }
            Vertices = vertices.ToArray();
            Normals = normals.ToArray();
            Triangles = triangles.ToArray();
        }

        public Mesh ToMesh() => new Mesh
        {
            name = "Cube", vertices = Vertices, normals = Normals, triangles = Triangles,
        };
    }
}
