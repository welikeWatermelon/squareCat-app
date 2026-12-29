using NUnit.Framework;
using SquareCat.Core;

namespace SquareCat.Tests
{
    public class KoreanTests
    {
        [TestCase("호두", "호두를 지울까요?")]
        [TestCase("먹물", "먹물을 지울까요?")]
        [TestCase("Coco", "Coco를 지울까요?")]
        [TestCase("냥3", "냥3을 지울까요?")]
        [TestCase("냥2", "냥2를 지울까요?")]
        public void 받침에_맞춰_조사를_붙인다(string name, string expected)
        {
            Assert.That(Texts.DeleteTitle(name), Is.EqualTo(expected));
        }

        [Test]
        public void 비어_있는_정보는_빼고_잇는다()
        {
            Assert.That(Texts.Join("놀이터", "", "12월 21일"), Is.EqualTo("놀이터 · 12월 21일"));
            Assert.That(Texts.Join("", ""), Is.Empty);
        }
    }
}
