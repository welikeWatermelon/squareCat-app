using System;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>화면 조각을 짧게 만드는 도우미. 모양은 App.uss가 정한다.</summary>
    public static class Ui
    {
        public static VisualElement Box(params string[] classes) => new VisualElement().With(classes);

        public static Label Text(string text, params string[] classes) => new Label(text).With("text").With(classes);

        public static Button Button(string text, Action onClick, params string[] classes) =>
            Block(text, onClick, "button").With(classes);

        /// <summary>모양이 없는 버튼. 안에 다른 것을 넣을 때 쓴다.</summary>
        public static Button Block(string text, Action onClick, params string[] classes)
        {
            var button = new Button(onClick) { text = text }.With(classes);
            // Unity 기본 버튼 모양이 누를 때마다 우리 색을 덮는다.
            button.RemoveFromClassList(UnityEngine.UIElements.Button.ussClassName);
            return button;
        }

        public static T With<T>(this T element, params string[] classes) where T : VisualElement
        {
            foreach (string name in classes) element.AddToClassList(name);
            return element;
        }

        public static T Holding<T>(this T element, params VisualElement[] children) where T : VisualElement
        {
            foreach (var child in children) element.Add(child);
            return element;
        }

        public static void Show(this VisualElement element, bool visible) =>
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;

        /// <summary>위쪽 줄: 뒤로 가기와 제목.</summary>
        public static VisualElement Header(string title, string back, Action onBack) =>
            Box("header").Holding(
                Button(back, onBack, "button--quiet"), Text(title, "header__title"), Box("header__side"));
    }
}
