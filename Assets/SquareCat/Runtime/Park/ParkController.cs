using System.Collections.Generic;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>
    /// 공원에 고양이를 들이고 내보내고, 매 프레임 시뮬레이션을 돌린다.
    /// 그리기는 CatView와 ParkScenery, 카메라는 ParkCamera가 맡는다.
    /// </summary>
    public sealed class ParkController : MonoBehaviour
    {
        private readonly List<CatView> _views = new List<CatView>();
        private readonly Vector2 _parkSize = new Vector2(6f, 8f);
        private Material _surface;
        private Camera _camera;
        private ParkSimulation _park;
        private ParkScenery _scenery;
        private ParkCamera _parkCamera;

        public IReadOnlyList<CatView> Views => _views;

        /// <summary>마지막에 누른 고양이. 없으면 null.</summary>
        public CatView Selected { get; private set; }

        public void Init(Material surface, Camera viewCamera, int seed)
        {
            _surface = surface;
            _camera = viewCamera;
            _parkCamera = new ParkCamera(_camera, _parkSize);
            _scenery = new ParkScenery(transform, _surface, _parkSize);
            _park = new ParkSimulation(_parkSize.x / 2f, _parkSize.y / 2f, seed);
            _park.Obstacles.AddRange(ParkScenery.Obstacles);
        }

        private void Update()
        {
            if (_park == null) return;
            _parkCamera.Fit();
            _park.Tick(Time.deltaTime);
            foreach (var view in _views) view.Refresh();
            _scenery.MoveMarker(Selected != null ? Selected.Cat : null);
        }

        private void OnDestroy() => _scenery?.Dispose();

        /// <param name="coat">미리 그려 둔 칠. null이면 지금 그린다.</param>
        public CatView AddCat(BodyType body, CatPaint paint, CatLook look, byte[] coat = null)
        {
            var cat = _park.AddCat(body, paint, look);
            var view = new GameObject("Cat " + cat.Id).AddComponent<CatView>();
            view.transform.SetParent(transform, false);
            view.Init(cat, _surface, coat);
            _views.Add(view);
            return view;
        }

        /// <summary>서버와 사진 없이 공원을 볼 때 쓰는 연습용 고양이.</summary>
        public CatView AddSample()
        {
            int i = _views.Count;
            return AddCat(
                (BodyType)((i + 1) % 3),
                CatPaint.Presets[i % CatPaint.Presets.Length],
                CatLook.Presets[i % CatLook.Presets.Length]);
        }

        public void Remove(CatView view)
        {
            if (Selected == view) Selected = null;
            _views.Remove(view);
            _park.RemoveCat(view.Cat);
            Destroy(view.gameObject);
        }

        /// <summary>새로 입양한 고양이가 하늘에서 떨어지게 한다.</summary>
        public void DropIn(CatView view)
        {
            var eye = _camera.transform.position;
            _park.DropIn(view.Cat, eye.x, eye.z);
            view.Refresh();
            Selected = view;
        }

        /// <summary>화면 좌표를 터치한다. 고양이에 닿으면 반응하고 그 고양이를 돌려준다.</summary>
        public CatView TapAt(Vector2 screenPoint)
        {
            // 이번 프레임에 옮긴 위치를 판정에 바로 반영한다.
            Physics.SyncTransforms();
            Selected = null;
            if (!Physics.Raycast(_camera.ScreenPointToRay(screenPoint), out var hit, 100f)) return null;
            var view = hit.collider.GetComponent<CatView>();
            if (view == null) return null;

            var eye = _camera.transform.position;
            _park.Touch(view.Cat, eye.x, eye.z);
            Selected = view;
            return view;
        }
    }
}
