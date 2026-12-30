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

        /// <summary>입양했는데 아직 공원에 없는 고양이를 모두 들인다.</summary>
        public async Task MoveInAllAsync()
        {
            foreach (var record in _library.InPark.ToArray()) await MoveInAsync(record);
        }

        /// <summary>이미 공원에 있으면 그 고양이를 돌려준다. 그사이 지워졌으면 null.</summary>
        public async Task<CatView> MoveInAsync(CatRecord record)
        {
            if (ViewOf(record) is CatView already) return already;
            var outfit = await CatDresser.DressAsync(record.Traits, _library.LoadImage(record, CatImage.Face));
            if (_park == null || !_library.InPark.Contains(record)) return null; // 앱이 꺼졌거나 지웠다.
            if (ViewOf(record) is CatView existing) return existing;

            var view = _park.AddCat(record.Body, outfit.Paint, outfit.Look, outfit.Coat);
            _views[record.Id] = view;
            return view;
        }

        public void MoveOut(CatRecord record)
        {
            if (!(ViewOf(record) is CatView view)) return;
            _views.Remove(record.Id);
            _park.Remove(view);
        }

        /// <summary>바꾼 체형을 공원에도 반영한다.</summary>
        public void Reshape(CatRecord record)
        {
            if (ViewOf(record) is CatView view && view.Cat.Body.Type != record.Body) view.SetBody(record.Body);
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
