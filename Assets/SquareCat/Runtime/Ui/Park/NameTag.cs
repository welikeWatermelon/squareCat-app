using System;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>고른 고양이 머리 위에 뜨는 이름표. 누르면 상세 화면으로 간다.</summary>
    public sealed class NameTag : VisualElement
    {
        private const float Margin = 16f, Gap = 14f, PointerRoom = 22f;

        private readonly Label _name, _place;
        private readonly VisualElement _pointer;
        private CatRecord _cat;

        public NameTag(Action<CatRecord> onOpen)
        {
            _name = Ui.Title("", "name-tag__name");
            _place = Ui.Text("", "name-tag__place");
            _pointer = Ui.Box("pointer", "name-tag__pointer").Untouchable();
            this.With("name-tag").Holding(
                Ui.Raised(Ui.Press(() => onOpen(_cat), "name-tag__face").Holding(
                    Ui.Box("name-tag__text").Holding(_name, _place), Ui.Icon("chev", "name-tag__chev"))),
                _pointer);
        }

        /// <param name="head">고양이 머리 위의 자리.</param>
        public void Follow(CatRecord cat, Vector2 head, float screenWidth)
        {
            _cat = cat;
            _name.text = cat.Name;
            _place.text = cat.PlaceText;
            _place.Show(cat.PlaceText.Length > 0);

            float width = layout.width, height = layout.height;
            style.opacity = width > 0f ? 1f : 0f; // 크기를 알기 전에는 엉뚱한 자리에 보인다.
            if (!(width > 0f)) return;
            float left = Mathf.Clamp(head.x - width / 2f, Margin, Mathf.Max(Margin, screenWidth - width - Margin));
            style.left = left;
            style.top = head.y - height - Gap;
            _pointer.style.left = Mathf.Clamp(head.x - left, PointerRoom, width - PointerRoom) - 8f;
        }
    }
}
