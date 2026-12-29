using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace SquareCat.EditorTools
{
    /// <summary>앱 장면과 필요한 설정 파일을 만들어 주는 메뉴. 손으로 배치할 것이 없다.</summary>
    public static class AppSceneBuilder
    {
        private const string Root = "Assets/SquareCat", Folder = Root + "/Generated";
        private const string ScenePath = Folder + "/App.unity", ConfigPath = Folder + "/AppConfig.asset";
        private const string MaterialPath = Folder + "/CatSurface.mat";
        private const string PanelPath = Folder + "/Panel.asset", ThemePath = Folder + "/Theme.tss";
        private const string StylePath = Root + "/Runtime/Ui/App.uss";
        private const string FontPath = Root + "/Runtime/Ui/Fonts/GothicA1-Regular.ttf";
        private static readonly Vector2Int ReferenceScreen = new Vector2Int(390, 844);

        [MenuItem("네모냥이/앱 장면 만들기")]
        private static void BuildFromMenu()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) Build();
        }

        /// <summary>창을 띄우지 않으므로 CLI에서도 부를 수 있다. 다시 눌러도 서버 주소는 남는다.</summary>
        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder(Root, "Generated");
            var config = Config();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var app = new GameObject("App").AddComponent<AppController>();
            app.Connect(config, NewCamera());
            NewSun();
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.56f, 0.60f, 0.64f);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            PlayerDefaults.Apply();
            AssetDatabase.SaveAssets();
            Selection.activeObject = config;
            Debug.Log("[네모냥이] 앱 장면을 만들었어요: " + ScenePath + " — 이제 Play를 누르세요.");
        }

        private static Camera NewCamera()
        {
            var camera = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
            camera.fieldOfView = 36f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.70f, 0.84f, 0.88f);
            return camera;
        }

        private static void NewSun()
        {
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.3f;
            sun.color = new Color(1f, 0.96f, 0.88f);
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(52f, -34f, 0f);
        }

        private static AppConfig Config()
        {
            var config = LoadOrCreate<AppConfig>(ConfigPath);
            config.Connect(
                SurfaceMaterial(),
                Panel(),
                AssetDatabase.LoadAssetAtPath<StyleSheet>(StylePath),
                AssetDatabase.LoadAssetAtPath<Font>(FontPath));
            EditorUtility.SetDirty(config);
            return config;
        }

        private static PanelSettings Panel()
        {
            if (!File.Exists(ThemePath))
            {
                File.WriteAllText(ThemePath, "@import url(\"unity-theme://default\");\n");
                AssetDatabase.ImportAsset(ThemePath);
            }
            var panel = LoadOrCreate<PanelSettings>(PanelPath);
            panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ThemePath);
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = ReferenceScreen;
            panel.match = 0f; // 폰 너비에 맞춘다.
            EditorUtility.SetDirty(panel);
            return panel;
        }

        /// <summary>재질을 파일로 저장해 둬야 아이폰 빌드에 셰이더가 함께 들어간다.</summary>
        private static Material SurfaceMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material != null) return material;

            bool urp = GraphicsSettings.currentRenderPipeline != null;
            var shader = Shader.Find(urp ? "Universal Render Pipeline/Lit" : "Standard");
            material = new Material(shader) { color = Color.white };
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.15f); // 무광
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", 0.15f);
            AssetDatabase.CreateAsset(material, MaterialPath);
            return material;
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
