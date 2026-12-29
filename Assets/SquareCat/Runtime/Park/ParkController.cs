using System.Collections.Generic;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace SquareCat
{
    /// <summary>
    /// 공원의 시작점. Play를 누르면 공원과 고양이를 만들고, 매 프레임 시뮬레이션을 돌린다.
    /// 그리기는 CatView와 ParkScenery, 카메라는 ParkCamera가 맡는다.
    /// </summary>
    public sealed class ParkController : MonoBehaviour
    {
        [SerializeField] private Material _surface;
        [SerializeField] private Camera _camera;
        [SerializeField, Range(1, 30)] private int _startCats = 5;
        [SerializeField] private int _seed = 7;
        [SerializeField] private Vector2 _parkSize = new Vector2(6f, 8f);

        private readonly List<CatView> _views = new List<CatView>();
        private ParkSimulation _park;
        private ParkScenery _scenery;
        private ParkCamera _parkCamera;
        private DebugPanel _panel;

        public IReadOnlyList<CatView> Views => _views;
        public CatView Selected { get; private set; }

        /// <summary>에디터 메뉴와 테스트에서 연결할 때 쓴다.</summary>
        public void Configure(Material surface, Camera viewCamera)
        {
            _surface = surface;
            _camera = viewCamera;
        }

        private void Start()
        {
            if (_camera == null) _camera = Camera.main;
            if (_surface == null) _surface = FallbackMaterial();

            _parkCamera = new ParkCamera(_camera, _parkSize);
            _scenery = new ParkScenery(transform, _surface, _parkSize);
            _panel = gameObject.AddComponent<DebugPanel>();
            _panel.Init(this);

            _park = new ParkSimulation(_parkSize.x / 2f, _parkSize.y / 2f, _seed);
            _park.Obstacles.AddRange(ParkScenery.Obstacles);
            for (int i = 0; i < _startCats; i++) AddCat();
            Selected = _views[0];
        }

        private void Update()
        {
            _parkCamera.Fit();
            if (PointerInput.TryGetPress(out var screenPoint) && !_panel.TryPress(screenPoint)) TapAt(screenPoint);

            _park.Tick(Time.deltaTime);
            foreach (var view in _views) view.Refresh();
            _scenery.MoveMarker(Selected.Cat);
        }

        private void OnDestroy() => _scenery?.Dispose();

        public CatView AddCat()
        {
            int i = _views.Count;
            var cat = _park.AddCat(
                (BodyType)((i + 1) % 3),
                CatPaint.Presets[i % CatPaint.Presets.Length],
                CatLook.Presets[i % CatLook.Presets.Length]);
            var view = new GameObject("Cat " + cat.Id).AddComponent<CatView>();
            view.transform.SetParent(transform, false);
            view.Init(cat, _surface);
            _views.Add(view);
            Selected = view;
            return view;
        }

        /// <summary>화면 좌표를 터치한다. 고양이에 닿으면 반응하고 그 고양이를 돌려준다.</summary>
        public CatView TapAt(Vector2 screenPoint)
        {
            // 이번 프레임에 옮긴 위치를 판정에 바로 반영한다.
            Physics.SyncTransforms();
            if (!Physics.Raycast(_camera.ScreenPointToRay(screenPoint), out var hit, 100f)) return null;
            var view = hit.collider.GetComponent<CatView>();
            if (view == null) return null;

            var eye = _camera.transform.position;
            _park.Touch(view.Cat, eye.x, eye.z);
            Selected = view;
            return view;
        }

        private static Material FallbackMaterial()
        {
            var pipeline = GraphicsSettings.currentRenderPipeline;
            if (pipeline != null && pipeline.defaultMaterial != null) return pipeline.defaultMaterial;
            return new Material(Shader.Find(pipeline != null ? "Universal Render Pipeline/Lit" : "Standard"));
        }
    }
}
