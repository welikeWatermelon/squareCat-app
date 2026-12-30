using NUnit.Framework;
using SquareCat.Core;

namespace SquareCat.Tests
{
    public class CatAppearanceTests
    {
        [Test]
        public void 서버가_준_값으로_칠과_모양을_만든다()
        {
            var traits = new CatTraits
            {
                pattern = "calico",
                baseColor = "#F7F1E7",
                markColor = "#453c39",
                ears = "tippedLeft",
                headWidth = "wide",
                accessory = "nameTag",
                accessoryColor = "#C9833B",
            };

            var paint = CatAppearance.ToPaint(traits, null);
            var look = CatAppearance.ToLook(traits);

            Assert.That(paint.Pattern, Is.EqualTo(Pattern.Calico));
            Assert.That(paint.Mark, Is.EqualTo(new Rgb(0x453C39)));
            Assert.That(look.Ears, Is.EqualTo(EarStyle.TippedLeft));
            Assert.That(look.Head, Is.EqualTo(HeadWidth.Wide));
            Assert.That(look.Accessory, Is.EqualTo(Accessory.NameTag));
            Assert.That(look.AccessoryColor, Is.EqualTo(new Rgb(0xC9833B)));
        }

        [TestCase("rainbow")]
        [TestCase("99")]
        [TestCase("")]
        [TestCase(null)]
        public void 모르는_값이_와도_기본_모습으로_나온다(string unknown)
        {
            var traits = new CatTraits { pattern = unknown, baseColor = unknown, ears = unknown, accessory = unknown };

            Assert.That(CatAppearance.ToPaint(traits, null).Pattern, Is.EqualTo(Pattern.Solid));
            Assert.That(CatAppearance.ToLook(traits).Ears, Is.EqualTo(EarStyle.Pointy));
            Assert.That(CatAppearance.ToLook(traits).Accessory, Is.EqualTo(Accessory.None));
        }

        [Test]
        public void 무늬_색이_없으면_바탕색으로_채운다()
        {
            var paint = CatAppearance.ToPaint(new CatTraits { baseColor = "#112233", markColor = "oops" }, null);

            Assert.That(paint.Mark, Is.EqualTo(new Rgb(0x112233)));
        }
    }
}
