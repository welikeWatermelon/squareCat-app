using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>남는 자리 안에서 비율을 지키며 가장 크게 놓는다.</summary>
    public sealed class AspectBox : VisualElement
    {
        /// <param name="aspect">너비 ÷ 높이.</param>
        public AspectBox(float aspect, VisualElement content, params string[] classes)
        {
            this.With("aspect-box").With(classes).Holding(content);
            RegisterCallback<GeometryChangedEvent>(_ =>
            {
                float width = Mathf.Min(contentRect.width, contentRect.height * aspect);
                style.maxHeight = contentRect.width / aspect; // 남는 자리는 아래에 있는 것이 쓴다.
                content.style.width = width;
                content.style.height = width / aspect;
            });
        }
    }
}
