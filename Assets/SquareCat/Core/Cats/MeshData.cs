using System.Collections.Generic;

namespace SquareCat.Core
{
    public sealed class MeshData
    {
        public readonly List<V3> Positions = new List<V3>();
        public readonly List<V3> Normals = new List<V3>();
        public readonly List<float> U = new List<float>();
        public readonly List<float> V = new List<float>();
        public readonly List<int> Triangles = new List<int>();
    }
}
