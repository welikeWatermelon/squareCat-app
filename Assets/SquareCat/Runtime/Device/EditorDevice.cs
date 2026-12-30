using System.Threading.Tasks;
using UnityEngine;

namespace SquareCat
{
    /// <summary>에디터에서는 AppConfig에서 고른 값을 쓴다.</summary>
    public sealed class EditorDevice : IDevice
    {
        private readonly AppConfig _config;

        public EditorDevice(AppConfig config) => _config = config;

        public bool IsDark => _config.PreviewsDark;
        public bool IsCalm => _config.PreviewsCalm;
        public float KeyboardHeight => 0f;

        public Task<bool> AllowCameraAsync() => CameraPermission.AskAsync();

        public Task<bool> AllowLocationAsync() => Task.FromResult(true);

        public void OpenSettings() => Debug.Log("[네모냥이] 폰에서는 여기서 설정 앱이 열려요.");

        public void Leave() => Debug.Log("[네모냥이] 안드로이드에서는 여기서 앱이 뒤로 내려가요.");
    }
}
