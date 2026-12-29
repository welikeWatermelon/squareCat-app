using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>사진을 바로 세우고, 고양이를 오려 내고, 고양이에 맞춰 자른다.</summary>
    public sealed class PhotoStudio
    {
        private const int WorkingSide = 1600, PhotoSide = 1024, CutoutSide = 384;

        private readonly ICutoutMaker _cutoutMaker;

        public PhotoStudio(ICutoutMaker cutoutMaker) => _cutoutMaker = cutoutMaker;

        /// <summary>고양이를 찾지 못하면 null.</summary>
        public Task<CatPhoto> FromCameraAsync(PixelGrid<Color32> picture) =>
            PrepareAsync(Pictures.Shrink(picture, WorkingSide), new CatPhoto { IsFresh = true });

        /// <summary>파일을 읽지 못하면 UnreadablePhotoException, 고양이를 찾지 못하면 null.</summary>
        public Task<CatPhoto> FromFileAsync(byte[] file)
        {
            var texture = Pictures.Open(file);
            if (texture == null) throw new UnreadablePhotoException();
            var picture = Pictures.Shrink(Pictures.Read(texture), WorkingSide);
            Object.Destroy(texture);

            var info = JpegExif.Read(file);
            return PrepareAsync(picture.Upright(info.Orientation), new CatPhoto { TakenAt = info.TakenAt });
        }

        private async Task<CatPhoto> PrepareAsync(PixelGrid<Color32> picture, CatPhoto result)
        {
            var alpha = await _cutoutMaker.FindCatAsync(picture);
            if (alpha == null) return null;

            var frame = CatFrame.Around(alpha);
            picture = picture.Crop(frame);
            alpha = alpha.Crop(frame);
            result.Photo = Pictures.ToJpeg(Pictures.Shrink(picture, PhotoSide));
            result.Cutout = Pictures.ToPng(CutOut(picture, alpha));
            return result;
        }

        /// <summary>보관함에서 여러 장을 함께 보여 주므로 작게 만든다.</summary>
        private static PixelGrid<Color32> CutOut(PixelGrid<Color32> picture, PixelGrid<byte> alpha)
        {
            var small = Pictures.Shrink(picture, CutoutSide);
            var pixels = new Color32[small.Pixels.Length];
            for (int y = 0; y < small.Height; y++)
                for (int x = 0; x < small.Width; x++)
                {
                    int i = y * small.Width + x;
                    var color = small.Pixels[i];
                    color.a = alpha[x * alpha.Width / small.Width, y * alpha.Height / small.Height];
                    pixels[i] = color.a == 0 ? new Color32(0, 0, 0, 0) : color;
                }
            return new PixelGrid<Color32>(pixels, small.Width, small.Height);
        }
    }
}
