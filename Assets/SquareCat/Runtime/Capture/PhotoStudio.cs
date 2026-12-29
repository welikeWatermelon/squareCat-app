using System;
using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SquareCat
{
    /// <summary>사진을 바로 세우고, 고양이를 오려 내고, 고양이에 맞춰 자른다. 모두 폰 안에서 한다.</summary>
    public sealed class PhotoStudio
    {
        /// <summary>확인 화면에 보여 줄 그림의 너비 ÷ 높이.</summary>
        public const float PreviewAspect = 3f / 4f;

        private const int WorkingSide = 1600, PhotoSide = 1024, CutoutSide = 384, PreviewSide = 1024;
        private const float OutlineWidth = 7f / 268f; // 그림 너비에 대한 흰 테두리의 두께. 디자인 기준서 9번

        private static readonly Color32 White = new Color32(255, 255, 255, 255);
        private static readonly Color32 Shade = new Color32(0x10, 0x22, 0x19, 255);
        private const float ShadeStrength = 0.58f;

        private readonly ICutoutMaker _cutoutMaker;

        public PhotoStudio(ICutoutMaker cutoutMaker) => _cutoutMaker = cutoutMaker;

        /// <summary>고양이를 찾지 못하면 null.</summary>
        public Task<CatPhoto> FromCameraAsync(PixelGrid<Color32> picture) => PrepareAsync(
            Pictures.Shrink(picture, WorkingSide), new CatPhoto { IsFresh = true, TakenOn = DateTimeOffset.Now });

        /// <summary>파일을 읽지 못하면 UnreadablePhotoException, 고양이를 찾지 못하면 null.</summary>
        public Task<CatPhoto> FromFileAsync(byte[] file)
        {
            var texture = Pictures.Open(file);
            if (texture == null) throw new UnreadablePhotoException();
            var picture = Pictures.Shrink(Pictures.Read(texture), WorkingSide);
            Object.Destroy(texture);

            var info = JpegExif.Read(file);
            var takenOn = info.TakenOn is DateTime date ? new DateTimeOffset(date) : (DateTimeOffset?)null;
            return PrepareAsync(
                picture.Upright(info.Orientation), new CatPhoto { TakenAt = info.TakenAt, TakenOn = takenOn });
        }

        private async Task<CatPhoto> PrepareAsync(PixelGrid<Color32> picture, CatPhoto result)
        {
            var alpha = await _cutoutMaker.FindCatAsync(picture);
            if (alpha == null || !(CatFrame.Find(alpha) is PixelRect cat)) return null;

            var square = CatFrame.Square(cat);
            var photo = picture.Crop(square);
            result.Photo = Pictures.ToJpeg(Pictures.Shrink(photo, PhotoSide));

            var small = Pictures.Shrink(photo, CutoutSide);
            var smallAlpha = Resize(alpha.Crop(square, 0), small.Width, small.Height);
            result.Cutout = Pictures.ToPng(CutOut(small, smallAlpha));
            result.Sticker = Pictures.ToPng(CutOut(small, smallAlpha, Sticker.Outline(smallAlpha, small.Width * OutlineWidth)));

            var wide = CatFrame.Preview(cat, picture.Width, picture.Height, PreviewAspect);
            var preview = Pictures.Shrink(picture.Crop(wide), PreviewSide);
            var previewAlpha = Resize(alpha.Crop(wide, 0), preview.Width, preview.Height);
            float catWidth = (float)Math.Max(cat.Width, cat.Height) / wide.Width * preview.Width;
            result.Preview = Pictures.ToJpeg(
                Spotlight(preview, previewAlpha, Sticker.Outline(previewAlpha, catWidth * OutlineWidth)));
            return result;
        }

        private static PixelGrid<Color32> CutOut(PixelGrid<Color32> picture, PixelGrid<byte> alpha) =>
            Map(picture, (color, i) =>
            {
                color.a = alpha.Pixels[i];
                return color.a == 0 ? default : color;
            });

        /// <param name="outline">흰 테두리까지 포함한 투명도.</param>
        private static PixelGrid<Color32> CutOut(
            PixelGrid<Color32> picture, PixelGrid<byte> alpha, PixelGrid<byte> outline) =>
            Map(picture, (color, i) =>
            {
                var framed = Color32.Lerp(White, color, alpha.Pixels[i] / 255f);
                framed.a = outline.Pixels[i];
                return framed; // 투명한 자리도 흰색으로 두어야 가장자리가 어두워지지 않는다.
            });

        /// <summary>사진은 어둡게 하고 고양이만 흰 테두리를 둘러 밝게 남긴다.</summary>
        private static PixelGrid<Color32> Spotlight(
            PixelGrid<Color32> picture, PixelGrid<byte> alpha, PixelGrid<byte> outline) =>
            Map(picture, (color, i) =>
            {
                var framed = Color32.Lerp(White, color, alpha.Pixels[i] / 255f);
                return Color32.Lerp(Color32.Lerp(color, Shade, ShadeStrength), framed, outline.Pixels[i] / 255f);
            });

        private static PixelGrid<Color32> Map(PixelGrid<Color32> picture, Func<Color32, int, Color32> change)
        {
            var pixels = new Color32[picture.Pixels.Length];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = change(picture.Pixels[i], i);
            return new PixelGrid<Color32>(pixels, picture.Width, picture.Height);
        }

        private static PixelGrid<byte> Resize(PixelGrid<byte> alpha, int width, int height)
        {
            var pixels = new byte[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    pixels[y * width + x] = alpha[x * alpha.Width / width, y * alpha.Height / height];
            return new PixelGrid<byte>(pixels, width, height);
        }
    }
}
