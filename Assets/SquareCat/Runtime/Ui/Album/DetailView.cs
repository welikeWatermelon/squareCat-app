using System;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>고양이 한 마리의 기록. 아직 빔을 기다리는 고양이도 여기서 본다.</summary>
    public sealed class DetailView : AppView
    {
        private readonly CatRecord _cat;
        private readonly Material _surface;
        private readonly bool _isDark;
        private readonly VisualElement _stage = Ui.Box("detail__stage"), _facts = Ui.Box("facts");
        private readonly Label _title;
        private MapCard _map;
        private CatPortrait _portrait;

        /// <param name="library">그림을 읽는 데만 쓴다.</param>
        /// <param name="maps">null이면 지도 대신 만난 곳을 글로 보여 준다.</param>
        /// <param name="onMain">공원에 살면 '공원에서 보기', 기다리는 중이면 '빔 쏘기'.</param>
        public DetailView(
            CatRecord cat, CatLibrary library, IMapPainter maps, Material surface, bool isDark,
            Action onBack, Action onDelete, Action onEdit, Action onMain)
        {
            _cat = cat;
            _surface = surface;
            _isDark = isDark;
            byte[] sticker = library.LoadImage(cat, CatImage.Sticker);
            var header = Ui.Header(cat.Name, onBack, Ui.SquareButton("trash", onDelete));
            _title = header.Q<Label>();
            var body = new ScrollView().With("detail__body").Holding(_stage);
            body.verticalScrollerVisibility = ScrollerVisibility.Hidden;

            if (cat.IsAdopted) _stage.Add(new PhotoCard(sticker, Texts.TakenPhoto, "detail__photo-card"));
            else _stage.Add(new PictureView(sticker, "detail__sticker"));
            if (maps != null && cat.Place.Point is GeoPoint point)
            {
                byte[] marker = library.LoadImage(cat, cat.IsAdopted ? CatImage.Face : CatImage.Sticker);
                body.Add(_map = new MapCard(point, marker, maps, isDark));
                _stage.AddToClassList("detail__stage--short");
            }
            body.Add(_facts);

            var edit = Ui.SoftButton(Texts.Edit, onEdit, "pencil");
            this.With("page").Holding(header, body, cat.IsAdopted
                ? Ui.Box("page__buttons").Holding(edit, Ui.SoftButton(Texts.ShowInPark, onMain, "tree"))
                : Ui.Box("page__buttons").Holding(edit, Ui.MainButton(Texts.Shoot, onMain, "beam")));
            Refresh();
            if (cat.IsAdopted) ShowPortrait(library.LoadImage(cat, CatImage.Face));
        }

        public override void Tick() => _portrait?.Tick();

        /// <summary>기록을 고친 다음에 부른다.</summary>
        public void Refresh()
        {
            _title.text = _cat.Name;
            _portrait?.SetBody(_cat.Body);
            _map?.SetLabel(_cat.Place.Label);
            _facts.Clear();
            if (_map == null) AddFact(Texts.PlaceLabel, _cat.PlaceText.Length > 0 ? _cat.PlaceText : Texts.Unknown);
            AddFact(Texts.MetOnLabel, Texts.LongDate(_cat.MetDate));
            AddFact(Texts.BodyLabel, Texts.BodyName(_cat.Body));
            if (_cat.IsAdopted) AddFact(Texts.ArrivedLabel, Texts.LongDate(_cat.AdoptedDate));
            _facts[_facts.childCount - 1].AddToClassList("fact--last");
        }

        private async void ShowPortrait(byte[] face)
        {
            var outfit = await CatDresser.DressAsync(_cat.Traits, face);
            if (IsClosed) return;
            var tile = Bridge.ToColor(_isDark ? 0x2F4A3A : 0xE3F4DA); // Theme.uss의 --tint와 같은 색
            _portrait = new CatPortrait(_cat.Body, outfit, _surface, tile);
            _stage.Insert(0, _portrait);
        }

        private void AddFact(string label, string value) => _facts.Add(
            Ui.Box("fact").Holding(Ui.Text(label, "fact__label"), Ui.Text(value, "fact__value")));
    }
}
