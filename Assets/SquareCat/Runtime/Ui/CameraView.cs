using System;
using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>고양이를 찍거나 사진첩에서 고른다.</summary>
    public sealed class CameraView : AppView
    {
        private readonly CameraFeed _feed = new CameraFeed();
        private readonly PhotoStudio _studio;
        private readonly IPhotoPicker _picker;
        private readonly Action<CatPhoto> _onReady;
        private readonly Image _preview;
        private readonly Label _message;
        private readonly Button _shoot, _pick;
        private bool _isWorking;

        public CameraView(PhotoStudio studio, IPhotoPicker picker, Action<CatPhoto> onReady, Action onBack)
        {
            _studio = studio;
            _picker = picker;
            _onReady = onReady;
            _preview = new Image { scaleMode = ScaleMode.ScaleToFit }.With("camera__picture");
            _message = Ui.Text(Texts.CameraHint, "camera__message");
            _shoot = Ui.Button(Texts.Shoot, Shoot, "button--main", "camera__shoot");
            _pick = Ui.Button(Texts.PickPhoto, Pick, "camera__pick");

            this.With("camera").Holding(
                Ui.Box("camera__preview").Holding(_preview),
                Ui.Header("", Texts.Back, onBack),
                Ui.Box("camera__gap"),
                _message,
                Ui.Box("camera__buttons").Holding(_pick, _shoot, Ui.Box("camera__side")));
            StartCamera();
        }

        public override void Tick()
        {
            _shoot.SetEnabled(_feed.IsReady && !_isWorking);
            _pick.SetEnabled(!_isWorking);
            if (_feed.IsReady) FitPreview();
        }

        protected override void OnClose()
        {
            _preview.image = null;
            _feed.Dispose();
        }

        private async void StartCamera()
        {
            if (!await _feed.StartAsync() && !IsClosed) _message.text = Texts.CameraDenied;
        }

        /// <summary>카메라 그림은 옆으로 누워 있다. 돌린 다음 화면을 꽉 채우게 키운다.</summary>
        private void FitPreview()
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

        private void Shoot() => Work(() => _studio.FromCameraAsync(_feed.Capture()));

        private void Pick() => Work(async () =>
        {
            byte[] file = await _picker.PickAsync();
            if (file == null || IsClosed) return new CatPhoto(); // 고르지 않고 돌아왔다.
            _message.text = Texts.CuttingOut;
            return await _studio.FromFileAsync(file);
        });

        private async void Work(Func<Task<CatPhoto>> prepare)
        {
            if (_isWorking) return;
            _isWorking = true;
            _message.text = Texts.CuttingOut;
            string message = Texts.CameraHint;
            try
            {
                var photo = await prepare();
                if (IsClosed) return;
                if (photo == null) message = Texts.CatNotFound;
                else if (photo.Photo != null) _onReady(photo);
            }
            catch (UnreadablePhotoException error)
            {
                message = error.Message;
            }
            catch (Exception error)
            {
                Debug.LogException(error);
                message = Texts.PhotoUnreadable;
            }
            _isWorking = false;
            _message.text = message;
        }
    }
}
