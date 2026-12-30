using System;

namespace SquareCat.Core
{
    /// <summary>누끼의 투명도를 보고 고양이가 있는 자리를 찾고, 거기에 맞춰 자를 자리를 정한다.</summary>
    public static class CatFrame
    {
        private const byte Solid = 128;
        private const float Margin = 0.1f, PreviewMargin = 0.2f;

        /// <summary>고양이만 딱 맞게 두른 자리. 고양이가 없으면 null.</summary>
        public static PixelRect? Find(PixelGrid<byte> alpha)
        {
            int left = alpha.Width, right = -1, bottom = alpha.Height, top = -1;
            for (int y = 0; y < alpha.Height; y++)
                for (int x = 0; x < alpha.Width; x++)
                {
                    if (alpha[x, y] < Solid) continue;
                    left = Math.Min(left, x);
                    right = Math.Max(right, x);
                    bottom = Math.Min(bottom, y);
                    top = Math.Max(top, y);
                }
            return right < 0 ? (PixelRect?)null : new PixelRect(left, bottom, right - left + 1, top - bottom + 1);
        }

        /// <summary>고양이가 가운데 오는 정사각형. 서버로 보내고 저장할 사진에 쓴다.</summary>
        public static PixelRect Square(PixelRect cat)
        {
            int size = (int)(Math.Max(cat.Width, cat.Height) * (1f + Margin * 2f));
            return Around(cat, size, size);
        }

        /// <summary>
        /// 확인 화면에 보여 줄 자리. 되도록 원래 사진을 넓게 보여 주되, 고양이는 잘리지 않게 한다.
        /// </summary>
        /// <param name="aspect">너비 ÷ 높이.</param>
        public static PixelRect Preview(PixelRect cat, int pictureWidth, int pictureHeight, float aspect)
        {
            float room = 1f + PreviewMargin * 2f;
            float height = Math.Max(cat.Height * room, cat.Width * room / aspect);
            height = Math.Max(height, Math.Min(pictureHeight, pictureWidth / aspect));
            int width = (int)(height * aspect);
            var rect = Around(cat, width, (int)height);
            return new PixelRect(
                Inside(rect.X, width, pictureWidth), Inside(rect.Y, (int)height, pictureHeight), width, (int)height);
        }

        private static PixelRect Around(PixelRect cat, int width, int height) =>
            new PixelRect(cat.X + (cat.Width - width) / 2, cat.Y + (cat.Height - height) / 2, width, height);

        /// <summary>사진보다 작으면 사진 안으로 밀어 넣고, 크면 가운데에 둔다.</summary>
        private static int Inside(int start, int size, int whole) =>
            size > whole ? (whole - size) / 2 : Math.Max(0, Math.Min(start, whole - size));
    }
}
