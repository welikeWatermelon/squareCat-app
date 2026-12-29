using System;
using System.Globalization;

namespace SquareCat.Core
{
    public readonly struct Rgb : IEquatable<Rgb>
    {
        public readonly byte R, G, B;
        public Rgb(int hex) { R = (byte)(hex >> 16); G = (byte)(hex >> 8); B = (byte)hex; }
        /// <summary>"#RRGGBB"를 읽는다.</summary>
        public static bool TryParse(string text, out Rgb color)
        {
            color = default;
            if (text == null || text.Length != 7 || text[0] != '#') return false;
            if (!int.TryParse(text.Substring(1), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int hex))
                return false;
            color = new Rgb(hex);
            return true;
        }

        public static Rgb Mix(Rgb a, Rgb b, float t) => new Rgb(
            (int)(a.R + (b.R - a.R) * t + 0.5f) << 16 |
            (int)(a.G + (b.G - a.G) * t + 0.5f) << 8 |
            (int)(a.B + (b.B - a.B) * t + 0.5f));
        public bool Equals(Rgb o) => R == o.R && G == o.G && B == o.B;
        public override bool Equals(object o) => o is Rgb c && Equals(c);
        public override int GetHashCode() => R << 16 | G << 8 | B;
    }
}
