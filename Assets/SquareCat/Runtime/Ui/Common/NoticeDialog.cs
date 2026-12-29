using SquareCat.Core;

namespace SquareCat
{
    /// <summary>한 가지를 알리고 닫는다.</summary>
    public sealed class NoticeDialog : Overlay
    {
        public NoticeDialog(string text)
        {
            this.With("overlay--center").Holding(Ui.Box("dialog").Holding(
                Ui.Text(text, "dialog__body"),
                Ui.SoftButton(Texts.Close, Close)));
            ListenOutside();
        }

        protected override void OnTapOutside() => Close();
    }
}
