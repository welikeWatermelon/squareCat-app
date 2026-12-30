using System;
using SquareCat.Core;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>어디에서 고양이를 데려올지 고른다. 찍어 둔 사진이 첫째다.</summary>
    public sealed class BringSheet : BottomSheet
    {
        private readonly Label _remaining;

        public BringSheet(Action onPick, Action onCamera, Action onClose) : base(onClose)
        {
            _remaining = Ui.Text("", "badge", "sheet__badge");
            Fill(
                Ui.Title(Texts.BringTitle, "sheet__title"),
                _remaining,
                NewChoice("gallery", Texts.PickPhoto, Texts.PickPhotoNote, onPick, "choice--main"),
                NewChoice("camera", Texts.TakePhoto, Texts.TakePhotoNote, onCamera, "choice--soft"),
                Ui.QuietButton(Texts.Close, onClose));
        }

        /// <param name="count">서버에 묻지 못했으면 null.</param>
        public void SetRemaining(int? count)
        {
            _remaining.text = count is int left ? Texts.CanBring(left) : "";
            _remaining.style.visibility = count.HasValue ? Visibility.Visible : Visibility.Hidden;
        }

        private static Button NewChoice(string icon, string name, string note, Action onClick, string kind) =>
            Ui.Press(onClick, "choice", kind).Holding(
                Ui.Box("choice__spot").Holding(Ui.Icon(icon)),
                Ui.Box("choice__text").Holding(Ui.Title(name, "choice__name"), Ui.Text(note, "choice__note")),
                Ui.Icon("chev"));
    }
}
