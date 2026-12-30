using UnityEditor;
using UnityEditor.Build;

namespace SquareCat.EditorTools
{
    /// <summary>앱 이름과 폰마다 다른 설정. 권한을 왜 쓰는지 적지 않으면 아이폰에서 앱이 바로 꺼진다.</summary>
    public static class PlayerDefaults
    {
        private const string AppName = "네모냥이";
        private const string OldestIos = "17.0"; // 누끼(VNGenerateForegroundInstanceMaskRequest)가 되는 첫 버전
        private const string CameraReason = "길에서 만난 고양이를 찍을 때 써요.";
        private const string LocationReason = "고양이를 만난 곳을 이 폰에 저장할 때 써요.";

        /// <summary>Google Play에 한 번 올리면 바꿀 수 없다.</summary>
        private const string AndroidId = "com.welikewatermelon.nemonyang";
        private const AndroidSdkVersions OldestAndroid = AndroidSdkVersions.AndroidApiLevel28; // HEIC 사진을 열 수 있는 첫 버전

        public static void Apply()
        {
            PlayerSettings.productName = AppName;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            // 내 컴퓨터의 서버(http)는 개발 빌드에서만 부를 수 있고, 출시 빌드는 https만 쓴다.
            PlayerSettings.insecureHttpOption = InsecureHttpOption.DevelopmentOnly;
            ApplyIos();
            ApplyAndroid();
        }

        private static void ApplyIos()
        {
            PlayerSettings.iOS.targetOSVersionString = OldestIos;
            PlayerSettings.iOS.cameraUsageDescription = CameraReason;
            PlayerSettings.iOS.locationUsageDescription = LocationReason;
        }

        private static void ApplyAndroid()
        {
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, AndroidId);
            PlayerSettings.Android.minSdkVersion = OldestAndroid;
            // Google Play는 64비트 앱만 받는다. ARM64는 IL2CPP로만 만들 수 있다.
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        }
    }
}
