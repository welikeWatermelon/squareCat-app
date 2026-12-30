using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>화면을 바꾸고 창을 띄운다. 무엇을 보여 줄지는 AppScreens와 BringFlow가 정한다.</summary>
    public sealed class AppRouter
    {
        private readonly VisualElement _root;
        private readonly IDevice _device;
        private readonly Action<AppView> _onShown;
        private readonly List<Overlay> _overlays = new List<Overlay>();
        private AppView _view;
        private Action _onBack;

        /// <param name="onShown">화면이 바뀔 때마다 불린다.</param>
        public AppRouter(VisualElement root, IDevice device, Action<AppView> onShown)
        {
            _root = root;
            _device = device;
            _onShown = onShown;
        }

        public ScreenFit Fit { get; private set; }

        /// <summary>떠 있던 창을 모두 닫고 화면을 바꾼다.</summary>
        /// <param name="onBack">폰의 뒤로 가기를 눌렀을 때. null이면 아무 일도 하지 않는다.</param>
        public void Show(AppView view, Action onBack)
        {
            CloseOverlays();
            _view?.Close();
            _view = view;
            _onBack = onBack;
            Add(view);
            _onShown(view);
        }

        /// <summary>지금 화면 위에 창을 띄운다. 먼저 떠 있던 창은 닫는다.</summary>
        public T Open<T>(T overlay) where T : Overlay
        {
            CloseOverlays();
            _overlays.Add(overlay);
            Add(overlay);
            return overlay;
        }

        public void CloseOverlays()
        {
            foreach (var overlay in _overlays) overlay.Close();
            _overlays.Clear();
        }

        /// <summary>창이 떠 있으면 창을 닫고, 없으면 앞 화면으로 간다.</summary>
        public void GoBack()
        {
            if (_overlays.Count > 0) _overlays[_overlays.Count - 1].GoBack();
            else _onBack?.Invoke();
        }

        public void Tick()
        {
            if (BackButton.IsPressed) GoBack();
            var fit = Measure();
            if (!fit.Equals(Fit))
            {
                Fit = fit;
                _root.EnableInClassList("root--small", fit.IsSmall);
                _view?.Fit(fit);
                foreach (var overlay in _overlays) overlay.Fit(fit);
            }
            _view?.Tick();
            // 창이 Tick에서 스스로 닫히거나 다른 창을 띄울 수 있다.
            foreach (var overlay in _overlays.ToArray())
                if (!overlay.IsClosed) overlay.Tick();
            _overlays.RemoveAll(overlay => overlay.IsClosed);
        }

        private void Add(Layer layer)
        {
            layer.Fit(Fit);
            _root.Add(layer);
        }

        private ScreenFit Measure()
        {
            float width = _root.layout.width;
            if (!(width > 0f) || Screen.width == 0) return Fit; // 자리가 아직 정해지지 않았으면 NaN이다.
            float scale = width / Screen.width;
            var safe = Screen.safeArea;
            float keyboard = _device.KeyboardHeight * scale;
            return new ScreenFit(
                Screen.height * scale, (Screen.height - safe.yMax) * scale, safe.yMin * scale, keyboard);
        }
    }
}
