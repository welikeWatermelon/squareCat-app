#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace SquareCat
{
    /// <summary>짝이 되는 코드는 Plugins/iOS/SquareCatDevice.mm이다.</summary>
    public sealed class IosPhoneSettings : IPhoneSettings
    {
        [DllImport("__Internal")]
        private static extern int SquareCat_IsDark();

        [DllImport("__Internal")]
        private static extern int SquareCat_IsCalm();

        [DllImport("__Internal")]
        private static extern void SquareCat_OpenSettings();

        public bool IsDark => SquareCat_IsDark() != 0;
        public bool IsCalm => SquareCat_IsCalm() != 0;

        public void Open() => SquareCat_OpenSettings();
    }
}
#endif
