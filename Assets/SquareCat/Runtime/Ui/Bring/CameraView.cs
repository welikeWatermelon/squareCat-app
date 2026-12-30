using System;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>눈앞의 고양이를 찍는다.</summary>
    public sealed class CameraView : AppView
    {
        private readonly CameraFeed _feed;
        private readonly Action<PixelGrid<Color32>> _onTaken;
        private readonly Action _onDenied;
        private readonly Image _preview;
        private readonly VisualElement _shutter;
        private bool _isStarted;

        public CameraView(
            IDevice device, Action<PixelGrid<Color32>> onTaken, Action onPick, Action onDenied, Action onClose)
        {
            _feed = new CameraFeed(device);
            _onTaken = onTaken;
            _onDenied = onDenied;
            _preview = new Image { scaleMode = ScaleMode.StretchToFill }.With("camera__picture");
            _shutter = Ui.Press(Take, "camera__shutter").Holding(Ui.Box("camera__shutter-face"));

            this.With("page", "dark-page").Holding(
                Ui.Box("header").Holding(
                    Ui.SquareButton("close", onClose), Ui.Text(Texts.CameraHint, "camera__hint")),
                new AspectBox(PhotoStudio.PreviewAspect, Ui.Box("camera__window").Holding(_preview, NewGuide()), "camera__room"),
                Ui.Box("camera__buttons").Holding(
                    Ui.Press(onPick, "camera__side").Holding(
                        Ui.Box("camera__album").Holding(Ui.Icon("gallery")), Ui.Text(Texts.Album, "camera__album-name")),
                    _shutter,
                    Ui.Box("camera__side")));
        }

        public override void Tick()
        {
            if (!_isStarted) StartCamera(); // 화면이 뜬 다음에 켜야 권한이 없을 때 바로 다른 화면으로 넘어갈 수 있다.
            _shutter.SetEnabled(_feed.IsReady);
            if (_feed.IsReady) FillPreview();
        }

        protected override void OnClose()
        {
            _preview.image = null;
            _feed.Dispose();
        }

        private async void StartCamera()
        {
            _isStarted = true;
            if (!await _feed.StartAsync() && !IsClosed) _onDenied();
        }

        private void Take() => _onTaken(_feed.Capture());

        /// <summary>카메라 그림은 옆으로 누워 있다. 돌린 다음 칸을 꽉 채우게 키운다.</summary>
        private void FillPreview()
        {
            float width = _preview.parent.layout.width, height = _preview.parent.layout.height;
            if (!(width > 0f && height > 0f)) return; // 자리가 아직 정해지지 않았으면 NaN이다.
            bool isSideways = _feed.Rotation % 180 != 0;
            float pictureWidth = _feed.Texture.width, pictureHeight = _feed.Texture.height;
            float scale = isSideways
                ? Mathf.Max(width / pictureHeight, height / pictureWidth)
                : Mathf.Max(width / pictureWidth, height / pictureHeight);

            _preview.image = _feed.Texture;
            _preview.style.width = pictureWidth * scale;
            _preview.style.height = pictureHeight * scale;
            _preview.style.left = (width - pictureWidth * scale) / 2f;
            _preview.style.top = (height - pictureHeight * scale) / 2f;
            _preview.style.rotate = new Rotate(_feed.Rotation);
            _preview.style.scale = new Scale(new Vector2(1f, _feed.IsFlipped ? -1f : 1f));
            _preview.MarkDirtyRepaint();
        }

        /// <summary>고양이를 어디에 두면 좋은지 알려 주는 네 모서리.</summary>
        private static VisualElement NewGuide() => Ui.Box("camera__guide").Holding(
            Ui.Box("camera__corner", "camera__corner--top-left"), Ui.Box("camera__corner", "camera__corner--top-right"),
            Ui.Box("camera__corner", "camera__corner--bottom-left"),
            Ui.Box("camera__corner", "camera__corner--bottom-right"));
    }
}
