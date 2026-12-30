using SquareCat.Core;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>사진 보냄 → 얼굴 그리는 중 → 칠 입히기.</summary>
    public sealed class StepStrip : VisualElement
    {
        public StepStrip()
        {
            this.With("steps").Untouchable();
            foreach (string name in Texts.Steps)
                Add(Ui.Box("step").Untouchable().Holding(
                    Ui.Box("step__spot").Holding(Ui.Icon("check"), Ui.Box("step__dot")), Ui.Text(name, "step__name")));
        }

        /// <param name="current">지금 하는 일의 순서.</param>
        public void Set(int current, bool isBlocked = false)
        {
            for (int i = 0; i < childCount; i++)
            {
                this[i].EnableInClassList("step--done", i < current);
                this[i].EnableInClassList("step--current", i == current);
                this[i].EnableInClassList("step--blocked", i == current && isBlocked);
            }
        }
    }
}
