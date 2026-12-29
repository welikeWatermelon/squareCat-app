using System;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>글자를 한 줄 적는 칸.</summary>
    public sealed class TextBox : VisualElement
    {
        private readonly TextField _field;

        /// <param name="showsCount">오른쪽에 적은 글자 수를 보여 줄지.</param>
        public TextBox(string text, string placeholder, int maxLength, bool showsCount = false)
        {
            this.With("text-box");
            _field = new TextField { maxLength = maxLength, value = text }.With("text-box__field");
            _field.textEdition.placeholder = placeholder;
            _field.textEdition.hidePlaceholderOnFocus = false;
            _field.textEdition.hideMobileInput = true; // 글자판 위에 입력 줄이 하나 더 생기지 않게 한다.
            _field.RegisterCallback<FocusInEvent>(_ => AddToClassList("text-box--focused"));
            _field.RegisterCallback<FocusOutEvent>(_ => RemoveFromClassList("text-box--focused"));
            Add(_field);
            if (!showsCount) return;

            var count = Ui.Text("", "text-box__count").Untouchable();
            void Count(string value) => count.text = $"{value.Length}/{maxLength}";
            Count(text);
            _field.RegisterValueChangedCallback(change => Count(change.newValue));
            Add(count);
        }

        public string Text => _field.value;
    }
}
