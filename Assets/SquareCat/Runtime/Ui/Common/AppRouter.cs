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
        private readonly Action<AppView> _onShown;
        private readonly List<Overlay> _overlays = new List<Overlay>();
        private AppView _view;

        /// <param name="onShown">화면이 바뀔 때마다 불린다.</param>
        public AppRouter(VisualElement root, Action<AppView> onShown)
        {
            _root = root;
            _onShown = onShown;
        }

        public ScreenFit Fit { get; private set; }

        /// <summary>떠 있던 창을 모두 닫고 화면을 바꾼다.</summary>
        public void Show(AppView view)
        {
            CloseOverlays();
            _view?.Close();
            _view = view;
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

        public void Tick()
        {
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
            float keyboard = TouchScreenKeyboard.visible ? TouchScreenKeyboard.area.height * scale : 0f;
            return new ScreenFit(
                Screen.height * scale, (Screen.height - safe.yMax) * scale, safe.yMin * scale, keyboard);
        }
    }
}
