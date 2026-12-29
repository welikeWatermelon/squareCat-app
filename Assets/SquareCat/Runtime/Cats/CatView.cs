using System.Collections.Generic;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>
    /// Cat 한 마리를 화면에 그린다. 메시는 모양이 같은 부위끼리 나눠 쓰고(공통 몸), 칠·얼굴·귀·악세사리는 고양이마다 다르다.
    /// </summary>
    public sealed class CatView : MonoBehaviour
    {
        private static readonly Dictionary<(CatPart, V3, float, float), Mesh> Meshes =
            new Dictionary<(CatPart, V3, float, float), Mesh>();

        private readonly Dictionary<CatPart, Transform> _joints = new Dictionary<CatPart, Transform>();
        private readonly Dictionary<CatPart, PartSpec> _specs = new Dictionary<CatPart, PartSpec>();
        private readonly Dictionary<CatPart, (V3 Offset, float Scale)> _loose =
            new Dictionary<CatPart, (V3 Offset, float Scale)>();
        private Transform _rig;
        private BoxCollider _hit;
        private Material _coat, _accessory, _charm;
        private Texture2D _coatTexture;

        public Cat Cat { get; private set; }
        public Texture2D CoatTexture => _coatTexture;

        /// <param name="coat">미리 그려 둔 칠(PaintAtlas.Render). null이면 지금 그린다.</param>
        public void Init(Cat cat, Material template, byte[] coat = null)
        {
            Cat = cat;
            _coat = new Material(template);
            _accessory = new Material(template);
            _charm = new Material(template);
            _coatTexture = new Texture2D(PaintAtlas.Size, PaintAtlas.Size, TextureFormat.RGBA32, false)
            {
                name = "CatCoat", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear,
            };
            _coat.mainTexture = _coatTexture;
            _hit = gameObject.AddComponent<BoxCollider>();
            ApplyCoat(coat ?? PaintAtlas.Render(cat.Paint));
            SetBody(cat.Body.Type);
        }

        /// <summary>이 고양이의 칠만 바꾼다. 다른 고양이에는 영향이 없다.</summary>
        /// <param name="coat">미리 그려 둔 칠. null이면 지금 그린다.</param>
        public void SetPaint(CatPaint paint, byte[] coat = null)
        {
            Cat.Paint = paint;
            ApplyCoat(coat ?? PaintAtlas.Render(paint));
        }

        /// <summary>빔 연출에서 부위를 제자리에서 떼어 놓는다. 다음 Refresh부터 보인다.</summary>
        public void Loosen(CatPart part, V3 offset, float scale) => _loose[part] = (offset, scale);

        private void ApplyCoat(byte[] rgba)
        {
            _coatTexture.SetPixelData(rgba, 0);
            _coatTexture.Apply(false);
        }

        /// <summary>이 고양이의 체형만 바꾼다. 칠은 그대로 남는다.</summary>
        public void SetBody(BodyType type) => Rebuild(type, Cat.Look);

        /// <summary>이 고양이의 귀·얼굴 폭·악세사리만 바꾼다.</summary>
        public void SetLook(CatLook look) => Rebuild(Cat.Body.Type, look);

        private void Rebuild(BodyType type, CatLook look)
        {
            Cat.Look = look;
            Cat.Body = CatBody.Create(type, look);
            _accessory.color = Bridge.ToColor(look.AccessoryColor);
            _charm.color = Bridge.ToColor(look.CharmColor);
            if (_rig != null)
            {
                _rig.gameObject.SetActive(false); // Destroy는 프레임 끝에 처리되므로 먼저 숨긴다.
                Destroy(_rig.gameObject);
            }
            _joints.Clear();
            _specs.Clear();
            _rig = NewChild("Rig", transform);

            foreach (var spec in Cat.Body.Parts)
            {
                var joint = NewChild(spec.Part.ToString(), spec.Parent.HasValue ? _joints[spec.Parent.Value] : _rig);
                _joints[spec.Part] = joint;
                _specs[spec.Part] = spec;

                var box = NewChild("Mesh", joint);
                box.localPosition = Bridge.ToVector(spec.Center);
                box.gameObject.AddComponent<MeshFilter>().sharedMesh = GetMesh(spec);
                box.gameObject.AddComponent<MeshRenderer>().sharedMaterial =
                    spec.Painted ? _coat : spec.Part == CatPart.Charm ? _charm : _accessory;
            }
            _hit.size = Bridge.ToVector(Cat.Body.HitSize);
            _hit.center = Bridge.ToVector(Cat.Body.HitCenter);
            Refresh();
        }

        /// <summary>시뮬레이션 결과를 Transform에 옮긴다.</summary>
        public void Refresh()
        {
            transform.localPosition = new Vector3(Cat.X, 0f, Cat.Z);
            transform.localRotation = Quaternion.Euler(0f, Cat.Heading * Mathf.Rad2Deg, 0f);

            var pose = Cat.Pose;
            _rig.localPosition = new Vector3(0f, pose.Lift, 0f);
            _rig.localRotation = Quaternion.Euler(0f, 0f, pose.Roll);
            _rig.localScale = Bridge.ToVector(pose.RigScale);
            foreach (var pair in _joints)
            {
                var spec = _specs[pair.Key];
                var loose = _loose.TryGetValue(pair.Key, out var found) ? found : (Offset: default, Scale: 1f);
                pair.Value.localPosition = Bridge.ToVector(spec.Pivot + pose.OffsetFor(pair.Key) + loose.Offset);
                pair.Value.localRotation = Quaternion.Euler(Bridge.ToVector(pose.EulerFor(pair.Key) + spec.Tilt));
                pair.Value.localScale = Vector3.one * loose.Scale;
            }
        }

        private void OnDestroy()
        {
            Destroy(_coat);
            Destroy(_accessory);
            Destroy(_charm);
            Destroy(_coatTexture);
        }

        private static Mesh GetMesh(PartSpec spec)
        {
            var key = (spec.Part, spec.Size, spec.TopWidth, spec.TopDepth);
            // Play를 다시 눌렀을 때 이미 지워진 메시가 남아 있을 수 있어 null도 확인한다.
            if (Meshes.TryGetValue(key, out var cached) && cached != null) return cached;

            var mesh = Meshing.ToMesh(RoundedBox.Build(spec), "Cat_" + spec.Part);
            Meshes[key] = mesh;
            return mesh;
        }

        private static Transform NewChild(string childName, Transform parent)
        {
            var child = new GameObject(childName).transform;
            child.SetParent(parent, false);
            return child;
        }
    }
}
