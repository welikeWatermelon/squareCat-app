using System;
using System.Collections.Generic;

namespace SquareCat.Core
{
    /// <summary>
    /// 소품 수백 개를 재질마다 메시 하나로 합친다. 색은 한 줄짜리 팔레트 그림에서 가져온다.
    /// 소품은 움직이지 않으므로 한 번 만들어 두면 화면을 거의 거저 그린다.
    /// </summary>
    public sealed class SceneryMesh
    {
        public const int PaletteSize = 64;

        private readonly Dictionary<SurfaceKind, MeshData> _meshes = new Dictionary<SurfaceKind, MeshData>();
        private readonly List<Rgb> _palette = new List<Rgb>();

        public IReadOnlyDictionary<SurfaceKind, MeshData> Meshes => _meshes;

        /// <summary>PaletteSize보다 적을 수 있다.</summary>
        public IReadOnlyList<Rgb> Palette => _palette;

        public static SceneryMesh Build(IEnumerable<Prop> props)
        {
            var scenery = new SceneryMesh();
            foreach (var prop in props)
                foreach (var piece in PropShapes.Build(prop))
                    scenery.Add(prop, piece);
            return scenery;
        }

        private void Add(Prop prop, PropPiece piece)
        {
            var source = piece.IsSlab ? RoundedSlab.Build(piece.Size, piece.Radius) : BuildBox(piece);
            if (!_meshes.TryGetValue(piece.Surface, out var target)) _meshes[piece.Surface] = target = new MeshData();

            float u = PaletteU(piece.Color);
            double angle = (prop.Turn + piece.Turn) * Math.PI / 180;
            float sin = (float)Math.Sin(angle), cos = (float)Math.Cos(angle);
            V3 Turn(V3 v) => new V3(v.X * cos + v.Z * sin, v.Y, v.Z * cos - v.X * sin);

            int first = target.Positions.Count;
            // 잔디 조각은 넓이만 커져야 해서 높이에는 배율을 곱하지 않는다.
            float scaleY = prop.Kind == PropKind.GrassPatch ? 1f : prop.Scale;
            for (int i = 0; i < source.Positions.Count; i++)
            {
                var p = source.Positions[i] + piece.Center;
                var turned = Turn(new V3(p.X * prop.Scale, p.Y * scaleY, p.Z * prop.Scale));
                target.Positions.Add(new V3(turned.X + prop.X, turned.Y, turned.Z + prop.Z));
                target.Normals.Add(Turn(source.Normals[i]));
                target.U.Add(u);
                target.V.Add(0.5f);
            }
            foreach (int index in source.Triangles) target.Triangles.Add(first + index);
        }

        private static MeshData BuildBox(PropPiece piece)
        {
            // 작은 소품은 둥근 부분을 덜 쪼개도 티가 나지 않는다.
            int segments = piece.Radius > 0.25f ? 5 : piece.Radius > 0.1f ? 3 : 2;
            var spec = new PartSpec { Size = piece.Size, Radius = piece.Radius, Painted = false };
            return RoundedBox.Build(spec, segments);
        }

        private float PaletteU(Rgb color)
        {
            int index = _palette.IndexOf(color);
            if (index < 0)
            {
                index = _palette.Count;
                _palette.Add(color);
                if (index >= PaletteSize) throw new InvalidOperationException("공원 색이 팔레트보다 많아요.");
            }
            return (index + 0.5f) / PaletteSize;
        }
    }
}
