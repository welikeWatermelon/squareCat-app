#if UNITY_IOS
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

namespace SquareCat.EditorTools
{
    /// <summary>Unity가 만든 Xcode 프로젝트에 사진첩과 누끼 코드가 쓰는 프레임워크를 더한다.</summary>
    public static class IosBuildSettings
    {
        private const string PhotosCode = "Libraries/SquareCat/Plugins/iOS/SquareCatPhotos.mm";

        private static readonly string[] Frameworks =
        {
            "CoreVideo.framework", "ImageIO.framework", "PhotosUI.framework", "UniformTypeIdentifiers.framework",
            "Vision.framework",
        };

        [PostProcessBuild]
        public static void Apply(BuildTarget target, string buildPath)
        {
            if (target != BuildTarget.iOS) return;
            string path = PBXProject.GetPBXProjectPath(buildPath);
            var project = new PBXProject();
            project.ReadFromFile(path);

            string framework = project.GetUnityFrameworkTargetGuid();
            foreach (string name in Frameworks) project.AddFrameworkToProject(framework, name, false);
            string photos = project.FindFileGuidByProjectPath(PhotosCode);
            project.SetCompileFlagsForFile(framework, photos, new List<string> { "-fobjc-arc" });
            project.WriteToFile(path);
        }
    }
}
#endif
