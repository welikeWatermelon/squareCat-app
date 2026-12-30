using System;

namespace SquareCat.Core
{
    /// <summary>
    /// 서버 없이 앱의 전체 흐름을 눌러 볼 때 쓰는 가짜 화가. 사진의 색만 가져오고 얼굴은 코드로 그린다.
    /// 실제 얼굴은 서버가 Gemini로 그린다.
    /// </summary>
    public static class DemoArtist
    {
        public const int FaceSize = 128;

        private static readonly Rgb Dark = new Rgb(0x33292A), White = new Rgb(0xF8F3EA);
        private static readonly Lid[] Lids = { Lid.Frown, Lid.Sharp, Lid.Round, Lid.Sleepy, Lid.Droopy };
        private static readonly string[] Patterns = { "solid", "tabby", "tuxedo", "calico" };
        private static readonly string[] Ears = { "pointy", "folded", "tippedLeft", "pointy" };
        private static readonly string[] Heads = { "normal", "wide", "narrow" };
        private static readonly string[] Accessories = { "none", "collarBell", "scarf", "none", "nameTag", "collar" };
        private static readonly string[] AccessoryColors = { "#C8463C", "#2F6F8F", "#E0A030", "#5B7F4B" };

        /// <summary>사진마다 다르지만, 같은 사진이면 항상 같은 생김새가 나온다.</summary>
        public static CatTraits Imagine(Rgb coat, int seed)
        {
            var random = new Random(seed);
            string pattern = Pick(random, Patterns);
            return new CatTraits
            {
                pattern = pattern,
                baseColor = Hex(pattern == "calico" ? White : coat),
                markColor = Hex(Rgb.Mix(coat, Dark, 0.55f)),
                patchColor = Hex(Rgb.Mix(coat, new Rgb(0xDB8A3E), 0.6f)),
                chestColor = Hex(White),
                ears = Pick(random, Ears),
                headWidth = Pick(random, Heads),
                accessory = Pick(random, Accessories),
                accessoryColor = Pick(random, AccessoryColors),
                charmColor = "#D9A93A",
            };
        }

        /// <summary>RGBA, 맨 위 줄부터.</summary>
        public static byte[] DrawFace(CatTraits traits, int seed)
        {
            var random = new Random(seed);
            var paint = CatAppearance.ToPaint(traits, null);
            var iris = new Rgb(new[] { 0x9FB34A, 0xD9A233, 0x6FA7B8 }[random.Next(3)]);
            var lid = Pick(random, Lids);

            var rgba = new byte[FaceSize * FaceSize * 4];
            for (int y = 0; y < FaceSize; y++)
                for (int x = 0; x < FaceSize; x++)
                {
                    float a = (x + 0.5f) / FaceSize * 2f - 1f, b = 1f - (y + 0.5f) / FaceSize * 2f;
                    var color = FaceSketch.ColorAt(a * FaceSketch.HalfWidth, b * FaceSketch.HalfWidth, iris, lid)
                        ?? CoatAt(paint, a, b);
                    int i = (y * FaceSize + x) * 4;
                    rgba[i] = color.R;
                    rgba[i + 1] = color.G;
                    rgba[i + 2] = color.B;
                    rgba[i + 3] = 255;
                }
            return rgba;
        }

        private static Rgb CoatAt(CatPaint paint, float a, float b)
        {
            float side = Math.Abs(a);
            if (b < -0.18f && side < 0.36f - (b + 0.18f) * 0.2f) return Rgb.Mix(paint.Base, White, 0.85f); // 주둥이
            switch (paint.Pattern)
            {
                case Pattern.Tabby:
                    return b > 0.45f && (side < 0.06f || Math.Abs(side - 0.26f) < 0.05f) ? paint.Mark : paint.Base;
                case Pattern.Calico:
                    return b > 0.1f && a > 0.12f ? paint.Mark : b > 0.1f && a < -0.12f ? paint.Patch : paint.Base;
                case Pattern.Tuxedo:
                    return side < 0.07f + Math.Max(0f, -b) * 0.6f ? White : paint.Base;
                default:
                    return paint.Base;
            }
        }

        private static T Pick<T>(Random random, T[] items) => items[random.Next(items.Length)];

        private static string Hex(Rgb c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";
    }
}
