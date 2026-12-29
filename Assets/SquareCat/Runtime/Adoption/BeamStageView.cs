using System;
using System.Collections.Generic;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace SquareCat
{
    /// <summary>
    /// 네모네모빔 무대. 공원에서 멀리 떨어진 곳에 만들고 전용 카메라로 찍는다.
    /// 언제 무엇이 어디에 있는지는 BeamShow가 정하고, 여기서는 그대로 옮겨 그린다.
    /// </summary>
    public sealed class BeamStageView : MonoBehaviour
    {
        private const float CameraDistance = 9f, CatSize = 1.35f, RingThickness = 0.05f;
        private static readonly Vector3 FarFromPark = new Vector3(0f, 200f, 0f);
        private static readonly Color Night = new Color32(0x2B, 0x28, 0x40, 255);
        private static readonly Color Paper = new Color32(0xFF, 0xFD, 0xF6, 255);
        private static readonly Color32 EmptySpot = new Color32(0xEF, 0xE6, 0xD6, 255);
        private static readonly Color32[] RingColors =
        {
            new Color32(0xFF, 0xD5, 0x4A, 255), new Color32(0xFF, 0x7A, 0x59, 255),
            new Color32(0x58, 0xC6, 0xD8, 255), new Color32(0xFF, 0xFF, 0xFF, 255),
        };

        private readonly List<Object> _owned = new List<Object>(); // 끝나면 함께 지울 재질, 그림, 메시
        private readonly List<Transform> _rings = new List<Transform>();
        private Material _template, _photoMaterial;
        private Texture2D _emptyPhoto;
        private Camera _camera;
        private Transform _photo, _cat;
        private CatView _catView;
        private Mesh _cells;
        private Vector3[] _cellVertices;

        public BeamShow Show { get; private set; }

        public static BeamStageView Create(Material template, byte[] photoFile, byte[] cutoutFile)
        {
            var stage = new GameObject("BeamStage").AddComponent<BeamStageView>();
            stage.transform.position = FarFromPark;
            stage._template = template;
            stage.Build(Pictures.Open(photoFile), Pictures.Open(cutoutFile));
            return stage;
        }

        /// <summary>얼굴이 준비된 네모냥이를 무대 뒤에 세우고 빔을 쏘게 한다.</summary>
        public void Reveal(BodyType body, CatPaint paint, CatLook look, byte[] coat)
        {
            var cat = new Cat { Body = CatBody.Create(body, look), Paint = paint, Look = look };
            _catView = new GameObject("Cat").AddComponent<CatView>();
            _catView.transform.SetParent(_cat, false);
            _catView.Init(cat, _template, coat);
            Show.IsReady = true;
        }

        private void Build(Texture2D photo, Texture2D cutout)
        {
            _owned.Add(photo);
            _owned.Add(cutout);
            var picture = Pictures.Read(cutout);
            var alpha = new PixelGrid<byte>(
                Array.ConvertAll(picture.Pixels, color => color.a), picture.Width, picture.Height);
            Show = new BeamShow(BeamShow.FindCells(alpha, (x, y) => ToRgb(picture[x, y])), photo.width);

            BuildCamera();
            BuildPhoto(photo, alpha);
            for (int i = 0; i < BeamShow.RingCount; i++) BuildRing(RingColors[i % RingColors.Length]);
            BuildCells();
            _cat = NewChild("CatSpot");
            Draw();
        }

        private void BuildCamera()
        {
            _camera = NewChild("StageCamera").gameObject.AddComponent<Camera>();
            _camera.transform.localPosition = new Vector3(0f, 0.2f, -CameraDistance);
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = Night;
            _camera.farClipPlane = 30f;
            _camera.depth = 10f; // 공원 카메라 위에 그린다.
        }

        private void BuildPhoto(Texture2D photo, PixelGrid<byte> alpha)
        {
            _photo = NewChild("Photo");
            _photo.localPosition = ToVector(BeamShow.PhotoCenter);
            var card = AddCube(_photo, NewMaterial(Paper));
            card.localPosition = new Vector3(0f, -0.13f, 0.05f);
            card.localScale = new Vector3(2.5f, 2.85f, 0.05f);

            _photoMaterial = NewMaterial(Color.white);
            _photoMaterial.mainTexture = photo;
            var quad = NewChild("Picture", _photo);
            quad.localScale = Vector3.one * BeamShow.PhotoSize;
            quad.gameObject.AddComponent<MeshFilter>().sharedMesh = NewQuad();
            AddRenderer(quad, _photoMaterial);

            _emptyPhoto = WithoutCat(Pictures.Read(photo), alpha);
            _owned.Add(_emptyPhoto);
        }

        /// <summary>고양이가 빠져나간 자리를 종이색으로 비워 둔다.</summary>
        private static Texture2D WithoutCat(PixelGrid<Color32> photo, PixelGrid<byte> alpha)
        {
            var pixels = (Color32[])photo.Pixels.Clone();
            for (int y = 0; y < photo.Height; y++)
                for (int x = 0; x < photo.Width; x++)
                {
                    byte a = alpha[x * alpha.Width / photo.Width, y * alpha.Height / photo.Height];
                    int i = y * photo.Width + x;
                    pixels[i] = Color32.Lerp(pixels[i], EmptySpot, a / 255f);
                }
            return Pictures.ToTexture(new PixelGrid<Color32>(pixels, photo.Width, photo.Height));
        }

        private void BuildRing(Color color)
        {
            var ring = NewChild("Ring");
            var material = NewMaterial(color);
            var sides = new[] { Vector3.up, Vector3.down, Vector3.left, Vector3.right };
            foreach (var side in sides)
            {
                var bar = AddCube(ring, material);
                bar.localPosition = side * 0.5f;
                bar.localScale = side.x == 0f
                    ? new Vector3(1f + RingThickness, RingThickness, RingThickness)
                    : new Vector3(RingThickness, 1f + RingThickness, RingThickness);
            }
            _rings.Add(ring);
        }

        /// <summary>조각 수백 개를 메시 하나로 그린다. 조각마다 물체를 만들면 폰에서 느려진다.</summary>
        private void BuildCells()
        {
            int count = Show.Cells.Count;
            var colors = new Color32[Mathf.Max(1, count)];
            for (int i = 0; i < count; i++)
            {
                var color = Show.Cells[i].Color;
                colors[i] = new Color32(color.R, color.G, color.B, 255);
            }
            var palette = Pictures.ToTexture(new PixelGrid<Color32>(colors, colors.Length, 1));
            palette.filterMode = FilterMode.Point;
            _owned.Add(palette);
            var material = NewMaterial(Color.white);
            material.mainTexture = palette;

            var cube = UnitCube.Shared;
            int corners = cube.Vertices.Length;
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
            _cellVertices = new Vector3[count * corners];
            _cells = new Mesh { name = "BeamCells" };
            _cells.MarkDynamic();
            _cells.vertices = _cellVertices;
            _cells.normals = normals;
            _cells.uv = uv;
            _cells.triangles = triangles;
            _cells.bounds = new Bounds(Vector3.zero, Vector3.one * 20f);
            _owned.Add(_cells);

            var holder = NewChild("Cells");
            holder.gameObject.AddComponent<MeshFilter>().sharedMesh = _cells;
            AddRenderer(holder, material);
        }

        private void Update()
        {
            if (Show == null) return;
            Show.Tick(Time.deltaTime);
            Draw();
        }

        private void Draw()
        {
            // 세로로 긴 폰에서도 사진 좌우가 잘리지 않게 화면 비율에 맞춰 넓힌다.
            float halfHeight = Mathf.Max(3f, 1.5f / _camera.aspect);
            _camera.fieldOfView = 2f * Mathf.Atan(halfHeight / CameraDistance) * Mathf.Rad2Deg;

            _photo.gameObject.SetActive(Show.PhotoScale > 0.01f);
            _photo.localScale = Vector3.one * Show.PhotoScale;
            if (Show.HasLeftPhoto) _photoMaterial.mainTexture = _emptyPhoto;

            for (int i = 0; i < _rings.Count; i++)
            {
                var ring = Show.Ring(i);
                _rings[i].gameObject.SetActive(ring.Size > 0.01f);
                _rings[i].localPosition = ToVector(ring.Position);
                _rings[i].localRotation = Quaternion.Euler(0f, 0f, ring.Turn);
                _rings[i].localScale = Vector3.one * ring.Size;
            }
            MoveCells();

            _cat.localPosition = ToVector(BeamShow.CatPosition) + Vector3.up * Show.CatLift;
            _cat.localRotation = Quaternion.Euler(0f, Show.CatTurn, 0f);
            _cat.localScale = Vector3.one * (Show.CatScale * CatSize);
            _cat.gameObject.SetActive(Show.CatScale > 0.01f);
            if (_catView == null) return;
            _catView.Cat.Age += Time.deltaTime;
            _catView.Refresh();
        }

        private void MoveCells()
        {
            var corners = UnitCube.Shared.Vertices;
            for (int i = 0; i < Show.Cells.Count; i++)
            {
                var cell = Show.Cell(i);
                var center = ToVector(cell.Position);
                var turn = Quaternion.Euler(0f, cell.Turn, 0f);
                for (int k = 0; k < corners.Length; k++)
                    _cellVertices[i * corners.Length + k] = center + turn * (corners[k] * cell.Size);
            }
            _cells.vertices = _cellVertices;
        }

        private void OnDestroy()
        {
            foreach (var item in _owned) Destroy(item);
        }

        private Material NewMaterial(Color color)
        {
            var material = new Material(_template) { color = color };
            _owned.Add(material);
            return material;
        }

        private Mesh NewQuad()
        {
            var quad = new Mesh
            {
                name = "Picture",
                vertices = new[]
                {
                    new Vector3(-0.5f, -0.5f), new Vector3(-0.5f, 0.5f),
                    new Vector3(0.5f, 0.5f), new Vector3(0.5f, -0.5f),
                },
                normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back },
                uv = new[] { new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f) },
                triangles = new[] { 0, 1, 2, 0, 2, 3 },
            };
            _owned.Add(quad);
            return quad;
        }

        private static Transform AddCube(Transform parent, Material material)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(cube.GetComponent<Collider>());
            cube.transform.SetParent(parent, false);
            var view = cube.GetComponent<Renderer>();
            view.sharedMaterial = material;
            view.shadowCastingMode = ShadowCastingMode.Off;
            return cube.transform;
        }

        private static void AddRenderer(Transform holder, Material material)
        {
            var view = holder.gameObject.AddComponent<MeshRenderer>();
            view.sharedMaterial = material;
            view.shadowCastingMode = ShadowCastingMode.Off;
        }

        private Transform NewChild(string childName, Transform parent = null)
        {
            var child = new GameObject(childName).transform;
            child.SetParent(parent != null ? parent : transform, false);
            return child;
        }

        private static Vector3 ToVector(V3 v) => new Vector3(v.X, v.Y, v.Z);
        private static Rgb ToRgb(Color32 color) => new Rgb(color.r << 16 | color.g << 8 | color.b);
    }
}
