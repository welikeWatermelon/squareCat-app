using System.Linq;
using NUnit.Framework;
using SquareCat.Core;

namespace SquareCat.Tests
{
    public class PixelGridTests
    {
        /// <summary>눈에 보이는 대로 위에서부터 적은 글자를 그림으로 바꾼다.</summary>
        private static PixelGrid<char> Picture(params string[] rows) =>
            new PixelGrid<char>(string.Concat(rows.Reverse()).ToCharArray(), rows[0].Length, rows.Length);

        private static string[] Rows(PixelGrid<char> g) =>
            Enumerable.Range(0, g.Height).Select(y => new string(g.Pixels, y * g.Width, g.Width)).Reverse().ToArray();

        [Test]
        public void 보이는_방향대로_돌리고_뒤집는다()
        {
            var picture = Picture("ab", "cd", "ef");

            Assert.That(Rows(picture.RotateClockwise(90)), Is.EqualTo(new[] { "eca", "fdb" }));
            Assert.That(Rows(picture.RotateClockwise(180)), Is.EqualTo(new[] { "fe", "dc", "ba" }));
            Assert.That(Rows(picture.RotateClockwise(-90)), Is.EqualTo(new[] { "bdf", "ace" }));
            Assert.That(Rows(picture.FlipHorizontal()), Is.EqualTo(new[] { "ba", "dc", "fe" }));
            Assert.That(Rows(picture.FlipVertical()), Is.EqualTo(new[] { "ef", "cd", "ab" }));
        }

        // EXIF 규격의 그림: 바로 세우면 모두 "ab / cd / ef"가 되는 저장 모양
        [TestCase(1, "ab,cd,ef")]
        [TestCase(2, "ba,dc,fe")]
        [TestCase(3, "fe,dc,ba")]
        [TestCase(4, "ef,cd,ab")]
        [TestCase(5, "ace,bdf")]
        [TestCase(6, "bdf,ace")]
        [TestCase(7, "fdb,eca")]
        [TestCase(8, "eca,fdb")]
        public void 어떤_방향으로_저장된_사진도_바로_선다(int orientation, string stored)
        {
            Assert.That(Rows(Picture(stored.Split(',')).Upright(orientation)), Is.EqualTo(new[] { "ab", "cd", "ef" }));
        }

        [Test]
        public void 고양이가_가운데_오는_정사각형을_찾는다()
        {
            var alpha = new byte[200 * 100];
            for (int y = 20; y < 60; y++)
                for (int x = 120; x < 150; x++)
                    alpha[y * 200 + x] = 255;

            var frame = CatFrame.Around(new PixelGrid<byte>(alpha, 200, 100));

            Assert.That(frame.Size, Is.EqualTo(46).Within(1));
            Assert.That(frame.X + frame.Size / 2f, Is.EqualTo(135).Within(1.5));
            Assert.That(frame.Y + frame.Size / 2f, Is.EqualTo(40).Within(1.5));
        }

        [Test]
        public void 고양이가_구석에_있거나_없어도_사진_밖으로_나가지_않는다()
        {
            var alpha = new byte[60 * 100];
            Assert.That(CatFrame.Around(new PixelGrid<byte>(alpha, 60, 100)).Size, Is.EqualTo(60));

            for (int y = 90; y < 100; y++) alpha[y * 60] = 255;
            var frame = CatFrame.Around(new PixelGrid<byte>(alpha, 60, 100));
            Assert.That(frame.X, Is.GreaterThanOrEqualTo(0));
            Assert.That(frame.Y + frame.Size, Is.LessThanOrEqualTo(100));
        }
    }
}
