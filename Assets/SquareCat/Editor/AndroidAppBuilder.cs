using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SquareCat.EditorTools
{
    /// <summary>안드로이드 폰에 바로 깔아 볼 수 있는 시험용 앱(APK)을 만드는 메뉴.</summary>
    public static class AndroidAppBuilder
    {
        /// <summary>저장소 옆의 폴더. 만든 앱은 커밋하지 않는다.</summary>
        private const string Output = "../android-app/nemonyang.apk";

        [MenuItem("네모냥이/안드로이드 앱(APK) 만들기")]
        private static void BuildFromMenu()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                EditorUtility.DisplayDialog(
                    "네모냥이", "Unity Hub에서 이 에디터에 Android Build Support를 먼저 설치해 주세요.", "확인");
                return;
            }
            if (Build()) EditorUtility.RevealInFinder(Path.GetFullPath(Output));
        }

        /// <summary>창을 띄우지 않으므로 CLI에서도 부를 수 있다. 장면을 먼저 만들어 둬야 한다.</summary>
        public static bool Build()
        {
            string path = Path.GetFullPath(Output);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            PlayerDefaults.Apply();
            EditorUserBuildSettings.buildAppBundle = false;
            var summary = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { AppSceneBuilder.ScenePath },
                locationPathName = path,
                targetGroup = BuildTargetGroup.Android,
                target = BuildTarget.Android,
                options = BuildOptions.Development,
            }).summary;

            bool isDone = summary.result == BuildResult.Succeeded;
            if (isDone) Debug.Log("[네모냥이] 안드로이드 앱을 만들었어요: " + path);
            else Debug.LogError("[네모냥이] 안드로이드 앱을 만들지 못했어요. 위의 빨간 오류를 확인해 주세요.");
            return isDone;
        }
    }
}
