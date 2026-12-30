using System;
using System.Linq;
using SquareCat.Core;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>내 길냥이. 위에는 빔을 기다리는 고양이, 아래에는 공원에 사는 네모냥이.</summary>
    public sealed class AlbumView : AppView
    {
        private const float TabBarRoom = 90f;

        private readonly CatLibrary _library;
        private readonly AdoptionDesk _desk;
        private readonly Action<CatRecord> _onOpen, _onShoot;
        private readonly Label _remaining;
        private readonly ScrollView _list = new ScrollView().With("album__list");
        private readonly VisualElement _floor = Ui.Box("album__floor").Untouchable();
        private readonly TabBar _tabs;

        public AlbumView(
            CatLibrary library, AdoptionDesk desk, Action<CatRecord> onOpen, Action<CatRecord> onShoot,
            Action onPark, Action onBring)
        {
            _library = library;
            _desk = desk;
            _onOpen = onOpen;
            _onShoot = onShoot;
            _remaining = Ui.Text("", "badge");
            _tabs = new TabBar(TabBar.Tab.Album, onPark, onBring, () => { });
            _list.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            this.With("page", "page--wide").Holding(
                Ui.Header(Texts.AlbumTitle, null, _remaining).With("header--big"), _list, _floor, _tabs);
            FillList();
        }

        public override void Fit(ScreenFit fit)
        {
            style.paddingTop = fit.Top;
            _list.contentContainer.style.paddingBottom = fit.Bottom + TabBarRoom;
            _floor.style.height = fit.Bottom + 40f;
            _tabs.Fit(fit);
        }

        public override void Tick()
        {
            _remaining.Show(_desk.Remaining.HasValue);
            if (_desk.Remaining is int left) _remaining.text = Texts.BeamsLeft(left);
        }

        private void FillList()
        {
            var waiting = _library.Waiting.ToArray();
            var residents = _library.InPark.ToArray();
            if (waiting.Length + residents.Length == 0) _list.Add(Ui.Title(Texts.AlbumEmpty, "album__empty"));
            if (waiting.Length > 0) _list.Add(Ui.Text(Texts.WaitingCount(waiting.Length), "album__label"));
            foreach (var cat in waiting) _list.Add(NewWaitingRow(cat));
            if (residents.Length == 0) return;

            _list.Add(Ui.Text(Texts.ResidentCount(residents.Length), "album__label"));
            var grid = Ui.Box("album__grid");
            foreach (var cat in residents) grid.Add(NewCard(cat));
            _list.Add(grid);
        }

        private VisualElement NewWaitingRow(CatRecord cat) => Ui.Press(() => _onOpen(cat), "waiting").Holding(
            Ui.Box("waiting__photo").Holding(new PictureView(_library.LoadImage(cat, CatImage.Sticker), "fill")),
            Ui.Box("waiting__text").Holding(
                Ui.Title(cat.Name, "card__name"),
                Ui.Text(Texts.Join(Texts.ShortDate(cat.MetDate), cat.PlaceText), "card__place")),
            Ui.MainButton(Texts.ShootWaiting, () => _onShoot(cat), "beam").With("button--small"));

        private VisualElement NewCard(CatRecord cat) => Ui.Press(() => _onOpen(cat), "card").Holding(
            Ui.Box("card__photo").Holding(
                new PictureView(_library.LoadImage(cat, CatImage.Sticker), "card__sticker"),
                new PictureView(_library.LoadImage(cat, CatImage.Face), "card__face")),
            Ui.Title(cat.Name, "card__name"),
            Ui.Text(cat.PlaceText, "card__place"));
    }
}
