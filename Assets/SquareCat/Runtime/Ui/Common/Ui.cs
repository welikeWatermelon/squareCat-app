using System;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>화면 조각을 짧게 만드는 도우미. 모양은 Styles 폴더의 uss가 정한다.</summary>
    public static class Ui
    {
        public static VisualElement Box(params string[] classes) => new VisualElement().With(classes);

        /// <summary>본문 글자.</summary>
        public static Label Text(string text, params string[] classes) => new Label(text).With("text").With(classes);

        /// <summary>제목과 이름에 쓰는 글자.</summary>
        public static Label Title(string text, params string[] classes) => new Label(text).With("title").With(classes);

        /// <param name="name">Icons 폴더의 파일 이름.</param>
        public static VisualElement Icon(string name, params string[] classes) =>
            Box("icon", "icon--" + name).With(classes);

        /// <summary>한 화면에서 가장 중요한 일. 화면마다 하나만 둔다.</summary>
        public static Button MainButton(string text, Action onClick, string icon = null) =>
            Button(text, onClick, icon, "button--main");

        public static Button SoftButton(string text, Action onClick, string icon = null) =>
            Button(text, onClick, icon, "button--soft");

        public static Button DangerButton(string text, Action onClick) => Button(text, onClick, null, "button--danger");

        /// <summary>바탕이 없는 글자 버튼.</summary>
        public static Button QuietButton(string text, Action onClick) =>
            Press(onClick, "button--quiet").Holding(Text(text, "button__quiet-text"));

        /// <summary>아이콘만 있는 네모 버튼.</summary>
        public static Button SquareButton(string icon, Action onClick) =>
            Press(onClick, "square-button").Holding(Icon(icon));

        /// <summary>모양이 없는 버튼. 안에 다른 것을 넣을 때 쓴다.</summary>
        public static Button Press(Action onClick, params string[] classes)
        {
            var button = new Button(onClick).With(classes);
            // Unity 기본 버튼 모양이 누를 때마다 우리 색을 덮는다.
            button.RemoveFromClassList(UnityEngine.UIElements.Button.ussClassName);
            return button;
        }

        /// <summary>아래로 단색 그림자가 한 겹 있는 조각. UI Toolkit에는 그림자가 없어서 바탕을 하나 더 깐다.</summary>
        public static VisualElement Raised(VisualElement content, params string[] classes) =>
            Box("raised").With(classes).Holding(content);

        /// <summary>위쪽 줄: 뒤로 가기, 제목, 오른쪽에 놓을 것.</summary>
        public static VisualElement Header(string title, Action onBack, VisualElement side = null)
        {
            var header = Box("header");
            if (onBack != null) header.Add(SquareButton("back", onBack));
            header.Add(Title(title, "header__title"));
            if (side != null) header.Add(side);
            return header;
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

        /// <summary>누르는 것이 이 조각을 지나 뒤에 있는 것에 닿게 한다.</summary>
        public static T Untouchable<T>(this T element) where T : VisualElement
        {
            element.pickingMode = PickingMode.Ignore;
            return element;
        }

        private static Button Button(string text, Action onClick, string icon, string kind)
        {
            var button = Press(onClick, "button", kind);
            if (icon != null) button.Add(Icon(icon));
            button.Add(Title(text, "button__text"));
            return button;
        }
    }
}
