using System;
using SquareCat.Core;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>화면을 덮고 한 번 더 묻는다.</summary>
    public sealed class ConfirmDialog : VisualElement
    {
        public ConfirmDialog(string title, string body, string yes, bool isDangerous, Action onYes)
        {
            this.With("dialog").Holding(
                Ui.Box("dialog__card").Holding(
                    Ui.Text(title, "title"),
                    Ui.Text(body, "body"),
                    Ui.Button(yes, () => Answer(onYes), isDangerous ? "button--danger" : "button--main"),
                    Ui.Button(Texts.Cancel, () => Answer(null), "button--quiet")));
        }

        private void Answer(Action action)
        {
            RemoveFromHierarchy();
            action?.Invoke();
        }
    }
}
