using System;

namespace SquareCat.Core
{
    /// <summary>
    /// 사진을 네모냥이 느낌으로 다시 그린 얼굴 그림. 머리 앞면 한 칸에 들어간다.
    /// 정면 얼굴이 정사각형을 꽉 채운 그림을 기대한다. 귀와 배경은 넣지 않는다.
    /// </summary>
    public sealed class FaceImage
    {
        private readonly byte[] _rgba;
        private readonly int _size;

        /// <param name="rgba">RGBA, 보통 그림 파일처럼 맨 위 줄부터.</param>
        public FaceImage(byte[] rgba, int size)
        {
            if (rgba == null || rgba.Length != size * size * 4)
                throw new ArgumentException("얼굴 그림은 정사각형 RGBA여야 해요.");
            _rgba = rgba;
            _size = size;
        }

        /// <summary>a, b는 -1..1. a는 보는 사람 기준 오른쪽, b는 위쪽. 칸 크기에 맞게 평균을 내어 읽는다.</summary>
        public Rgb Sample(float a, float b, float footprint)
        {
            float cx = (a + 1f) * 0.5f * _size, cy = (1f - b) * 0.5f * _size;
            float half = Math.Max(0.5f, footprint * _size * 0.25f);
            int x0 = Limit(cx - half), x1 = Limit(cx + half - 0.001f);
            int y0 = Limit(cy - half), y1 = Limit(cy + half - 0.001f);
            int r = 0, g = 0, bl = 0, n = 0;
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    int i = (y * _size + x) * 4;
                    r += _rgba[i]; g += _rgba[i + 1]; bl += _rgba[i + 2]; n++;
                }
            return new Rgb(r / n << 16 | g / n << 8 | bl / n);
        }

        private int Limit(float v) => v < 0f ? 0 : v >= _size ? _size - 1 : (int)v;
    }
}
