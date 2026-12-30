using System;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>공원, 내 길냥이, 상세, 더 보기 사이를 오간다. 고양이를 데려오는 흐름은 BringFlow가 맡는다.</summary>
    public sealed class AppScreens
    {
        private readonly AppRouter _router;
        private readonly AppServices _app;
        private readonly BringFlow _bring;

        public AppScreens(AppRouter router, AppServices app)
        {
            _router = router;
            _app = app;
            _bring = new BringFlow(router, app, () => ShowPark(), ShowAlbum, Welcome);
        }

        private Material Surface => _app.Config.Assets.Surface;

        public ParkView ShowPark()
        {
            var view = new ParkView(_app.Park, _app.Residents, _bring.Start, ShowAlbum, ShowMore, ShowDetail);
            _router.Show(view, _app.Device.Leave);
            MoveIn();
            return view;
        }

        /// <summary>답이 늦게 와서 화면이 넘어간 뒤에 입양된 고양이도 여기서 공원에 들어간다.</summary>
        private async void MoveIn() => await _app.Residents.MoveInAllAsync();

        private async void Welcome(CatRecord cat)
        {
            var view = ShowPark();
            var resident = await _app.Residents.MoveInAsync(cat);
            if (resident == null || view.IsClosed) return;
            _app.Park.DropIn(resident);
            view.Welcome(resident, Texts.Entered(cat.Name));
        }

        private void ShowAlbum() => _router.Show(new AlbumView(
            _app.Library, _app.Desk, ShowDetail, _bring.Shoot, () => ShowPark(), _bring.Start), () => ShowPark());

        private void ShowDetail(CatRecord cat)
        {
            DetailView view = null;
            view = new DetailView(
                cat, _app.Library, _app.Maps, Surface, _app.Device.IsDark,
                ShowAlbum, () => AskDelete(cat), () => Edit(cat, view), () => DoMain(cat));
            _router.Show(view, ShowAlbum);
        }

        private void DoMain(CatRecord cat)
        {
            if (!cat.IsAdopted)
            {
                _bring.Shoot(cat);
                return;
            }
            ShowPark();
            _app.Park.Select(_app.Residents.ViewOf(cat));
        }

        private void Edit(CatRecord cat, DetailView view) => _router.Open(new EditSheet(
            cat, _app.Library, Surface,
            () =>
            {
                _router.CloseOverlays();
                _app.Residents.Reshape(cat);
                view.Refresh();
            },
            _router.CloseOverlays));

        private void AskDelete(CatRecord cat) => _router.Open(new ConfirmDialog(
            Texts.DeleteTitle(cat.Name), Texts.DeleteBody, Texts.Delete, () =>
            {
                _app.Residents.MoveOut(cat);
                _app.Library.Delete(cat);
                ShowAlbum();
            }));

        private void ShowMore()
        {
            string privacy = _app.Config.PrivacyUrl;
            _router.Show(new MoreView(
                () => ShowPark(),
                () => Read(Texts.MoreSending, Texts.SendingBody + "\n\n" + _app.SendingNote),
                () => Read(Texts.MoreAi, Texts.AiBody),
                privacy.Length > 0 ? () => Application.OpenURL(privacy) : (Action)null,
                () => Read(Texts.MoreLicenses, _app.Config.Assets.LicenseText)),
                () => ShowPark());
        }

        private void Read(string title, string text) => 
            _router.Show(new DocumentView(title, text, ShowMore), ShowMore);
    }
}
