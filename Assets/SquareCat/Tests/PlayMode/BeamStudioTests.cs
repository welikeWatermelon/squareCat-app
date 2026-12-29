using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace SquareCat.Tests
{
    public class BeamStudioTests
    {
        private static readonly Color Tile = new Color32(0x27, 0x53, 0x3C, 255);

        private Material _surface;
        private GameObject _sun;
        private BeamShow _show;
        private BeamStudio _studio;

        [SetUp]
        public void SetUp()
        {
            _surface = Surfaces.CreateDefault();
            _sun = new GameObject("Sun");
            new ParkLighting(_sun.AddComponent<Light>()).Set(LightMood.Studio);
            var cells = new List<BeamCell> { new BeamCell(0.3f, 0.2f, new Rgb(0xD68E4A)), new BeamCell(0.6f, 0.7f, new Rgb(0)) };
            _show = new BeamShow(cells, 1);
            _studio = new BeamStudio(_show, BodyType.Normal, _surface, Tile);
        }

        [TearDown]
        public void TearDown()
        {
            _studio.Dispose();
            Object.Destroy(_sun);
            Object.Destroy(_surface);
        }

        [UnityTest]
        public IEnumerator 얼굴이_도착하면_칠한_네모냥이를_찍고_배경은_투명하다()
        {
            Assert.That(_studio.PaintedPicture, Is.Null);
            var paint = CatPaint.Presets[0];
            var outfit = new Outfit { Paint = paint, Look = new CatLook(), Coat = PaintAtlas.Render(paint) };
            _studio.Dress(outfit, PaintAtlas.Render(paint.WithoutFace()));
            _show.IsNamed = _show.IsDrawn = true;

            for (float left = 15f; left > 0f && _show.Stage != BeamStage.Hold; left -= Time.deltaTime)
            {
                _show.Tick(Time.deltaTime);
                _studio.Move(Time.deltaTime);
                yield return null;
            }
            Assert.That(_show.Stage, Is.EqualTo(BeamStage.Hold));
            yield return new WaitForEndOfFrame();

            var picture = Read((RenderTexture)_studio.PaintedPicture);
            Assert.That(picture.GetPixel(2, 2).a, Is.EqualTo(0f), "모서리가 투명해야 뒤의 받침이 보인다");
            Assert.That(picture.GetPixel(picture.width / 2, picture.height / 2).a, Is.EqualTo(1f).Within(0.01f));
            Object.Destroy(picture);
        }

        private static Texture2D Read(RenderTexture source)
        {
            var previous = RenderTexture.active;
            RenderTexture.active = source;
            var picture = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
            picture.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
            picture.Apply();
            RenderTexture.active = previous;
            return picture;
        }
    }
}
