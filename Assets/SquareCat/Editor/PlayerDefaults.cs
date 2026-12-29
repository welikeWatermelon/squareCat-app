using UnityEditor;

namespace SquareCat.EditorTools
{
    /// <summary>앱 이름과 아이폰 설정. 권한을 왜 쓰는지 적지 않으면 아이폰에서 앱이 바로 꺼진다.</summary>
    public static class PlayerDefaults
    {
        private const string AppName = "네모냥이";
        private const string OldestIos = "17.0"; // 누끼(VNGenerateForegroundInstanceMaskRequest)가 되는 첫 버전
        private const string CameraReason = "길에서 만난 고양이를 찍을 때 써요.";
        private const string LocationReason = "고양이를 만난 곳을 이 폰에 저장할 때 써요.";

        public static void Apply()
        {
            PlayerSettings.productName = AppName;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.iOS.targetOSVersionString = OldestIos;
            PlayerSettings.iOS.cameraUsageDescription = CameraReason;
            PlayerSettings.iOS.locationUsageDescription = LocationReason;
            // 내 컴퓨터의 서버(http)는 개발 빌드에서만 부를 수 있고, 출시 빌드는 https만 쓴다.
            PlayerSettings.insecureHttpOption = InsecureHttpOption.DevelopmentOnly;
        }
    }
}
