using System;
using System.Linq;
using NUnit.Framework;
using SquareCat.Core;

namespace SquareCat.Tests
{
    public class AdoptionResponseTests
    {
        private static readonly byte[] Png = { 0x89, 0x50, 0x4E, 0x47, 13, 10, 26, 10 };

        private static AdoptionException Fail(bool succeeded, string body) =>
            Assert.Throws<AdoptionException>(() => AdoptionResponse.ToResult(new TestJson(), succeeded, body));

        [Test]
        public void 서버가_준_생김새와_얼굴을_읽는다()
        {
            string body = "{\"look\":{\"pattern\":\"tabby\",\"baseColor\":\"#AABBCC\",\"accessoryColor\":null},"
                + "\"faceImage\":\"" + Convert.ToBase64String(Png) + "\",\"remainingToday\":2}";

            var result = AdoptionResponse.ToResult(new TestJson(), true, body);

            Assert.That(result.Traits.pattern, Is.EqualTo("tabby"));
            Assert.That(result.FaceImage, Is.EqualTo(Png));
            Assert.That(result.RemainingToday, Is.EqualTo(2));
            Assert.That(CatAppearance.ToLook(result.Traits).Accessory, Is.EqualTo(Accessory.None));
        }

        [TestCase("DAILY_LIMIT_REACHED", AdoptionError.LimitReached, false)]
        [TestCase("NOT_A_CAT", AdoptionError.NotACat, false)]
        [TestCase("UNSUPPORTED_PHOTO", AdoptionError.PhotoRejected, false)]
        [TestCase("SERVICE_LIMIT_REACHED", AdoptionError.ServiceBusy, false)]
        [TestCase("ARTIST_UNAVAILABLE", AdoptionError.ArtistUnavailable, true)]
        [TestCase("SOMETHING_NEW", AdoptionError.Unknown, true)]
        public void 실패한_이유를_사람이_읽을_말로_바꾼다(string code, AdoptionError expected, bool canRetry)
        {
            var error = Fail(false, "{\"code\":\"" + code + "\",\"detail\":\"\"}");

            Assert.That(error.Error, Is.EqualTo(expected));
            Assert.That(error.CanRetry, Is.EqualTo(canRetry));
            Assert.That(error.Message, Is.Not.Empty);
        }

        [TestCase("")]
        [TestCase("<html>502 Bad Gateway</html>")]
        [TestCase("{\"look\":{},\"faceImage\":\"@@\"}")]
        [TestCase("{\"look\":{},\"faceImage\":\"PGh0bWw+\"}")]
        public void 이상한_응답이면_실패로_본다(string body)
        {
            Assert.That(Fail(true, body).Error, Is.EqualTo(AdoptionError.Unknown));
        }

        [Test]
        public void 남은_횟수를_읽는다()
        {
            Assert.That(AdoptionResponse.ToRemaining(new TestJson(), true, "{\"remainingToday\":3}"), Is.EqualTo(3));
        }

        [Test]
        public void 연습용_고양이는_사진마다_다르고_같은_사진이면_같다()
        {
            var coat = new Rgb(0xC08040);
            var faces = Enumerable.Range(0, 6)
                .Select(seed => Convert.ToBase64String(DemoArtist.DrawFace(DemoArtist.Imagine(coat, seed), seed)))
                .ToArray();

            Assert.That(faces.Distinct().Count(), Is.EqualTo(6));
            Assert.That(
                Convert.ToBase64String(DemoArtist.DrawFace(DemoArtist.Imagine(coat, 3), 3)), Is.EqualTo(faces[3]));
        }
    }
}
