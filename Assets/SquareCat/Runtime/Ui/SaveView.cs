using System;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>이름과 만난 곳을 적어 저장한다.</summary>
    public sealed class SaveView : AppView
    {
        private readonly CatPhoto _photo;
        private readonly CatLibrary _library;
        private readonly LocationFinder _locations;
        private readonly Action<CatRecord> _onSaved;
        private readonly PictureView _picture;
        private readonly TextField _name, _place;
        private readonly Toggle _keepLocation;
        private readonly Label _locationNote, _error;
        private GeoPoint? _point;
        private bool _isSearching;

        public SaveView(
            CatPhoto photo, CatLibrary library, LocationFinder locations, Action<CatRecord> onSaved, Action onRetake)
        {
            _photo = photo;
            _library = library;
            _locations = locations;
            _onSaved = onSaved;
            _picture = new PictureView(photo.Cutout, "portrait__picture");
            _name = NewField(Texts.NamePlaceholder, CatLibrary.MaxNameLength);
            _place = NewField(Texts.PlacePlaceholder, 40);
            _keepLocation = new Toggle { text = Texts.KeepLocation, value = true }.With("toggle");
            _keepLocation.RegisterValueChangedCallback(_ => RefreshLocation());
            _locationNote = Ui.Text("", "note");
            _error = Ui.Text("", "error");
            _error.Show(false);

            this.With("page").Holding(
                Ui.Header(Texts.SaveTitle, Texts.Retake, onRetake),
                new ScrollView().With("page__scroll").Holding(
                    Ui.Box("portrait").Holding(_picture),
                    Ui.Text(Texts.NameLabel, "label"), _name,
                    Ui.Text(Texts.PlaceLabel, "label"), _place,
                    _keepLocation, _locationNote, _error),
                Ui.Box("page__bottom").Holding(Ui.Button(Texts.Save, Save, "button--main")));
            RefreshLocation();
        }

        protected override void OnClose() => _picture.Release();

        /// <summary>지금 있는 곳은 방금 찍은 사진에만 붙인다. 예전 사진에 붙이면 틀린 위치가 된다.</summary>
        private async void RefreshLocation()
        {
            _keepLocation.Show(_photo.IsFresh || _photo.TakenAt.HasValue);
            if (!_photo.IsFresh)
            {
                _point = _photo.TakenAt;
                _locationNote.text = _point.HasValue ? Explain(Texts.LocationFromPhoto) : Texts.LocationMissingInPhoto;
                return;
            }
            if (_keepLocation.value && !_point.HasValue && !_isSearching)
            {
                _isSearching = true;
                _locationNote.text = Texts.LocationSearching;
                _point = await _locations.FindAsync();
                _isSearching = false;
                if (IsClosed) return;
            }
            if (_isSearching) return;
            _locationNote.text = _keepLocation.value && !_point.HasValue
                ? Texts.LocationUnavailable
                : Explain(Texts.LocationFromNow);
        }

        private string Explain(string source) =>
            _keepLocation.value ? source + "\n" + Texts.KeepLocationNote : Texts.KeepLocationNote;

        private void Save()
        {
            var point = _keepLocation.value ? _point : null;
            var source = _photo.IsFresh ? PlaceSource.CurrentLocation : PlaceSource.Photo;
            try
            {
                var place = CatPlace.At(_place.value, point, source);
                _onSaved(_library.Add(_name.value, place, _photo.Photo, _photo.Cutout));
            }
            catch (Exception error) when (error is System.IO.IOException || error is UnauthorizedAccessException)
            {
                Debug.LogException(error);
                _error.text = Texts.SaveFailed;
                _error.Show(true);
            }
        }

        private static TextField NewField(string placeholder, int maxLength)
        {
            var field = new TextField { maxLength = maxLength }.With("field");
            field.textEdition.placeholder = placeholder;
            return field;
        }
    }
}
