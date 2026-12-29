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
    }
}
