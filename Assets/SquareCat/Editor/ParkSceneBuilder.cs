using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace SquareCat.EditorTools
{
    /// <summary>실험용 공원 장면을 만들어 주는 메뉴. 손으로 배치할 것이 없다.</summary>
    public static class ParkSceneBuilder
    {
        private const string AppName = "네모냥이";
        private const string Folder = "Assets/SquareCat/Generated";
        private const string ScenePath = Folder + "/Park.unity";
        private const string MaterialPath = Folder + "/CatSurface.mat";

        [MenuItem("네모냥이/실험 공원 만들기")]
        private static void BuildFromMenu()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) Build();
        }

        /// <summary>창을 띄우지 않으므로 CLI에서도 부를 수 있다.</summary>
        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/SquareCat", "Generated");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camera = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
            camera.fieldOfView = 36f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.70f, 0.84f, 0.88f);
            camera.transform.SetPositionAndRotation(new Vector3(0f, 11f, -10f), Quaternion.Euler(48f, 0f, 0f));

            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.3f;
            sun.color = new Color(1f, 0.96f, 0.88f);
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(52f, -34f, 0f);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.56f, 0.60f, 0.64f);

            var park = new GameObject("Park").AddComponent<ParkController>();
            park.Configure(SurfaceMaterial(), camera);
            EditorUtility.SetDirty(park);

            PlayerSettings.productName = AppName;
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[네모냥이] 실험 공원을 만들었어요: " + ScenePath + " — 이제 Play를 누르세요.");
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
    }
}
