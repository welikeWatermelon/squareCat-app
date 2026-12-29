using System;
using SquareCat.Core;

namespace SquareCat
{
    /// <summary>오늘 쓸 빔을 다 썼다. 사진은 골라 둘 수 있다.</summary>
    public sealed class LimitSheet : BottomSheet
    {
        public LimitSheet(int dailyLimit, Action onKeepPhoto, Action onClose) : base(onClose) => Fill(
            Ui.Title(Texts.LimitTitle(dailyLimit), "sheet__title"),
            Ui.Text(Texts.LimitBody(dailyLimit), "sheet__body"),
            Ui.Text(Texts.BeamsLeft(0), "badge", "badge--danger", "sheet__badge"),
            Ui.SoftButton(Texts.KeepPhoto, onKeepPhoto, "gallery"),
            Ui.QuietButton(Texts.Close, onClose));
    }
}
