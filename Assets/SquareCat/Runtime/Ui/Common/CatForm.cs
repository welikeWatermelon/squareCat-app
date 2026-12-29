using System;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>이름, 체형, 만난 곳을 적는 칸. 빔을 기다릴 때와 나중에 고칠 때 함께 쓴다.</summary>
    public sealed class CatForm : VisualElement
    {
        private readonly CatRecord _cat;
        private readonly TextBox _name;
        private readonly BodyPicker _body;

        public CatForm(CatRecord cat, Material surface, Action<BodyType> onBodyChanged = null)
        {
            _cat = cat;
            // 아직 이름을 짓지 않았으면 칸을 비워 둔다. 비운 채로 두면 같은 이름으로 저장된다.
            string name = cat.Name == Texts.DefaultCatName ? "" : cat.Name;
            _name = new TextBox(name, Texts.DefaultCatName, CatLibrary.MaxNameLength, showsCount: true);
            _body = new BodyPicker(cat.Body, surface, onBodyChanged);
            Place = new PlaceField(cat);
            this.Holding(
                Ui.Text(Texts.NameLabel, "field-label"), _name,
                Ui.Text(Texts.BodyLabel, "field-label"), _body,
                Place);
        }

        public PlaceField Place { get; }

        public void SaveTo(CatLibrary library) => library.Edit(_cat, _name.Text, Place.Place, _body.Body);
    }
}
