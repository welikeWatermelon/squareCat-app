using System;

namespace SquareCat.Core
{
    public readonly struct Rgb : IEquatable<Rgb>
    {
        public readonly byte R, G, B;
        public Rgb(int hex) { R = (byte)(hex >> 16); G = (byte)(hex >> 8); B = (byte)hex; }
        public static Rgb Mix(Rgb a, Rgb b, float t) => new Rgb(
            (int)(a.R + (b.R - a.R) * t + 0.5f) << 16 |
            (int)(a.G + (b.G - a.G) * t + 0.5f) << 8 |
            (int)(a.B + (b.B - a.B) * t + 0.5f));
        public bool Equals(Rgb o) => R == o.R && G == o.G && B == o.B;
        public override bool Equals(object o) => o is Rgb c && Equals(c);
        public override int GetHashCode() => R << 16 | G << 8 | B;
    }
}
