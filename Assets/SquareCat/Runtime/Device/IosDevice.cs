#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

namespace SquareCat
{
    /// <summary>짝이 되는 코드는 Plugins/iOS/SquareCatDevice.mm이다.</summary>
    public sealed class IosDevice : IDevice
    {
        [DllImport("__Internal")]
        private static extern int SquareCat_IsDark();

        [DllImport("__Internal")]
        private static extern int SquareCat_IsCalm();

        [DllImport("__Internal")]
        private static extern void SquareCat_OpenSettings();

        public bool IsDark => SquareCat_IsDark() != 0;
        public bool IsCalm => SquareCat_IsCalm() != 0;
        public float KeyboardHeight => TouchScreenKeyboard.visible ? TouchScreenKeyboard.area.height : 0f;

        public Task<bool> AllowCameraAsync() => CameraPermission.AskAsync();

        /// <summary>위치를 처음 찾을 때 iOS가 스스로 묻는다.</summary>
        public Task<bool> AllowLocationAsync() => Task.FromResult(true);

        public void OpenSettings() => SquareCat_OpenSettings();

        /// <summary>아이폰에는 뒤로 가기 버튼이 없다.</summary>
        public void Leave() { }
    }
}
#endif
