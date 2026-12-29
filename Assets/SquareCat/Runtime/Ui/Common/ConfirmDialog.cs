using System;
using SquareCat.Core;

namespace SquareCat
{
    /// <summary>되돌릴 수 없는 일을 하기 전에 한 번 더 묻는다.</summary>
    public sealed class ConfirmDialog : Overlay
    {
        public ConfirmDialog(string title, string body, string yes, Action onYes)
        {
            this.With("overlay--center").Holding(Ui.Box("dialog").Holding(
                Ui.Title(title, "dialog__title"),
                Ui.Text(body, "dialog__body"),
                Ui.DangerButton(yes, () => Answer(onYes)),
                Ui.SoftButton(Texts.Keep, Close)));
            ListenOutside();
        }

        protected override void OnTapOutside() => Close();

        private void Answer(Action action)
        {
            Close();
            action();
        }
    }
}
