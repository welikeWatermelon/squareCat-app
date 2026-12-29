using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SquareCat.Core;

namespace SquareCat
{
    /// <summary>입양한 고양이 기록과 공원에 있는 네모냥이를 짝지어 준다.</summary>
    public sealed class ParkResidents
    {
        private readonly CatLibrary _library;
        private readonly ParkController _park;
        private readonly Dictionary<string, CatView> _views = new Dictionary<string, CatView>();

        public ParkResidents(CatLibrary library, ParkController park)
        {
            _library = library;
            _park = park;
        }

        /// <summary>아직 들어오는 중이거나 연습용인 고양이까지 센다.</summary>
        public int Count => Math.Max(_library.InPark.Count(), _park.Views.Count);

        public async Task MoveInAllAsync()
        {
            foreach (var record in _library.InPark.ToArray()) await MoveInAsync(record);
        }

        public async Task<CatView> MoveInAsync(CatRecord record)
        {
            var paint = CatDresser.Dress(record.Traits, _library.LoadImage(record, CatImage.Face));
            // 칠을 그리는 데 시간이 걸려서 화면이 멈추지 않게 다른 스레드에서 한다.
            var coat = await Task.Run(() => PaintAtlas.Render(paint));
            if (_park == null || !_library.InPark.Contains(record)) return null; // 그사이 앱이 꺼지거나 지웠을 수 있다.
            if (_views.TryGetValue(record.Id, out var existing)) return existing;

            var view = _park.AddCat(record.Body, paint, CatAppearance.ToLook(record.Traits), coat);
            _views[record.Id] = view;
            return view;
        }

        public void MoveOut(CatRecord record)
        {
            if (!_views.TryGetValue(record.Id, out var view)) return;
            _views.Remove(record.Id);
            _park.Remove(view);
        }

        public CatView ViewOf(CatRecord record) => _views.TryGetValue(record.Id, out var view) ? view : null;

        /// <summary>연습용 고양이면 기록이 없어서 null.</summary>
        public CatRecord RecordOf(CatView view)
        {
            string id = _views.FirstOrDefault(pair => pair.Value == view).Key;
            return _library.Cats.FirstOrDefault(cat => cat.Id == id);
        }
    }
}
