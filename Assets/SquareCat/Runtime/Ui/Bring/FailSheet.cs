using System;
using SquareCat.Core;

namespace SquareCat
{
    /// <summary>변신시키지 못했다. 고양이는 '빔 대기'로 남아 있다.</summary>
    public sealed class FailSheet : BottomSheet
    {
        public FailSheet(string reason, string catName, Action onAgain, Action onLater) : base(null)
        {
            this.With("overlay--clear");
            Fill(
                Ui.Box("fail__spot").Holding(Ui.Icon("warn")),
                Ui.Title(Texts.FailTitle, "sheet__title"),
                Ui.Text(Texts.FailBody(reason, catName), "sheet__body", "fail__body"),
                Ui.MainButton(Texts.ShootAgain, onAgain, "beam"),
                Ui.SoftButton(Texts.Later, onLater));
        }
    }
}
