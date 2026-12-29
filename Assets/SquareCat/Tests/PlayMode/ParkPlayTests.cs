using System.Collections;
using System.Linq;
using SquareCat.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace SquareCat.Tests
{
    /// <summary>DEV-1 완료 기준을 Unity 안에서 그대로 확인한다.</summary>
    public class ParkPlayTests
    {
        private GameObject _camera, _root;
        private ParkController _park;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _camera = new GameObject("TestCamera");
            _root = new GameObject("Park");
            _park = _root.AddComponent<ParkController>();
            _park.Configure(null, _camera.AddComponent<Camera>());
            yield return null;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Object.Destroy(_root);
            Object.Destroy(_camera);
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
            var before = a.CoatTexture.GetPixels32();

            a.SetPaint(CatPaint.Presets.First(p => p != a.Cat.Paint && p != paintB));
            a.SetBody(a.Cat.Body.Type == BodyType.Slim ? BodyType.Chubby : BodyType.Slim);
            a.SetLook(new CatLook { Accessory = Accessory.Scarf });
            var lookB = b.Cat.Look;
            yield return null;

            Assert.That(b.Cat.Look, Is.SameAs(lookB));
            Assert.That(a.CoatTexture.GetPixels32().SequenceEqual(before), Is.False);
            Assert.That(b.Cat.Paint, Is.SameAs(paintB));
            Assert.That(b.Cat.Body, Is.SameAs(bodyB));
            Assert.That(a.GetComponentsInChildren<MeshRenderer>().Length, Is.EqualTo(a.Cat.Body.Parts.Count));
        }
    }
}
