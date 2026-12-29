using System;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>이름, 체형, 만난 곳을 고친다.</summary>
    public sealed class EditSheet : BottomSheet
    {
        public EditSheet(CatRecord cat, CatLibrary library, Material surface, Action onSaved, Action onClose) : base(onClose)
        {
            var form = new CatForm(cat, surface);
            Fill(
                Ui.Title(Texts.Edit, "wait__title"),
                form,
                Ui.MainButton(Texts.Save, () =>
                {
                    form.SaveTo(library);
                    onSaved();
                }).With("wait__ready"));
        }
    }
}
