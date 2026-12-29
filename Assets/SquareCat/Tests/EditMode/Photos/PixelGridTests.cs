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

        private static PixelGrid<byte> CatAt(int width, int height, int left, int bottom, int catWidth, int catHeight)
        {
            var alpha = new byte[width * height];
            for (int y = bottom; y < bottom + catHeight; y++)
                for (int x = left; x < left + catWidth; x++)
                    alpha[y * width + x] = 255;
            return new PixelGrid<byte>(alpha, width, height);
        }

        [Test]
        public void 고양이가_가운데_오는_정사각형을_찾는다()
        {
            var square = CatFrame.Square(CatFrame.Find(CatAt(200, 100, 120, 20, 30, 40)).Value);

            Assert.That(square.Width, Is.EqualTo(48));
            Assert.That(square.Height, Is.EqualTo(48));
            Assert.That(square.X + square.Width / 2f, Is.EqualTo(135).Within(1));
            Assert.That(square.Y + square.Height / 2f, Is.EqualTo(40).Within(1));
        }

        [Test]
        public void 고양이가_없으면_자리도_없다()
        {
            Assert.That(CatFrame.Find(new PixelGrid<byte>(new byte[60], 6, 10)), Is.Null);
        }

        [Test]
        public void 확인_화면은_사진을_넓게_보여_주고_사진_안에_머문다()
        {
            var view = CatFrame.Preview(new PixelRect(5, 5, 20, 30), 300, 400, 0.75f);
            Assert.That((view.X, view.Y, view.Width, view.Height), Is.EqualTo((0, 0, 300, 400)));

            view = CatFrame.Preview(new PixelRect(500, 100, 60, 60), 800, 400, 0.75f);
            Assert.That((view.Width, view.Height), Is.EqualTo((300, 400)));
            Assert.That(view.X, Is.EqualTo(380));
        }

        [Test]
        public void 옆으로_긴_고양이도_확인_화면에서_잘리지_않는다()
        {
            var cat = new PixelRect(100, 150, 600, 200);
            var view = CatFrame.Preview(cat, 800, 400, 0.75f);

            Assert.That(view.X, Is.LessThan(cat.X));
            Assert.That(view.X + view.Width, Is.GreaterThan(cat.X + cat.Width));
        }

        [Test]
        public void 사진_밖은_가장자리_색이나_정한_값으로_채운다()
        {
            var picture = Picture("ab", "cd");
            Assert.That(Rows(picture.Crop(new PixelRect(-1, 0, 3, 2))), Is.EqualTo(new[] { "aab", "ccd" }));
            Assert.That(Rows(picture.Crop(new PixelRect(-1, 0, 3, 2), '.')), Is.EqualTo(new[] { ".ab", ".cd" }));
        }

        [Test]
        public void 누끼_둘레에_같은_두께로_테두리를_두른다()
        {
            var outline = Sticker.Outline(CatAt(40, 40, 15, 15, 10, 10), 4f);

            Assert.That(outline[12, 20], Is.EqualTo(255)); // 왼쪽으로 3칸
            Assert.That(outline[9, 20], Is.EqualTo(0));    // 6칸
            Assert.That(outline[20, 27], Is.EqualTo(255));
            Assert.That(outline[20, 20], Is.EqualTo(255));
        }
    }
}
