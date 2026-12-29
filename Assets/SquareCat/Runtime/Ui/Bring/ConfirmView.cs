using System;
using SquareCat.Core;

namespace SquareCat
{
    /// <summary>누끼가 잘 됐는지 확인하고 빔을 쏜다.</summary>
    public sealed class ConfirmView : AppView
    {
        /// <param name="remaining">오늘 남은 빔. 모르면 null.</param>
        public ConfirmView(CatPhoto photo, int? remaining, Action onShoot, Action onPickAnother, Action onBack) =>
            this.With("page").Holding(
                Ui.Header(Texts.ConfirmTitle, onBack),
                new AspectBox(PhotoStudio.PreviewAspect, new PictureView(photo.Preview, "confirm__picture"), "confirm__room"),
                Ui.Text(
                    remaining is int left ? Texts.ConfirmBody + "\n" + Texts.BeamsLeft(left) : Texts.ConfirmBody,
                    "confirm__body"),
                Ui.Box("spring"),
                Ui.MainButton(Texts.Shoot, onShoot, "beam"),
                Ui.QuietButton(Texts.PickAnother, onPickAnother));
    }
}
