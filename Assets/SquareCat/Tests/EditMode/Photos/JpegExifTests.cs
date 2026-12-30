using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SquareCat.Core;

namespace SquareCat.Tests
{
    public class JpegExifTests
    {
        /// <summary>방향과 위치가 든 가장 작은 JPEG 머리 부분을 만든다.</summary>
        private static byte[] Jpeg(bool littleEndian, int orientation, char latitudeRef, char longitudeRef)
        {
            var tiff = new List<byte>();
            void Short(int v) => tiff.AddRange(littleEndian
                ? new[] { (byte)v, (byte)(v >> 8) } : new[] { (byte)(v >> 8), (byte)v });
            void Int(int v)
            {
                Short(littleEndian ? v & 0xFFFF : v >> 16);
                Short(littleEndian ? v >> 16 : v & 0xFFFF);
            }
            void Entry(int tag, int type, int count, Action value) { Short(tag); Short(type); Int(count); value(); }
            void Letter(char c) => tiff.AddRange(new byte[] { (byte)c, 0, 0, 0 });

            tiff.AddRange(littleEndian ? new byte[] { 0x49, 0x49 } : new byte[] { 0x4D, 0x4D });
            Short(42);
            Int(8);
            Short(3);                                                   // 8: 첫 목록, 항목 3개
            Entry(0x0112, 3, 1, () => { Short(orientation); Short(0); });
            Entry(0x8825, 4, 1, () => Int(50));
            Entry(0x8769, 4, 1, () => Int(152));
            Int(0);
            Short(4);                                                   // 50: GPS 목록, 항목 4개
            Entry(1, 2, 2, () => Letter(latitudeRef));
            Entry(2, 5, 3, () => Int(104));
            Entry(3, 2, 2, () => Letter(longitudeRef));
            Entry(4, 5, 3, () => Int(128));
            Int(0);
            foreach (int v in new[] { 37, 1, 33, 1, 5868, 100 }) Int(v);  // 104: 37도 33분 58.68초
            foreach (int v in new[] { 126, 1, 58, 1, 4044, 100 }) Int(v); // 128: 126도 58분 40.44초

            Short(1);                                                   // 152: 촬영 정보, 항목 1개
            Entry(0x9003, 2, 20, () => Int(170));
            Int(0);
            tiff.AddRange("2026:12:21 16:05:09\0".Select(c => (byte)c)); // 170

            int length = tiff.Count + 8;
            var head = new byte[] { 0xFF, 0xD8, 0xFF, 0xE1, (byte)(length >> 8), (byte)length, 0x45, 0x78, 0x69, 0x66, 0, 0 };
            return head.Concat(tiff).Concat(new byte[] { 0xFF, 0xDA, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0 }).ToArray();
        }

        /// <summary>안드로이드의 PhotoFile.java가 저장한 사진의 머리 부분. 방향은 0(모름)으로 적힌다.</summary>
        private const string FromAndroid =
            "/9j/4QDqRXhpZgAATU0AKgAAAAgABQEAAAQAAAABAAABLAEBAAQAAAABAAAAyIdpAAQAAAABAAAASgESAAQAAAAB"
            + "AAAAAIglAAQAAAABAAAAfAAAAAAAApADAAIAAAAUAAAAaJIIAAQAAAABAAAAAAAAAAAyMDI2OjEyOjMwIDA5OjQx"
            + "OjAwAAAEAAIABQAAAAMAAACyAAEAAgAAAAJOAAAAAAMAAgAAAAJFAAAAAAQABQAAAAMAAADKAAAAAAAAACUAAAAB"
            + "AAAAIQAAAAEi+duAAJiWgAAAAH4AAAABAAAAOgAAAAEYGqeAAJiWgP/aAAI=";

        [Test]
        public void 안드로이드에서_고른_사진도_읽는다()
        {
            var info = JpegExif.Read(Convert.FromBase64String(FromAndroid));

            Assert.That(info.Orientation, Is.EqualTo(1));
            Assert.That(info.TakenAt.Value.Latitude, Is.EqualTo(37.5663).Within(1e-6));
            Assert.That(info.TakenAt.Value.Longitude, Is.EqualTo(126.9779).Within(1e-6));
            Assert.That(info.TakenOn, Is.EqualTo(new DateTime(2026, 12, 30, 9, 41, 0)));
        }

        [Test]
        public void 방향과_촬영_위치와_날짜를_읽는다([Values] bool littleEndian)
        {
            var info = JpegExif.Read(Jpeg(littleEndian, 6, 'N', 'E'));

            Assert.That(info.Orientation, Is.EqualTo(6));
            Assert.That(info.TakenAt.Value.Latitude, Is.EqualTo(37.5663).Within(1e-6));
            Assert.That(info.TakenAt.Value.Longitude, Is.EqualTo(126.9779).Within(1e-6));
            Assert.That(info.TakenOn, Is.EqualTo(new DateTime(2026, 12, 21, 16, 5, 9)));
        }

        [Test]
        public void 남반구와_서반구는_음수다()
        {
            var point = JpegExif.Read(Jpeg(true, 1, 'S', 'W')).TakenAt.Value;

            Assert.That(point.Latitude, Is.LessThan(0));
            Assert.That(point.Longitude, Is.LessThan(0));
        }

        [Test]
        public void 어디서_잘려도_멈추지_않는다()
        {
            var jpeg = Jpeg(true, 6, 'N', 'E');
            for (int length = 0; length < jpeg.Length; length++)
                Assert.DoesNotThrow(() => JpegExif.Read(jpeg.Take(length).ToArray()), $"{length}바이트에서 잘림");
        }

        [Test]
        public void EXIF가_없으면_바로_선_사진으로_본다()
        {
            foreach (var data in new[] { null, new byte[0], new byte[] { 0x89, 0x50, 0x4E, 0x47, 1, 2, 3, 4, 5, 6, 7, 8 } })
            {
                var info = JpegExif.Read(data);
                Assert.That(info.Orientation, Is.EqualTo(1));
                Assert.That(info.TakenAt, Is.Null);
                Assert.That(info.TakenOn, Is.Null);
            }
        }
    }
}
