using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SquareCat.Core;

namespace SquareCat.Tests
{
    public class CatLibraryTests
    {
        private static readonly byte[] Photo = { 1, 2, 3 }, Cutout = { 4, 5 }, Face = { 6 };
        private static readonly CatPlace Station = CatPlace.At(
            " 행신역 앞 ", new GeoPoint(37.612102, 126.834146), PlaceSource.CurrentLocation);

        private string _root;
        private DateTimeOffset _now;

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine(Path.GetTempPath(), "squarecat-" + Guid.NewGuid().ToString("N"));
            _now = new DateTimeOffset(2026, 12, 30, 9, 0, 0, TimeSpan.FromHours(9));
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }

        private CatLibrary Open() => new CatLibrary(new FileCatStore(_root, new TestJson()), () => _now);

        private static NewCat Found(CatPlace place = null) => new NewCat
        {
            Photo = Photo,
            Cutout = Cutout,
            Sticker = Cutout,
            MetDate = new DateTimeOffset(2026, 12, 21, 16, 5, 0, TimeSpan.FromHours(9)),
            Place = place ?? new CatPlace(),
        };

        private static AdoptionResult Adoption() => new AdoptionResult
        {
            Traits = new CatTraits { pattern = "calico", ears = "folded" },
            FaceImage = Face,
            RemainingToday = 2,
        };

        [Test]
        public void 앱을_껐다_켜도_고양이가_남아_있다()
        {
            var library = Open();
            var cat = library.Add(Found(Station));
            library.Edit(cat, " 치즈 ", cat.Place, BodyType.Chubby);
            library.Adopt(cat, Adoption());

            var again = Open();
            var saved = again.Cats.Single();

            Assert.That(saved.Name, Is.EqualTo("치즈"));
            Assert.That(Texts.LongDate(saved.MetDate), Is.EqualTo("2026년 12월 21일"));
            Assert.That(Texts.LongDate(saved.AdoptedDate), Is.EqualTo("2026년 12월 30일"));
            Assert.That(saved.Place.Label, Is.EqualTo("행신역 앞"));
            Assert.That(saved.Place.Latitude, Is.EqualTo(37.612102).Within(1e-9));
            Assert.That(saved.IsAdopted, Is.True);
            Assert.That(saved.Body, Is.EqualTo(BodyType.Chubby));
            Assert.That(saved.Traits.pattern, Is.EqualTo("calico"));
            Assert.That(again.LoadImage(saved, CatImage.Photo), Is.EqualTo(Photo));
            Assert.That(again.LoadImage(saved, CatImage.Cutout), Is.EqualTo(Cutout));
            Assert.That(again.LoadImage(saved, CatImage.Face), Is.EqualTo(Face));
        }

        [Test]
        public void 입양하기_전에는_공원에_없다()
        {
            var library = Open();
            var cat = library.Add(Found());
            Assert.That(library.InPark, Is.Empty);
            Assert.That(library.Waiting, Is.EqualTo(new[] { cat }));

            library.Adopt(cat, Adoption());
            Assert.That(library.InPark, Is.EqualTo(new[] { cat }));
            Assert.That(library.Waiting, Is.Empty);
        }

        [Test]
        public void 최근에_만난_고양이가_앞에_온다()
        {
            var library = Open();
            var first = library.Add(Found());
            var second = library.Add(Found());

            Assert.That(Open().Cats.Select(c => c.Id), Is.EqualTo(new[] { second.Id, first.Id }));
        }

        [Test]
        public void 지우면_그림까지_사라진다()
        {
            var library = Open();
            var cat = library.Add(Found());
            library.Delete(cat);

            Assert.That(Open().Cats, Is.Empty);
            Assert.That(Directory.GetDirectories(_root), Is.Empty);
        }

        [Test]
        public void 저장에_실패하면_목록에도_넣지_않는다()
        {
            var library = Open();
            Directory.CreateDirectory(Path.Combine(_root, "cats.json.tmp")); // 이 자리에 파일을 쓸 수 없게 만든다.

            Assert.That(() => library.Add(Found()), Throws.Exception);
            Assert.That(library.Cats, Is.Empty);
            Assert.That(Directory.GetDirectories(_root).Length, Is.EqualTo(1)); // 그림 폴더도 남지 않는다.
        }

        [Test]
        public void 깨진_파일은_지우지_않고_옆에_남긴다()
        {
            Directory.CreateDirectory(_root);
            File.WriteAllText(Path.Combine(_root, "cats.json"), "{ 깨진 파일");

            Assert.That(Open().Cats, Is.Empty);
            Assert.That(File.ReadAllText(Path.Combine(_root, "cats.broken.json")), Is.EqualTo("{ 깨진 파일"));
        }

        [TestCase("  치즈   냥 ", "치즈 냥")]
        [TestCase("", Texts.DefaultCatName)]
        [TestCase(null, Texts.DefaultCatName)]
        [TestCase("가나다라마바사아자차카타", "가나다라마바사아자차")]
        public void 이름을_다듬는다(string typed, string expected)
        {
            Assert.That(CatLibrary.CleanName(typed), Is.EqualTo(expected));
        }

        [Test]
        public void 이름을_자를_때_이모지가_깨지지_않는다()
        {
            string name = CatLibrary.CleanName(new string('가', CatLibrary.MaxNameLength - 1) + "🐱");

            Assert.That(name.Any(char.IsSurrogate), Is.False);
        }

        [Test]
        public void 만난_곳을_적지_않았으면_위치가_있는지만_알려_준다()
        {
            Assert.That(new CatRecord { Place = Station }.PlaceText, Is.EqualTo("행신역 앞"));
            var unnamed = CatPlace.At("", new GeoPoint(37.6, 126.8), PlaceSource.Photo);
            Assert.That(new CatRecord { Place = unnamed }.PlaceText, Is.EqualTo(Texts.PlaceUnnamed));
            Assert.That(new CatRecord().PlaceText, Is.Empty);
        }

        [Test]
        public void 사진에_날짜가_없으면_만난_날도_비워_둔다()
        {
            var cat = Open().Add(new NewCat { Photo = Photo, Cutout = Cutout, Sticker = Cutout });

            Assert.That(cat.MetDate, Is.Null);
            Assert.That(Texts.ShortDate(cat.MetDate), Is.Empty);
        }
    }
}
