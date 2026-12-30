using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>Core의 값을 Unity의 값으로 바꾼다.</summary>
    internal static class Bridge
    {
        public static Vector3 ToVector(V3 v) => new Vector3(v.X, v.Y, v.Z);
        public static Color ToColor(Rgb c) => new Color32(c.R, c.G, c.B, 255);
        public static Color ToColor(int hex) => ToColor(new Rgb(hex));
    }
}
