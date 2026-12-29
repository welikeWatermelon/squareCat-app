using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SquareCat.Core
{
    /// <summary>만난 고양이 목록. 바꿀 때마다 바로 저장한다.</summary>
    public sealed class CatLibrary
    {
        public const int MaxNameLength = 20;

        private readonly ICatStore _store;
        private readonly Func<DateTimeOffset> _now;
        private readonly List<CatRecord> _cats;

        public CatLibrary(ICatStore store, Func<DateTimeOffset> now)
        {
            _store = store;
            _now = now;
            _cats = store.Load();
        }

        /// <summary>최근에 만난 고양이가 앞에 온다.</summary>
        public IReadOnlyList<CatRecord> Cats => _cats;

        public IEnumerable<CatRecord> InPark => _cats.Where(cat => cat.IsAdopted);

        public CatRecord Add(string name, CatPlace place, byte[] photo, byte[] cutout)
        {
            var cat = new CatRecord
            {
                Id = Guid.NewGuid().ToString("N"),
                Name = CleanName(name),
                MetAt = Timestamp(),
                Place = place,
            };
            try
            {
                _store.SaveImage(cat.Id, CatImage.Photo, photo);
                _store.SaveImage(cat.Id, CatImage.Cutout, cutout);
                Change(() => _cats.Insert(0, cat));
            }
            catch
            {
                _store.DeleteImages(cat.Id); // 목록에 없는 그림이 폰에 남지 않게 한다.
                throw;
            }
            return cat;
        }

        public void Adopt(CatRecord cat, BodyType body, AdoptionResult result)
        {
            _store.SaveImage(cat.Id, CatImage.Face, result.FaceImage);
            cat.Body = body;
            cat.Traits = result.Traits;
            cat.AdoptedAt = Timestamp();
            try
            {
                _store.Save(_cats);
            }
            catch
            {
                cat.AdoptedAt = "";
                throw;
            }
        }

        public void Delete(CatRecord cat)
        {
            Change(() => _cats.Remove(cat));
            _store.DeleteImages(cat.Id);
        }

        public byte[] LoadImage(CatRecord cat, CatImage image) => _store.LoadImage(cat.Id, image);

        public static string CleanName(string name)
        {
            string clean = string.Join(" ", (name ?? "").Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
            if (clean.Length == 0) return Texts.DefaultCatName;
            if (clean.Length <= MaxNameLength) return clean;
            // 이모지 한 글자가 반으로 잘리면 깨진 글자가 된다.
            int end = char.IsHighSurrogate(clean[MaxNameLength - 1]) ? MaxNameLength - 1 : MaxNameLength;
            return clean.Substring(0, end).TrimEnd();
        }

        /// <summary>파일에 쓰지 못하면 목록도 되돌려서 화면과 파일이 어긋나지 않게 한다.</summary>
        private void Change(Action change)
        {
            var before = _cats.ToArray();
            change();
            try
            {
                _store.Save(_cats);
            }
            catch
            {
                _cats.Clear();
                _cats.AddRange(before);
                throw;
            }
        }

        private string Timestamp() => _now().ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture);
    }
}
