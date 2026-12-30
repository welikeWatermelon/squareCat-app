using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>만난 곳의 지도 한 장과 그 위의 얼굴 표시.</summary>
    public sealed class MapCard : VisualElement
    {
        private const int MapWidth = 342, MapHeight = 138;

        private readonly Image _map = new Image { scaleMode = ScaleMode.ScaleAndCrop }.With("map__picture");
        private readonly Label _label = Ui.Text("", "map__label");
        private bool _isGone;

        /// <param name="marker">만난 곳을 가리킬 그림.</param>
        public MapCard(GeoPoint point, byte[] marker, IMapPainter maps, bool isDark)
        {
            this.With("map").Holding(
                _map,
                Ui.Box("map__pointer"),
                Ui.Raised(Ui.Box("map__marker-face").Holding(new PictureView(marker, "map__face")), "map__marker"),
                _label);
            RegisterCallback<DetachFromPanelEvent>(_ => Release());
            DrawMap(point, maps, isDark);
        }

        public void SetLabel(string label)
        {
            _label.text = label.Length > 0 ? label : Texts.PlaceUnnamed;
        }

        private async void DrawMap(GeoPoint point, IMapPainter maps, bool isDark)
        {
            var picture = await maps.DrawAsync(point, MapWidth, MapHeight, isDark);
            if (_isGone && picture != null) Object.Destroy(picture);
            else _map.image = picture; // 인터넷이 없으면 바탕색만 보인다.
        }

        private void Release()
        {
            _isGone = true;
            if (_map.image != null) Object.Destroy(_map.image);
            _map.image = null;
        }
    }
}
