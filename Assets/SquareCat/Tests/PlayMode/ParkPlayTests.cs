using System.Collections;
using System.Linq;
using NUnit.Framework;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.TestTools;

namespace SquareCat.Tests
{
    public class ParkPlayTests
    {
        private GameObject _camera, _sun, _root;
        private Material _surface;
        private ParkController _park;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _camera = new GameObject("TestCamera");
            _sun = new GameObject("TestSun");
            _root = new GameObject("Park");
            _surface = Surfaces.CreateDefault();
            _park = _root.AddComponent<ParkController>();
            _park.Init(_surface, _surface, _camera.AddComponent<Camera>(), _sun.AddComponent<Light>(), 7);
            for (int i = 0; i < 5; i++) _park.AddSample();
            yield return null;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Object.Destroy(_root);
            Object.Destroy(_camera);
            Object.Destroy(_sun);
            Object.Destroy(_surface);
            yield return null;
        }

        [UnityTest]
        public IEnumerator 세_마리_이상이_돌아다닌다()
        {
            var start = _park.Views.Select(v => v.transform.position).ToArray();
            yield return new WaitForSeconds(6f);
            int moved = _park.Views.Where((v, i) => Vector3.Distance(v.transform.position, start[i]) > 0.3f).Count();
            Assert.That(moved, Is.GreaterThanOrEqualTo(3));
        }

        [UnityTest]
        public IEnumerator 화면에서_누른_고양이가_반응한다()
        {
            var cam = _camera.GetComponent<Camera>();
            // 카메라에 가장 가까운 고양이는 다른 고양이나 나무에 가려지지 않는다.
            var target = _park.Views.OrderBy(v => v.transform.position.z).First();
            var center = target.transform.TransformPoint(target.GetComponent<BoxCollider>().center);
            var tapped = _park.TapAt(cam.WorldToScreenPoint(center));
            Assert.That(tapped, Is.SameAs(target));
            Assert.That(target.Cat.State, Is.EqualTo(CatState.React));
            yield return null;
        }

        [UnityTest]
        public IEnumerator 한_마리의_칠과_체형과_악세사리만_바뀐다()
        {
            CatView a = _park.Views[0], b = _park.Views[1];
            var paintB = b.Cat.Paint;
            var bodyB = b.Cat.Body;
            var lookB = b.Cat.Look;
            var before = a.CoatTexture.GetPixels32();

            a.SetPaint(CatPaint.Presets.First(p => p != a.Cat.Paint && p != paintB));
            a.SetBody(a.Cat.Body.Type == BodyType.Slim ? BodyType.Chubby : BodyType.Slim);
            a.SetLook(new CatLook { Accessory = Accessory.Scarf });
            yield return null;

            Assert.That(b.Cat.Look, Is.SameAs(lookB));
            Assert.That(a.CoatTexture.GetPixels32().SequenceEqual(before), Is.False);
            Assert.That(b.Cat.Paint, Is.SameAs(paintB));
            Assert.That(b.Cat.Body, Is.SameAs(bodyB));
            Assert.That(a.GetComponentsInChildren<MeshRenderer>().Length, Is.EqualTo(a.Cat.Body.Parts.Count));
        }

        [UnityTest]
        public IEnumerator 입양한_고양이가_하늘에서_떨어지고_내보내면_사라진다()
        {
            var cat = _park.AddSample();
            _park.DropIn(cat);
            Assert.That(cat.Cat.State, Is.EqualTo(CatState.Arrive));

            yield return new WaitForSeconds(CatPose.ArriveSeconds + 0.5f);
            Assert.That(cat.Cat.State, Is.Not.EqualTo(CatState.Arrive));

            _park.Remove(cat);
            yield return null;
            Assert.That(cat == null, Is.True);
            Assert.That(_park.Views.Count, Is.EqualTo(5));
        }
    }
}
