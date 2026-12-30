using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SquareCat.Core;

namespace SquareCat.Tests
{
    public class BeamShowTests
    {
        private const float Frame = 1f / 60f;
        private const int Side = BeamCells.GridSize * 6;
        private static readonly Rgb Orange = new Rgb(0xD68E4A), Black = new Rgb(0);

        /// <summary>왼쪽에만 고양이가 있는 누끼.</summary>
        private static List<BeamCell> LeftPart(int catWidth)
        {
            var alpha = new byte[Side * Side];
            for (int i = 0; i < alpha.Length; i++) alpha[i] = i % Side < catWidth ? (byte)255 : (byte)0;
            return BeamCells.Find(new PixelGrid<byte>(alpha, Side, Side), (x, y) => x < catWidth ? Orange : Black);
        }

        private static BeamShow NewShow(bool isCalm = false) => new BeamShow(LeftPart(Side / 2), 1, false, isCalm);

        private static float RunUntil(BeamShow show, BeamStage stage)
        {
            int frames = 0;
            for (; frames < 60 * 20 && show.Stage != stage; frames++) show.Tick(Frame);
            Assert.That(show.Stage, Is.EqualTo(stage));
            return frames * Frame;
        }

        [Test]
        public void 고양이가_있는_칸만_조각이_된다()
        {
            var cells = LeftPart(Side / 2);

            Assert.That(cells.Count, Is.EqualTo(BeamCells.GridSize * BeamCells.GridSize / 2));
            Assert.That(cells.Max(c => c.U), Is.LessThan(0.5f));
        }

        [Test]
        public void 가장자리_조각에_투명한_자리의_검정이_섞이지_않는다()
        {
            foreach (var cell in LeftPart(Side / 2 - 3)) Assert.That(cell.Color.R, Is.EqualTo(Orange.R).Within(1));
        }

        [Test]
        public void 기준서의_시간대로_기다리는_장면까지_간다()
        {
            Assert.That(RunUntil(NewShow(), BeamStage.Wait), Is.EqualTo(2.8f).Within(0.1f));
        }

        [Test]
        public void 얼굴이_오고_이름도_다_적어야_칠을_입힌다()
        {
            var show = NewShow();
            RunUntil(show, BeamStage.Wait);
            show.IsDrawn = true;
            for (int f = 0; f < 60 * 5; f++) show.Tick(Frame);
            Assert.That(show.Stage, Is.EqualTo(BeamStage.Wait));
            Assert.That(show.IsAsking, Is.True);

            show.IsNamed = true;
            Assert.That(show.IsAsking, Is.False);
            show.Tick(Frame);
            Assert.That(show.Stage, Is.EqualTo(BeamStage.Return));

            show = NewShow();
            show.IsNamed = true;
            RunUntil(show, BeamStage.Wait);
            for (int f = 0; f < 60 * 5; f++) show.Tick(Frame);
            Assert.That(show.Stage, Is.EqualTo(BeamStage.Wait));
            Assert.That(show.Step, Is.EqualTo(1));
        }

        [Test]
        public void 누를_때까지_네모냥이를_보여_준다()
        {
            var show = NewShow();
            show.IsNamed = show.IsDrawn = true;
            RunUntil(show, BeamStage.Hold);
            for (int f = 0; f < 60 * 30; f++) show.Tick(Frame);

            Assert.That(show.Stage, Is.EqualTo(BeamStage.Hold));
            Assert.That(show.CatSize, Is.GreaterThan(1f));
            Assert.That(show.CoatLine, Is.EqualTo(1f));
            Assert.That(show.PartOffset(CatPart.Head).Length, Is.Zero);
            Assert.That(show.PartScale(CatPart.Collar), Is.EqualTo(1f));
        }

        [Test]
        public void 움직임이_뚝_끊기지_않는다()
        {
            var show = NewShow();
            show.IsNamed = show.IsDrawn = true;
            RunUntil(show, BeamStage.Flatten);
            var parts = (CatPart[])Enum.GetValues(typeof(CatPart));
            var cells = Enumerable.Range(0, show.Cells.Count).Select(show.Cell).ToArray();
            var offsets = parts.Select(show.PartOffset).ToArray();
            var tile = show.Tile;
            while (show.Stage < BeamStage.Hold)
            {
                show.Tick(Frame);
                string when = $"{show.Stage} {show.StageTime:0.00}";
                Assert.That(Math.Abs(show.Tile.CenterY - tile.CenterY), Is.LessThan(40f), when);
                tile = show.Tile;
                for (int i = 0; i < cells.Length; i++)
                {
                    var now = show.Cell(i);
                    if (now.Size > 0.01f && cells[i].Size > 0.01f)
                        Assert.That((now.Position - cells[i].Position).Length, Is.LessThan(0.25f), when);
                    cells[i] = now;
                }
                for (int i = 0; i < parts.Length; i++)
                {
                    var now = show.PartOffset(parts[i]);
                    // 커지기 전에는 보이지 않는다.
                    if (show.Stage > BeamStage.Build)
                        Assert.That((now - offsets[i]).Length, Is.LessThan(0.25f), $"{when} {parts[i]}");
                    offsets[i] = now;
                }
            }
        }

        [Test]
        public void 동작_줄이기가_켜져_있으면_짧게_끝_모습만_보여_준다()
        {
            var show = NewShow(isCalm: true);
            Assert.That(RunUntil(show, BeamStage.Wait), Is.LessThan(1f));
            show.IsNamed = show.IsDrawn = true;
            RunUntil(show, BeamStage.Assemble);

            Assert.That(show.PartOffset(CatPart.Head).Length, Is.Zero);
            Assert.That(show.Flash, Is.Zero);
        }
    }
}
