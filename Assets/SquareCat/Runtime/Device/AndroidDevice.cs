#if UNITY_ANDROID && !UNITY_EDITOR
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Android;

namespace SquareCat
{
    /// <summary>짝이 되는 코드는 Plugins/Android/SquareCat.androidlib의 Device.java이다.</summary>
    public sealed class AndroidDevice : IDevice
    {
        private readonly AndroidJavaClass _device = new AndroidJavaClass("com.squarecat.phone.Device");

        public bool IsDark => _device.CallStatic<bool>("isDark", AndroidApplication.currentActivity);
        public bool IsCalm => _device.CallStatic<bool>("isCalm");
        public float KeyboardHeight => TouchScreenKeyboard.visible
            ? _device.CallStatic<int>("keyboardHeight", AndroidApplication.currentActivity)
            : 0f;

        public Task<bool> AllowCameraAsync() => AskAsync(Permission.Camera);

        /// <summary>'대략적인 위치'만 허락해도 된다. 둘을 함께 물어야 정확한 위치를 고를 수 있다.</summary>
        public Task<bool> AllowLocationAsync() => AskAsync(Permission.FineLocation, Permission.CoarseLocation);

        public void OpenSettings() => _device.CallStatic("openSettings", AndroidApplication.currentActivity);

        public void Leave() => _device.CallStatic("leave", AndroidApplication.currentActivity);

        /// <summary>하나라도 허락하면 true.</summary>
        private static Task<bool> AskAsync(params string[] permissions)
        {
            if (permissions.Any(Permission.HasUserAuthorizedPermission)) return Task.FromResult(true);

            var asking = new TaskCompletionSource<bool>();
            int unanswered = permissions.Length;
            void Refuse(string permission)
            {
                if (--unanswered == 0) asking.TrySetResult(false);
            }
            var callbacks = new PermissionCallbacks();
            callbacks.PermissionGranted += _ => asking.TrySetResult(true);
            callbacks.PermissionDenied += Refuse;
            callbacks.PermissionRequestDismissed += Refuse;
            Permission.RequestUserPermissions(permissions, callbacks);
            return asking.Task;
        }
    }
}
#endif
