using System;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>얼굴을 그리는 동안 이름과 체형과 만난 곳을 받는다.</summary>
    public sealed class WaitSheet : BottomSheet
    {
        public WaitSheet(CatRecord cat, Material surface, Action<BodyType> onBodyChanged, Action onReady) : base(null)
        {
            this.With("overlay--clear");
            Form = new CatForm(cat, surface, onBodyChanged);
            Fill(Ui.Title(Texts.WaitTitle, "wait__title"), Form, Ui.MainButton(Texts.Ready, onReady).With("wait__ready"));
        }

        public CatForm Form { get; }

        public new void Lower() => base.Lower();
    }
}
