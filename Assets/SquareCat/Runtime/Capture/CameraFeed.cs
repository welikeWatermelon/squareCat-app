using System;
using System.Linq;
using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SquareCat
{
    /// <summary>폰 뒤쪽 카메라의 화면.</summary>
    public sealed class CameraFeed : IDisposable
    {
        private const int LongSide = 1920, ShortSide = 1080, Fps = 30;
        private const int SmallestRealFrame = 100; // 켜지기 전에는 16x16짜리 빈 그림이 온다.

        private WebCamTexture _texture;
        private bool _isDisposed;

        public Texture Texture => _texture;
        public bool IsReady => _texture != null && _texture.isPlaying && _texture.width > SmallestRealFrame;

        /// <summary>바로 보이려면 시계 방향으로 돌려야 하는 각도.</summary>
        public int Rotation => _texture != null ? _texture.videoRotationAngle : 0;
        public bool IsFlipped => _texture != null && _texture.videoVerticallyMirrored;

        /// <summary>허락하지 않았거나 카메라가 없으면 false.</summary>
        public async Task<bool> StartAsync()
        {
            if (!Application.HasUserAuthorization(UserAuthorization.WebCam))
                await Application.RequestUserAuthorization(UserAuthorization.WebCam);
            if (_isDisposed) return true; // 묻는 사이에 화면을 나갔다. 카메라를 켜지 않는다.
            if (!Application.HasUserAuthorization(UserAuthorization.WebCam)) return false;

            var devices = WebCamTexture.devices;
            if (devices.Length == 0) return false;
            string name = devices.OrderBy(device => device.isFrontFacing).First().name;
            _texture = new WebCamTexture(name, LongSide, ShortSide, Fps);
            _texture.Play();
            return true;
        }

        /// <summary>지금 화면을 바로 선 사진으로 돌려준다.</summary>
        public PixelGrid<Color32> Capture()
        {
            var picture = new PixelGrid<Color32>(_texture.GetPixels32(), _texture.width, _texture.height);
            if (IsFlipped) picture = picture.FlipVertical();
            return picture.RotateClockwise(Rotation);
        }

        public void Dispose()
        {
            _isDisposed = true;
            if (_texture == null) return;
            _texture.Stop();
            Object.Destroy(_texture);
            _texture = null;
        }
    }
}
