using UnityEngine;

namespace SquareCat
{
    /// <summary>에디터에서는 AppConfig에서 고른 값을 쓴다.</summary>
    public sealed class EditorPhoneSettings : IPhoneSettings
    {
        private readonly AppConfig _config;

        public EditorPhoneSettings(AppConfig config) => _config = config;

        public bool IsDark => _config.PreviewsDark;
        public bool IsCalm => _config.PreviewsCalm;

        public void Open() => Debug.Log("[네모냥이] 아이폰에서는 여기서 설정 앱이 열려요.");
    }
}
