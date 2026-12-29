using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SquareCat.Core;

namespace SquareCat.Tests
{
    public class PaintAtlasTests
    {
        /// <summary>네 귀퉁이 색이 다른 그림: 왼쪽 위 빨강, 오른쪽 위 초록, 왼쪽 아래 파랑, 오른쪽 아래 노랑.</summary>
        private static FaceImage QuadrantFace(int size)
        {
            var px = new byte[size * size * 4];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    int i = (y * size + x) * 4;
                    bool left = x < size / 2, top = y < size / 2;
                    px[i] = (byte)(left && top || !left && !top ? 255 : 0);
                    px[i + 1] = (byte)(!left ? 255 : 0);
                    px[i + 2] = (byte)(left && !top ? 255 : 0);
                    px[i + 3] = 255;
                }
            return new FaceImage(px, size);
        }

        private static int Pixel(byte[] atlas, CatPart part, BoxFace face, float u, float v)
        {
            PaintAtlas.TilePixels(part, face, out int x, out int y, out int size);
            int i = ((y + (int)(v * size)) * PaintAtlas.Size + x + (int)(u * size)) * 4;
            return atlas[i] << 16 | atlas[i + 1] << 8 | atlas[i + 2];
        }

        [Test]
        public void 칠_칸은_서로_겹치지_않고_텍스처_안에_있다()
        {
            var used = new HashSet<int>();
            for (var part = CatPart.Head; part <= CatPart.EarR; part++)
                for (int f = 0; f < 6; f++)
                {
                    PaintAtlas.TilePixels(part, (BoxFace)f, out int x0, out int y0, out int size);
                    Assert.That(x0 + size, Is.LessThanOrEqualTo(PaintAtlas.Size));
                    Assert.That(y0 + size, Is.LessThanOrEqualTo(PaintAtlas.Size));
                    for (int y = y0; y < y0 + size; y++)
                        for (int x = x0; x < x0 + size; x++)
                            Assert.That(used.Add(y * PaintAtlas.Size + x), Is.True, $"{part} {(BoxFace)f} 겹침");
                }
        }

        [Test]
        public void 칠_배치는_체형이_달라도_같다()
        {
            foreach (var spec in CatBody.Create(BodyType.Normal, new CatLook()).Parts.Where(p => p.Painted))
            {
                var normal = RoundedBox.Build(spec);
                foreach (var type in new[] { BodyType.Chubby, BodyType.Slim })
                {
                    var other = RoundedBox.Build(CatBody.Create(type, new CatLook()).Parts.Single(p => p.Part == spec.Part));
                    Assert.That(other.U.Count, Is.EqualTo(normal.U.Count));
                    // 면의 네 모서리가 같은 칸을 가리키면 칠을 체형끼리 바꿔 입힐 수 있다.
                    Assert.That(other.U.Min(), Is.EqualTo(normal.U.Min()).Within(1e-5));
                    Assert.That(other.U.Max(), Is.EqualTo(normal.U.Max()).Within(1e-5));
                    Assert.That(other.V.Min(), Is.EqualTo(normal.V.Min()).Within(1e-5));
                    Assert.That(other.V.Max(), Is.EqualTo(normal.V.Max()).Within(1e-5));
                }
            }
        }

        [Test]
        public void 얼굴_그림이_뒤집히지_않고_머리_앞면에만_들어간다([Values(64, 1024)] int size)
        {
            var plain = PaintAtlas.Render(CatPaint.Presets[0]);
            var paint = new CatPaint
            {
                Base = CatPaint.Presets[0].Base,
                Mark = CatPaint.Presets[0].Mark,
                Chest = CatPaint.Presets[0].Chest,
                Eye = CatPaint.Presets[0].Eye,
                Pattern = Pattern.Tabby,
                Face = QuadrantFace(size)
            };
            var atlas = PaintAtlas.Render(paint);

            // u는 마주 본 사람의 오른쪽, v는 위쪽
            Assert.That(Pixel(atlas, CatPart.Head, BoxFace.PosZ, 0.3f, 0.7f), Is.EqualTo(0xFF0000), "왼쪽 위");
            Assert.That(Pixel(atlas, CatPart.Head, BoxFace.PosZ, 0.7f, 0.7f), Is.EqualTo(0x00FF00), "오른쪽 위");
            Assert.That(Pixel(atlas, CatPart.Head, BoxFace.PosZ, 0.3f, 0.3f), Is.EqualTo(0x0000FF), "왼쪽 아래");
            Assert.That(Pixel(atlas, CatPart.Head, BoxFace.PosZ, 0.7f, 0.3f), Is.EqualTo(0xFFFF00), "오른쪽 아래");

            PaintAtlas.TilePixels(CatPart.Head, BoxFace.PosZ, out int x0, out int y0, out int tile);
            for (int i = 0; i < atlas.Length; i++)
            {
                int x = i / 4 % PaintAtlas.Size, y = i / 4 / PaintAtlas.Size;
                bool inFace = x >= x0 && x < x0 + tile && y >= y0 && y < y0 + tile;
                if (!inFace && atlas[i] != plain[i]) Assert.Fail($"얼굴 밖 픽셀이 바뀜: {x}, {y}");
            }
        }

        [Test]
        public void 칠마다_텍스처가_다르다()
        {
            var all = CatPaint.Presets.Select(p => Convert.ToBase64String(PaintAtlas.Render(p))).ToArray();
            Assert.That(all.Distinct().Count(), Is.EqualTo(all.Length));
        }
    }
}
