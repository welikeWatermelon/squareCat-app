using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>에디터에서 쓰는 가짜 지도. 자리와 상관없이 늘 같은 길을 그린다.</summary>
    public sealed class SketchMapPainter : IMapPainter
    {
        public Task<Texture2D> DrawAsync(GeoPoint center, int width, int height, bool isDark)
        {
            Color32 land = Bridge.ToColor(isDark ? 0x2A3B31 : 0xECEFE0), road = Bridge.ToColor(isDark ? 0x42584B : 0xFFFFFF);
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    bool isRoad = Mathf.Abs(y - height * 0.6f - x * 0.07f) < 6f || Mathf.Abs(x - width * 0.45f + y * 0.2f) < 6f;
                    pixels[y * width + x] = isRoad ? road : land;
                }
            return Task.FromResult(Pictures.ToTexture(new PixelGrid<Color32>(pixels, width, height)));
        }
    }
}
