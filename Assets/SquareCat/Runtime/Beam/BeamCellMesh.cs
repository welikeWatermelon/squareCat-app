using System;
using System.Collections.Generic;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace SquareCat
{
    /// <summary>조각 백여 개를 메시 하나로 그린다. 조각마다 물체를 만들면 폰에서 느려진다.</summary>
    internal sealed class BeamCellMesh : IDisposable
    {
        private readonly Mesh _mesh;
        private readonly Material _material;
        private readonly Texture2D _palette;
        private readonly Vector3[] _vertices;

        public BeamCellMesh(Transform parent, IReadOnlyList<BeamCell> cells, Material surface)
        {
            var cube = UnitCube.Shared;
            int count = cells.Count, corners = cube.Vertices.Length;
            _vertices = new Vector3[count * corners];
            var normals = new Vector3[count * corners];
            var uv = new Vector2[count * corners];
            var triangles = new int[count * cube.Triangles.Length];
            for (int i = 0; i < count; i++)
            {
                for (int k = 0; k < corners; k++)
                {
                    normals[i * corners + k] = cube.Normals[k];
                    uv[i * corners + k] = new Vector2((i + 0.5f) / count, 0.5f);
                }
                for (int k = 0; k < cube.Triangles.Length; k++)
                    triangles[i * cube.Triangles.Length + k] = i * corners + cube.Triangles[k];
            }
            _mesh = new Mesh { name = "BeamCells", vertices = _vertices, normals = normals, uv = uv };
            _mesh.triangles = triangles;
            _mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 20f);
            _mesh.MarkDynamic();

            _palette = PaletteOf(cells);
            _material = new Material(surface) { mainTexture = _palette };
            Meshing.Place(parent, _mesh, _material).shadowCastingMode = ShadowCastingMode.Off;
        }

        public void Move(BeamShow show)
        {
            var corners = UnitCube.Shared.Vertices;
            for (int i = 0; i < show.Cells.Count; i++)
            {
                var piece = show.Cell(i);
                var center = Bridge.ToVector(piece.Position);
                var size = new Vector3(piece.Size, piece.Size, piece.Depth);
                var turn = Quaternion.Euler(0f, piece.Turn, 0f);
                for (int k = 0; k < corners.Length; k++)
                    _vertices[i * corners.Length + k] = center + turn * Vector3.Scale(corners[k], size);
            }
            _mesh.vertices = _vertices;
        }

        public void Dispose()
        {
            Object.Destroy(_mesh);
            Object.Destroy(_material);
            Object.Destroy(_palette);
        }

        private static Texture2D PaletteOf(IReadOnlyList<BeamCell> cells)
        {
            var colors = new Color32[Mathf.Max(1, cells.Count)];
            for (int i = 0; i < cells.Count; i++) colors[i] = Bridge.ToColor(cells[i].Color);
            var palette = Pictures.ToTexture(new PixelGrid<Color32>(colors, colors.Length, 1));
            palette.filterMode = FilterMode.Point;
            return palette;
        }
    }
}
