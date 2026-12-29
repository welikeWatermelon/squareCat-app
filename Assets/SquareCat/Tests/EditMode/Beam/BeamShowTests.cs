using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SquareCat.Core;

namespace SquareCat.Tests
{
    public class BeamShowTests
    {
        private const float Frame = 1f / 60f;
        private static readonly Rgb Orange = new Rgb(0xD68E4A), Black = new Rgb(0);

        /// <summary>왼쪽 절반에만 고양이가 있는 사진.</summary>
        private static List<BeamCell> LeftHalf()
        {
            var alpha = new byte[110 * 110];
            for (int i = 0; i < alpha.Length; i++) alpha[i] = i % 110 < 55 ? (byte)255 : (byte)0;
            return BeamShow.FindCells(new PixelGrid<byte>(alpha, 110, 110), (x, y) => x < 55 ? Orange : Black);
        }

        private static void RunUntil(BeamShow show, BeamStage stage)
        {
            for (int f = 0; f < 60 * 20 && show.Stage != stage; f++) show.Tick(Frame);
            Assert.That(show.Stage, Is.EqualTo(stage));
        }

        [Test]
        public void 고양이가_있는_칸만_조각이_된다()
        {
            var cells = LeftHalf();

            Assert.That(cells.Count, Is.EqualTo(BeamShow.GridSize * BeamShow.GridSize / 2));
            Assert.That(cells.Max(c => c.U), Is.LessThan(0.5f));
        }

        [Test]
        public void 가장자리_조각에_투명한_자리의_검정이_섞이지_않는다()
        {
            var alpha = new byte[88 * 88];
            for (int i = 0; i < alpha.Length; i++) alpha[i] = i % 88 < 42 ? (byte)255 : (byte)0; // 칸 가운데서 끊긴다.
            var cells = BeamShow.FindCells(new PixelGrid<byte>(alpha, 88, 88), (x, y) => x < 42 ? Orange : Black);

            Assert.That(cells.Count, Is.EqualTo(11 * BeamShow.GridSize));
            foreach (var cell in cells) Assert.That(cell.Color.R, Is.EqualTo(Orange.R).Within(1));
        }

        [Test]
        public void 얼굴이_준비될_때까지_빔을_모은다()
        {
            var show = new BeamShow(LeftHalf(), 1);
            for (int f = 0; f < 60 * 30; f++) show.Tick(Frame);
            Assert.That(show.Stage, Is.EqualTo(BeamStage.Charge));

            show.IsReady = true;
            show.Tick(Frame);
            Assert.That(show.Stage, Is.EqualTo(BeamStage.Fire));
        }

        [Test]
        public void 얼굴이_바로_와도_모으는_장면은_보여_준다()
        {
            var show = new BeamShow(LeftHalf(), 1) { IsReady = true };
            for (int f = 0; f < 60; f++) show.Tick(Frame);

            Assert.That(show.Stage, Is.EqualTo(BeamStage.Charge));
        }

        [Test]
        public void 조각이_순간이동하지_않는다()
        {
            var show = new BeamShow(LeftHalf(), 1) { IsReady = true };
            RunUntil(show, BeamStage.Extrude);
            var before = Enumerable.Range(0, show.Cells.Count).Select(show.Cell).ToArray();
            while (show.Stage < BeamStage.Hold)
            {
                show.Tick(Frame);
                for (int i = 0; i < before.Length; i++)
                {
                    var now = show.Cell(i);
                    if (now.Size > 0f && before[i].Size > 0f)
                        Assert.That((now.Position - before[i].Position).Length, Is.LessThan(0.3f), $"{show.Stage} {i}번");
                    before[i] = now;
                }
            }
        }

        [Test]
        public void 끝나면_조각과_사진은_사라지고_네모냥이만_남는다()
        {
            var show = new BeamShow(LeftHalf(), 1) { IsReady = true };
            RunUntil(show, BeamStage.Hold);

            Assert.That(show.CatScale, Is.EqualTo(1f));
            Assert.That(show.PhotoScale, Is.Zero);
            Assert.That(show.Cell(0).Size, Is.Zero);
            Assert.That(show.Ring(0).Size, Is.Zero);

            RunUntil(show, BeamStage.Done);
        }
    }
}
