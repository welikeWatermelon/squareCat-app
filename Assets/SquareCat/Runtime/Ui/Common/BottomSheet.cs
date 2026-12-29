using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>아래에서 올라오는 창.</summary>
    public abstract class BottomSheet : Overlay
    {
        private const float KeyboardGap = 20f;

        private readonly VisualElement _sheet = Ui.Box("sheet");
        private readonly Action _onDismiss;
        private float _keyboard;

        /// <param name="onDismiss">창 바깥을 눌렀을 때. null이면 바깥을 눌러도 닫히지 않는다.</param>
        protected BottomSheet(Action onDismiss)
        {
            _onDismiss = onDismiss;
            _sheet.Add(Ui.Box("sheet__handle"));
            Add(_sheet);
            ListenOutside();
            // 아래에 숨은 자리에서 그려진 다음에 올려야 움직임이 보인다.
            _sheet.schedule.Execute(() => _sheet.AddToClassList("sheet--up")).StartingIn(16);
        }

        public override void Fit(ScreenFit fit)
        {
            _sheet.style.paddingBottom = Mathf.Max(fit.Bottom, fit.IsSmall ? 16f : 26f);
            _keyboard = fit.Keyboard;
        }

        /// <summary>글을 적는 칸이 글자판에 가리지 않게 창을 올린다.</summary>
        public override void Tick()
        {
            float lift = 0f;
            if (_keyboard > 0f && _sheet.focusController?.focusedElement is VisualElement field && _sheet.Contains(field))
            {
                float fieldBottom = layout.height - _sheet.layout.height + field.worldBound.yMax - _sheet.worldBound.yMin;
                lift = Mathf.Max(0f, fieldBottom - (layout.height - _keyboard - KeyboardGap));
            }
            _sheet.style.bottom = lift;
        }

        /// <summary>창을 아래로 내린다. 다 내려가도 지우지는 않는다.</summary>
        protected void Lower() => _sheet.RemoveFromClassList("sheet--up");

        protected void Fill(params VisualElement[] children) => _sheet.Holding(children);

        protected override void OnTapOutside() => _onDismiss?.Invoke();
    }
}
