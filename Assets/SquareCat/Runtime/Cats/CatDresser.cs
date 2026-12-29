using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>저장된 기록과 얼굴 그림으로 네모냥이의 칠을 만든다.</summary>
    public static class CatDresser
    {
        public static CatPaint Dress(CatTraits traits, byte[] facePng) =>
            CatAppearance.ToPaint(traits, ReadFace(facePng));

        /// <summary>정사각형이 아니거나 읽지 못하면 null. 그때는 코드로 그린 얼굴이 나온다.</summary>
        private static FaceImage ReadFace(byte[] png)
        {
            var texture = Pictures.Open(png);
            if (texture == null) return null;
            var picture = Pictures.Read(texture);
            Object.Destroy(texture);
            if (picture.Width != picture.Height) return null;

            var topDown = picture.FlipVertical().Pixels;
            var rgba = new byte[topDown.Length * 4];
            for (int i = 0; i < topDown.Length; i++)
            {
                rgba[i * 4] = topDown[i].r;
                rgba[i * 4 + 1] = topDown[i].g;
                rgba[i * 4 + 2] = topDown[i].b;
                rgba[i * 4 + 3] = 255;
            }
            return new FaceImage(rgba, picture.Width);
        }
    }
}
