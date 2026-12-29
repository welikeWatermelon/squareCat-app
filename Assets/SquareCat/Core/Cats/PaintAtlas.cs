using System;

namespace SquareCat.Core
{
    /// <summary>
    /// 고양이 한 마리의 칠 = 텍스처 1장. 모든 고양이가 같은 칸 배치(UV)를 쓰므로
    /// 텍스처만 갈아 끼우면 다른 고양이가 된다. 서버가 만들 칠도 이 배치를 따르게 된다.
    /// 머리·몸통은 면마다 256px, 다리·꼬리·귀는 64px.
    /// </summary>
    public static class PaintAtlas
    {
        public const int Size = 1024;
        private const int Big = 256, Small = 64, SmallTop = 3 * Big;
        private const float Inset = 1f; // 옆 칸 색이 번지지 않게 안쪽 1px만 쓴다.

        public static bool IsPainted(CatPart part) => part <= CatPart.EarR;

        /// <summary>칸의 픽셀 위치. y는 아래에서 위로 센다(Unity 텍스처와 같다).</summary>
        public static void TilePixels(CatPart part, BoxFace face, out int x, out int y, out int size)
        {
            if (!IsPainted(part)) throw new ArgumentException(part + "은(는) 칠이 아니라 부품이에요.");
            if (part <= CatPart.Body)
            {
                int i = (int)part * 6 + (int)face;
                size = Big;
                x = i % 4 * Big;
                y = i / 4 * Big;
            }
            else
            {
                int i = ((int)part - 2) * 6 + (int)face;
                size = Small;
                x = i % 16 * Small;
                y = SmallTop + i / 16 * Small;
            }
        }

        public static UvRect TileUv(CatPart part, BoxFace face)
        {
            TilePixels(part, face, out int x, out int y, out int size);
            return new UvRect((x + Inset) / Size, (y + Inset) / Size,
                (size - 2 * Inset) / Size, (size - 2 * Inset) / Size);
        }

        /// <summary>RGBA32, 아래 줄부터. Texture2D.SetPixelData에 그대로 넣을 수 있다.</summary>
        public static byte[] Render(CatPaint paint)
        {
            var pixels = new byte[Size * Size * 4];
            for (int i = 0; i < pixels.Length; i += 4) Write(pixels, i, paint.Base);

            for (var part = CatPart.Head; part <= CatPart.EarR; part++)
                for (int f = 0; f < 6; f++)
                {
                    var face = (BoxFace)f;
                    var frame = FaceFrame.Get(face);
                    TilePixels(part, face, out int x0, out int y0, out int size);
                    float inner = size - 2 * Inset;
                    bool drawnFace = paint.Face != null && part == CatPart.Head && face == BoxFace.PosZ;
                    for (int y = 0; y < size; y++)
                        for (int x = 0; x < size; x++)
                        {
                            float a = Clamp1((x + 0.5f - Inset) / inner * 2f - 1f);
                            float b = Clamp1((y + 0.5f - Inset) / inner * 2f - 1f);
                            var p = frame.PointAt(a, b);
                            var color = drawnFace ? paint.FaceColorAt(a, b, 2f / inner, p) : paint.ColorAt(part, face, p);
                            Write(pixels, ((y0 + y) * Size + x0 + x) * 4, color);
                        }
                }
            return pixels;
        }

        private static float Clamp1(float v) => v < -1f ? -1f : v > 1f ? 1f : v;

        private static void Write(byte[] p, int i, Rgb c)
        {
            p[i] = c.R; p[i + 1] = c.G; p[i + 2] = c.B; p[i + 3] = 255;
        }
    }
}
