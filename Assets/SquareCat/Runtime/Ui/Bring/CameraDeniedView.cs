using System;
using SquareCat.Core;

namespace SquareCat
{
    /// <summary>카메라를 허락하지 않았거나 카메라가 없다.</summary>
    public sealed class CameraDeniedView : AppView
    {
        public CameraDeniedView(Action onSettings, Action onPick, Action onClose) => this.With("page", "dark-page").Holding(
            Ui.SquareButton("close", onClose),
            Ui.Box("denied__middle").Holding(
                Ui.Box("denied__spot").Holding(Ui.Icon("camera")),
                Ui.Title(Texts.CameraDeniedTitle, "denied__title"),
                Ui.Text(Texts.CameraDeniedBody, "denied__body")),
            Ui.MainButton(Texts.OpenSettings, onSettings),
            Ui.SoftButton(Texts.PickPhoto, onPick, "gallery"));
    }
}
