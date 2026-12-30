using System;
using SquareCat.Core;

namespace SquareCat
{
    /// <summary>사진에서 고양이를 찾지 못했다.</summary>
    public sealed class NoCatView : AppView
    {
        public NoCatView(Action onPickAnother, Action onPark) => this.With("page").Holding(
            Ui.Header(Texts.PhotoCheck, onPark),
            Ui.Box("no-cat__room").Holding(Ui.Box("no-cat__spot").Holding(Ui.Icon("cat"))),
            Ui.Title(Texts.NoCatTitle, "no-cat__title"),
            Ui.Text(Texts.NoCatBody, "no-cat__body"),
            Ui.Box("spring"),
            Ui.MainButton(Texts.PickAnother, onPickAnother, "gallery"),
            Ui.QuietButton(Texts.BackToPark, onPark));
    }
}
