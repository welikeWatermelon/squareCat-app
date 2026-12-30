using System;
using System.IO;
using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>
    /// 고양이를 데려오는 흐름. 사진 고르기 → 누끼 확인 → 빔 → 공원.
    /// 어디서 막히든 고양이는 '빔 대기'로 남아서 다시 쏠 수 있다.
    /// </summary>
    public sealed class BringFlow
    {
        private readonly AppRouter _router;
        private readonly AppServices _app;
        private readonly Action _onPark, _onAlbum;
        private readonly Action<CatRecord> _onArrive;

        /// <summary>오늘 쓸 빔이 없어서 사진만 골라 두는 중이면 true.</summary>
        private bool _isKeeping;

        /// <param name="onArrive">변신을 마친 고양이를 공원으로 보낼 때.</param>
        public BringFlow(
            AppRouter router, AppServices app, Action onPark, Action onAlbum, Action<CatRecord> onArrive)
        {
            _router = router;
            _app = app;
            _onPark = onPark;
            _onAlbum = onAlbum;
            _onArrive = onArrive;
        }

        /// <summary>'데려오기'를 눌렀다. 아는 대로 먼저 보여 주고, 남은 횟수를 물어서 다르면 고친다.</summary>
        public async void Start()
        {
            bool wasUsedUp = _app.Desk.IsUsedUp;
            var sheet = OpenSheet();
            await _app.Desk.RefreshAsync();
            if (sheet.IsClosed) return;
            if (_app.Desk.IsUsedUp != wasUsedUp) OpenSheet();
            else if (sheet is BringSheet bring) bring.SetRemaining(_app.Desk.Remaining);
        }

        /// <summary>빔을 기다리던 고양이에게 쏜다.</summary>
        public void Shoot(CatRecord cat)
        {
            if (_app.Desk.IsUsedUp) OpenLimit();
            else AskConsent(() => ShowBeam(cat, isNew: false, isFresh: false));
        }

        private BottomSheet OpenSheet()
        {
            if (_app.Desk.IsUsedUp) return OpenLimit();
            _isKeeping = false;
            var sheet = _router.Open(new BringSheet(Pick, ShowCamera, _router.CloseOverlays));
            sheet.SetRemaining(_app.Desk.Remaining);
            return sheet;
        }

        private LimitSheet OpenLimit() => _router.Open(new LimitSheet(
            _app.Desk.DailyLimit,
            () =>
            {
                _isKeeping = true;
                Pick();
            },
            _router.CloseOverlays));

        private void ShowCamera() => _router.Show(new CameraView(
            _app.Device, picture => Prepare(() => _app.Photos.FromCameraAsync(picture)), Pick, ShowCameraDenied, _onPark),
            _onPark);

        private void ShowCameraDenied() =>
            _router.Show(new CameraDeniedView(_app.Device.OpenSettings, Pick, _onPark), _onPark);

        private async void Pick()
        {
            byte[] file = await _app.Picker.PickAsync();
            if (file != null) Prepare(() => _app.Photos.FromFileAsync(file));
        }

        private async void Prepare(Func<Task<CatPhoto>> prepare)
        {
            var busy = _router.Open(new BusyOverlay(Texts.CuttingOut));
            CatPhoto photo = null;
            try
            {
                await Task.Yield(); // 안내가 먼저 그려지게 한다.
                photo = await prepare();
            }
            catch (UnreadablePhotoException)
            {
                // 고양이를 찾지 못한 것과 같은 화면을 보여 준다.
            }
            catch (CutoutNotReadyException)
            {
                if (!busy.IsClosed) _router.Open(new NoticeDialog(Texts.CutoutNotReady));
                return;
            }
            if (busy.IsClosed) return;
            if (photo == null) ShowNoCat();
            else if (_isKeeping) Keep(photo);
            else ShowConfirm(photo);
        }

        private void ShowNoCat() => _router.Show(new NoCatView(Pick, _onPark), _onPark);

        private void ShowConfirm(CatPhoto photo) => _router.Show(new ConfirmView(
            photo, _app.Desk.Remaining,
            () => AskConsent(() =>
            {
                if (TryAdd(photo, out var cat)) ShowBeam(cat, isNew: true, photo.IsFresh);
            }),
            Pick, _onPark), _onPark);

        private void Keep(CatPhoto photo)
        {
            if (TryAdd(photo, out _)) _onAlbum();
        }

        private bool TryAdd(CatPhoto photo, out CatRecord cat)
        {
            cat = null;
            try
            {
                cat = _app.Library.Add(photo.ToNewCat());
                return true;
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                Debug.LogException(error);
                _router.Open(new NoticeDialog(Texts.SaveFailed));
                return false;
            }
        }

        private void AskConsent(Action onAgreed)
        {
            if (_app.Desk.IsDemo || PhotoConsent.IsGiven)
            {
                onAgreed();
                return;
            }
            _router.Open(new ConsentSheet(
                () =>
                {
                    PhotoConsent.Give();
                    _router.CloseOverlays();
                    onAgreed();
                },
                _router.CloseOverlays));
        }

        /// <param name="isNew">방금 고른 사진이면 true. 고양이가 아니라고 하면 기록을 지운다.</param>
        /// <param name="isFresh">방금 찍은 사진이면 true. 지금 있는 곳을 만난 곳으로 적는다.</param>
        private void ShowBeam(CatRecord cat, bool isNew, bool isFresh) => _router.Show(new BeamView(
            cat, _app.Library, _app.Desk, isFresh ? _app.Locations : null, _app.Config.Assets.Surface,
            _router.Fit, _app.Device.IsCalm, () => _onArrive(cat), error => ExplainBlock(cat, error, isNew)),
            onBack: null); // 빔은 도중에 멈출 수 없다. 돌아가면 쓴 빔만 줄어든 것처럼 보인다.

        private void ExplainBlock(CatRecord cat, AdoptionError error, bool isNew)
        {
            switch (error)
            {
                case AdoptionError.LimitReached:
                    _onAlbum();
                    OpenLimit();
                    break;
                case AdoptionError.NotACat:
                case AdoptionError.PhotoRejected:
                    if (isNew) _app.Library.Delete(cat);
                    ShowNoCat();
                    break;
                default:
                    _router.Open(new FailSheet(
                        new AdoptionException(error).Message, cat.Name,
                        () => ShowBeam(cat, isNew, isFresh: false), _onAlbum));
                    break;
            }
        }
    }
}
