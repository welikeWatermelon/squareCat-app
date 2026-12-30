using System.IO;
using System.Linq;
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
        public const string ScenePath = Folder + "/App.unity";

        private const string Root = "Assets/SquareCat", Folder = Root + "/Generated";
        private const string ConfigPath = Folder + "/AppConfig.asset";
        private const string SurfacePath = Folder + "/Surface.mat", GlowPath = Folder + "/Glow.mat";
        private const string PanelPath = Folder + "/Panel.asset", ThemePath = Folder + "/Theme.tss";
        private const string UiFolder = Root + "/Runtime/Ui";

        /// <summary>뒤에 있는 것이 앞의 것을 덮어쓴다.</summary>
        private static readonly string[] Styles = { "Theme", "Components", "Screens" };
        private static readonly string[] Licenses = { "OFL-Jua", "OFL-NotoSansKR" };
        private const float Matte = 0.1f;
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
            app.Connect(config, NewCamera(), new GameObject("Sun").AddComponent<Light>());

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
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            return camera;
        }

        private static AppConfig Config()
        {
            var config = LoadOrCreate<AppConfig>(ConfigPath);
            config.Connect(new AppConfig.AppAssets
            {
                Surface = SurfaceMaterial(),
                Glow = LoadOrCreateMaterial(GlowPath, Surfaces.GlowShader),
                Panel = Panel(),
                Styles = Styles.Select(name => Load<StyleSheet>($"{UiFolder}/Styles/{name}.uss")).ToArray(),
                SpareFont = Load<Font>($"{UiFolder}/Fonts/NotoSansKR-Medium.ttf"),
                Licenses = Licenses.Select(name => Load<TextAsset>($"{UiFolder}/Fonts/{name}.txt")).ToArray(),
            });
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

        private static Material SurfaceMaterial()
        {
            bool urp = GraphicsSettings.currentRenderPipeline != null;
            var material = LoadOrCreateMaterial(SurfacePath, urp ? "Universal Render Pipeline/Lit" : "Standard");
            foreach (string name in new[] { "_Smoothness", "_Glossiness" })
                if (material.HasProperty(name)) material.SetFloat(name, Matte);
            return material;
        }

        /// <summary>재질을 파일로 저장해 둬야 폰 빌드에 셰이더가 함께 들어간다.</summary>
        private static Material LoadOrCreateMaterial(string path, string shader)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            material = new Material(Shader.Find(shader)) { color = Color.white };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static T Load<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null) throw new FileNotFoundException("[네모냥이] 파일이 없어요: " + path);
            return asset;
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
