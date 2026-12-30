using UnityEngine;
using UnityEngine.Rendering;

namespace SquareCat
{
    /// <summary>모든 물체가 색만 바꿔 쓰는 기본 재질.</summary>
    public static class Surfaces
    {
        /// <summary>장면에 재질이 연결되지 않은 테스트에서 쓴다. 앱은 파일로 저장한 재질을 쓴다.</summary>
        public static Material CreateDefault()
        {
            var pipeline = GraphicsSettings.currentRenderPipeline;
            if (pipeline != null && pipeline.defaultMaterial != null) return new Material(pipeline.defaultMaterial);
            return new Material(Shader.Find(pipeline != null ? "Universal Render Pipeline/Lit" : "Standard"));
        }

        /// <summary>빛을 받지 않고 제 색으로 보이는 재질의 셰이더 이름.</summary>
        public static string GlowShader => GraphicsSettings.currentRenderPipeline != null
            ? "Universal Render Pipeline/Unlit"
            : "Unlit/Color";
    }
}
