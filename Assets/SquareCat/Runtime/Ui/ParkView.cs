using System;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>첫 화면. 뒤에 공원이 보이고, 고양이를 누르면 반응한다.</summary>
    public sealed class ParkView : AppView
    {
        private const int SamplesAtOnce = 3;

        private readonly ParkController _park;
        private readonly ParkResidents _residents;
        private readonly Label _count;
        private readonly VisualElement _empty, _nameTag;
        private readonly Label _name;
        private CatRecord _selected;

        public ParkView(
            ParkController park, ParkResidents residents,
            Action onCamera, Action onCollection, Action<CatRecord> onDetail)
        {
            _park = park;
            _residents = residents;
            _count = Ui.Text("", "chip");
            _name = Ui.Text("", "name-tag__name");
            _nameTag = Ui.Box("name-tag").Holding(
                _name, Ui.Button(Texts.More, () => onDetail(_selected), "button--small"));
            _empty = Ui.Box("park__empty").Holding(
                Ui.Text(Texts.ParkEmptyTitle, "title"), Ui.Text(Texts.ParkEmptyBody, "body"));
            if (Debug.isDebugBuild) _empty.Add(Ui.Button(Texts.AddSamples, AddSamples, "button--small"));

            this.With("park").Holding(
                Ui.Box("park__top").Holding(_count),
                _empty,
                Ui.Box("park__bottom").Holding(
                    _nameTag,
                    Ui.Box("park__buttons").Holding(
                        Ui.Button(Texts.OpenCollection, onCollection, "park__collection"),
                        Ui.Button(Texts.OpenCamera, onCamera, "button--main", "park__camera"))));
            RegisterCallback<PointerDownEvent>(OnPointerDown);
            Refresh();
        }

        public override void Tick() => Refresh();

        private void Refresh()
        {
            int count = _residents.Count;
            _count.text = Texts.ParkCount(count);
            _count.Show(count > 0);
            _empty.Show(count == 0);

            _selected = _park.Selected != null ? _residents.RecordOf(_park.Selected) : null;
            _nameTag.Show(_selected != null);
            if (_selected != null) _name.text = _selected.Name;
        }

        /// <summary>버튼이 아닌 곳을 눌렀을 때만 공원에 전한다.</summary>
        private void OnPointerDown(PointerDownEvent pressed)
        {
            if (pressed.target is Button) return;
            // 화면 요소는 왼쪽 위부터, 카메라는 왼쪽 아래부터 잰다.
            var whole = panel.visualTree.layout;
            _park.TapAt(new Vector2(
                pressed.position.x / whole.width * Screen.width,
                (1f - pressed.position.y / whole.height) * Screen.height));
        }

        private void AddSamples()
        {
            for (int i = 0; i < SamplesAtOnce; i++) _park.AddSample();
        }
    }
}
