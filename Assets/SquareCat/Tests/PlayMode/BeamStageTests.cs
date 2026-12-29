using System.Collections;
using NUnit.Framework;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.TestTools;

namespace SquareCat.Tests
{
    public class BeamStageTests
    {
        private const int Size = 64;

        private Material _surface;
        private BeamStageView _stage;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            var pixels = new Color32[Size * Size];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = new Color32(214, 142, 74, (byte)(i % Size < Size / 2 ? 255 : 0));
            var picture = new PixelGrid<Color32>(pixels, Size, Size);

            _surface = Surfaces.CreateDefault();
            _stage = BeamStageView.Create(_surface, Pictures.ToJpeg(picture), Pictures.ToPng(picture));
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Object.Destroy(_stage.gameObject);
            Object.Destroy(_surface);
            yield return null;
        }

        [UnityTest]
        public IEnumerator 얼굴이_준비되면_빔을_쏘고_네모냥이가_나온다()
        {
            Assert.That(_stage.Show.Cells.Count, Is.EqualTo(BeamShow.GridSize * BeamShow.GridSize / 2));
            Assert.That(_stage.GetComponentInChildren<CatView>(true), Is.Null);

            var paint = CatPaint.Presets[0];
            _stage.Reveal(BodyType.Normal, paint, new CatLook(), null);
            float startedAt = Time.time;
            yield return new WaitUntil(() => _stage.Show.Stage == BeamStage.Hold || Time.time - startedAt > 15f);

            Assert.That(_stage.Show.Stage, Is.EqualTo(BeamStage.Hold));
            Assert.That(_stage.GetComponentInChildren<CatView>().transform.lossyScale.x, Is.GreaterThan(1f));
        }
    }
}
