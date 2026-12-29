using System.Collections.Generic;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>
    /// 공원에 고양이를 들이고 내보내고, 매 프레임 시뮬레이션을 돌린다.
    /// 그리기는 CatView와 ParkScenery, 빛은 ParkLighting이 맡는다.
    /// </summary>
    public sealed class ParkController : MonoBehaviour
    {
        private const float LongestRay = 100f;

        private readonly List<CatView> _views = new List<CatView>();
        private Material _surface;
        private Camera _camera;
        private ParkLighting _lighting;
        private ParkSimulation _park;
        private ParkScenery _scenery;
        private bool _isNight;

        public IReadOnlyList<CatView> Views => _views;

        /// <summary>마지막에 고른 고양이. 없으면 null.</summary>
        public CatView Selected { get; private set; }

        /// <param name="glow">빛을 받지 않는 재질. 밤의 창과 작은 빛에 쓴다.</param>
        public void Init(Material surface, Material glow, Camera viewCamera, Light sun, int seed)
        {
            _surface = surface;
            _camera = viewCamera;
            ParkCamera.Place(_camera);
            _lighting = new ParkLighting(sun);
            _scenery = new ParkScenery(transform, _surface, glow);
            _park = new ParkSimulation(ParkLayout.WalkArea, ParkLayout.CatScale, seed);
            _park.Obstacles.AddRange(ParkLayout.Obstacles);
            UpdateLight();
        }

        private void Update()
        {
            if (_park == null) return;
            _park.Tick(Time.deltaTime);
            foreach (var view in _views) view.Refresh();
            _scenery.Move(Time.time);
        }

        private void OnDestroy() => _scenery?.Dispose();

        public void SetNight(bool isNight)
        {
            _isNight = isNight;
            _scenery.SetNight(isNight);
            UpdateLight();
        }

        /// <summary>공원이 보이지 않는 화면에서는 공원을 멈추고 카메라도 끈다. 빛은 CatStudio에 맞춘다.</summary>
        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
            _camera.cullingMask = visible ? ~0 : 0;
            UpdateLight();
        }

        /// <param name="coat">미리 그려 둔 칠. null이면 지금 그린다.</param>
        public CatView AddCat(BodyType body, CatPaint paint, CatLook look, byte[] coat = null)
        {
            var cat = _park.AddCat(body, paint, look);
            var view = new GameObject("Cat " + cat.Id).AddComponent<CatView>();
            view.transform.SetParent(transform, false);
            view.transform.localScale = Vector3.one * ParkLayout.CatScale;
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
            _park.DropIn(view.Cat, ParkLayout.ArrivalX, ParkLayout.ArrivalZ);
            view.Refresh();
            Selected = view;
        }

        /// <summary>고양이를 고른다. 고양이는 멈춰서 화면 쪽을 본다. null이면 고른 것을 푼다.</summary>
        public void Select(CatView view)
        {
            Selected = view;
            if (view != null) _park.Touch(view.Cat);
        }

        /// <summary>화면 좌표를 터치한다. 고양이에 닿으면 반응하고 그 고양이를 돌려준다.</summary>
        public CatView TapAt(Vector2 screenPoint)
        {
            // 이번 프레임에 옮긴 위치를 판정에 바로 반영한다.
            Physics.SyncTransforms();
            bool isHit = Physics.Raycast(_camera.ScreenPointToRay(screenPoint), out var hit, LongestRay);
            Select(isHit ? hit.collider.GetComponent<CatView>() : null);
            return Selected;
        }

        /// <summary>고양이 머리 위의 화면 자리. 왼쪽 아래가 (0,0), 오른쪽 위가 (1,1)이다.</summary>
        public Vector2 AboveHead(CatView view)
        {
            var head = view.transform.position + Vector3.up * (view.Cat.Body.Height * ParkLayout.CatScale);
            return _camera.WorldToViewportPoint(head);
        }

        private void UpdateLight() => _lighting.Set(
            !gameObject.activeSelf ? LightMood.Studio : _isNight ? LightMood.Night : LightMood.Day);
    }
}
