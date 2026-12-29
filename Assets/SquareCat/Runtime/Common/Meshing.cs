using SquareCat.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace SquareCat
{
    internal static class Meshing
    {
        private const int MostVerticesForSmallIndex = 65535;

        public static Mesh ToMesh(MeshData data, string name)
        {
            int count = data.Positions.Count;
            var vertices = new Vector3[count];
            var normals = new Vector3[count];
            var uv = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                vertices[i] = Bridge.ToVector(data.Positions[i]);
                normals[i] = Bridge.ToVector(data.Normals[i]);
                uv[i] = new Vector2(data.U[i], data.V[i]);
            }
            return new Mesh
            {
                name = name,
                indexFormat = count > MostVerticesForSmallIndex ? IndexFormat.UInt32 : IndexFormat.UInt16,
                vertices = vertices,
                normals = normals,
                uv = uv,
                triangles = data.Triangles.ToArray(), // 넣을 때 bounds도 함께 계산된다.
            };
        }

        /// <summary>메시를 그리는 GameObject를 parent 아래에 만든다.</summary>
        public static MeshRenderer Place(Transform parent, Mesh mesh, Material material)
        {
            var holder = new GameObject(mesh.name);
            holder.transform.SetParent(parent, false);
            holder.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = holder.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            return renderer;
        }
    }
}
