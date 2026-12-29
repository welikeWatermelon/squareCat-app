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
            var cat = library.Add("치즈", Station, Photo, Cutout);
            library.Adopt(cat, BodyType.Chubby, Adoption());

            var again = Open();
            var saved = again.Cats.Single();

            Assert.That(saved.Name, Is.EqualTo("치즈"));
            Assert.That(saved.MetOn, Is.EqualTo("2026.12.30"));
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
            var cat = library.Add("치즈", new CatPlace(), Photo, Cutout);
            Assert.That(library.InPark, Is.Empty);

            library.Adopt(cat, BodyType.Slim, Adoption());
            Assert.That(library.InPark, Is.EqualTo(new[] { cat }));
        }

        [Test]
        public void 최근에_만난_고양이가_앞에_온다()
        {
            var library = Open();
            library.Add("첫째", new CatPlace(), Photo, Cutout);
            library.Add("둘째", new CatPlace(), Photo, Cutout);

            Assert.That(Open().Cats.Select(c => c.Name), Is.EqualTo(new[] { "둘째", "첫째" }));
        }

        [Test]
        public void 지우면_그림까지_사라진다()
        {
            var library = Open();
            var cat = library.Add("치즈", new CatPlace(), Photo, Cutout);
            library.Delete(cat);

            Assert.That(Open().Cats, Is.Empty);
            Assert.That(Directory.GetDirectories(_root), Is.Empty);
        }

        [Test]
        public void 저장에_실패하면_목록에도_넣지_않는다()
        {
            var library = Open();
            Directory.CreateDirectory(Path.Combine(_root, "cats.json.tmp")); // 이 자리에 파일을 쓸 수 없게 만든다.

            Assert.That(() => library.Add("치즈", new CatPlace(), Photo, Cutout), Throws.Exception);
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
        [TestCase("가나다라마바사아자차카타파하가나다라마바사아", "가나다라마바사아자차카타파하가나다라마바")]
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
        public void 좌표가_있을_때만_지도를_연다()
        {
            Assert.That(CatPlace.At("집 앞", null, PlaceSource.Photo).MapUrl("치즈"), Is.Empty);
            Assert.That(
                Station.MapUrl("치즈"),
                Is.EqualTo("https://maps.apple.com/?ll=37.612102,126.834146&q=%EC%B9%98%EC%A6%88"));
        }
    }
}
