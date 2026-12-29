using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>서버 주소가 없을 때 쓰는 연습용. 사진은 어디로도 보내지 않는다.</summary>
    public sealed class DemoAdoptionClient : IAdoptionClient
    {
        private const int DailyLimit = 3, DrawingMilliseconds = 2000;

        public bool IsDemo => true;

        public async Task<AdoptionResult> AdoptAsync(byte[] photo)
        {
            await Task.Delay(DrawingMilliseconds);
            int seed = 17;
            foreach (byte b in photo) seed = unchecked(seed * 31 + b);

            var traits = DemoArtist.Imagine(CoatColor(photo), seed);
            var pixels = ToColors(DemoArtist.DrawFace(traits, seed));
            var face = new PixelGrid<Color32>(pixels, DemoArtist.FaceSize, DemoArtist.FaceSize);
            return new AdoptionResult
            {
                Traits = traits, FaceImage = Pictures.ToPng(face.FlipVertical()), RemainingToday = DailyLimit,
            };
        }

        public Task<int> GetRemainingAsync() => Task.FromResult(DailyLimit);

        /// <summary>사진 가운데의 평균 색.</summary>
        private static Rgb CoatColor(byte[] photo)
        {
            var texture = Pictures.Open(photo);
            if (texture == null) throw new AdoptionException(AdoptionError.PhotoRejected);
            var picture = Pictures.Shrink(Pictures.Read(texture), 32);
            Object.Destroy(texture);

            int r = 0, g = 0, b = 0, count = 0;
            for (int y = picture.Height / 4; y < picture.Height * 3 / 4; y++)
                for (int x = picture.Width / 4; x < picture.Width * 3 / 4; x++)
                {
                    var color = picture[x, y];
                    r += color.r;
                    g += color.g;
                    b += color.b;
                    count++;
                }
            return new Rgb(r / count << 16 | g / count << 8 | b / count);
        }

        private static Color32[] ToColors(byte[] rgba)
        {
            var colors = new Color32[rgba.Length / 4];
            for (int i = 0; i < colors.Length; i++)
                colors[i] = new Color32(rgba[i * 4], rgba[i * 4 + 1], rgba[i * 4 + 2], 255);
            return colors;
        }
    }
}
