using System;
using System.Globalization;

namespace SquareCat.Core
{
    /// <summary>
    /// JPEG에서 방향, 촬영 위치, 촬영 날짜만 읽는다. Unity는 사진을 열 때 둘 다 무시한다.
    /// 깨진 파일이 와도 예외를 던지지 않고 읽은 데까지만 돌려준다.
    /// </summary>
    public static class JpegExif
    {
        private const int StartOfScan = 0xDA, App1 = 0xE1;
        private const int OrientationTag = 0x0112, GpsTag = 0x8825, ExifTag = 0x8769, TakenOnTag = 0x9003;
        private const int LatitudeRefTag = 1, LatitudeTag = 2, LongitudeRefTag = 3, LongitudeTag = 4;
        private const int EntrySize = 12;
        private const string DateFormat = "yyyy:MM:dd HH:mm:ss";

        public static PhotoInfo Read(byte[] jpeg)
        {
            var info = new PhotoInfo();
            int tiff = FindTiff(jpeg);
            if (tiff < 0) return info;
            try
            {
                ReadTiff(new TiffReader(jpeg, tiff), info);
            }
            catch (IndexOutOfRangeException)
            {
                // 중간에 잘린 EXIF. 이미 읽은 값은 쓸 수 있다.
            }
            return info;
        }

        /// <summary>TIFF 머리글이 시작하는 위치. EXIF가 없으면 -1.</summary>
        private static int FindTiff(byte[] data)
        {
            if (data == null || data.Length < 4 || data[0] != 0xFF || data[1] != 0xD8) return -1;
            int at = 2;
            while (at + 10 < data.Length && data[at] == 0xFF)
            {
                int marker = data[at + 1], length = data[at + 2] << 8 | data[at + 3];
                if (marker == StartOfScan || length < 2) return -1;
                bool isExif = marker == App1 && data[at + 4] == 'E' && data[at + 5] == 'x' && data[at + 6] == 'i'
                    && data[at + 7] == 'f';
                if (isExif) return at + 10;
                at += 2 + length;
            }
            return -1;
        }

        private static void ReadTiff(TiffReader tiff, PhotoInfo info)
        {
            int directory = tiff.Int(4), gps = 0, exif = 0;
            for (int i = 0; i < tiff.Short(directory); i++)
            {
                int entry = directory + 2 + i * EntrySize, tag = tiff.Short(entry);
                if (tag == OrientationTag)
                {
                    int value = tiff.Short(entry + 8);
                    if (value >= 1 && value <= 8) info.Orientation = value;
                }
                if (tag == GpsTag) gps = tiff.Int(entry + 8);
                if (tag == ExifTag) exif = tiff.Int(entry + 8);
            }
            if (exif > 0) info.TakenOn = ReadDate(tiff, exif);
            if (gps > 0) info.TakenAt = ReadGps(tiff, gps);
        }

        private static DateTime? ReadDate(TiffReader tiff, int directory)
        {
            for (int i = 0; i < tiff.Short(directory); i++)
            {
                int entry = directory + 2 + i * EntrySize;
                if (tiff.Short(entry) != TakenOnTag) continue;
                var text = new char[DateFormat.Length];
                int at = tiff.Int(entry + 8);
                for (int k = 0; k < text.Length; k++) text[k] = (char)tiff.Byte(at + k);
                bool isDate = DateTime.TryParseExact(
                    new string(text), DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date);
                return isDate ? date : (DateTime?)null;
            }
            return null;
        }

        private static GeoPoint? ReadGps(TiffReader tiff, int directory)
        {
            double latitude = double.NaN, longitude = double.NaN;
            int latitudeSign = 1, longitudeSign = 1;
            for (int i = 0; i < tiff.Short(directory); i++)
            {
                int entry = directory + 2 + i * EntrySize;
                switch (tiff.Short(entry))
                {
                    case LatitudeRefTag: latitudeSign = tiff.Byte(entry + 8) == 'S' ? -1 : 1; break;
                    case LongitudeRefTag: longitudeSign = tiff.Byte(entry + 8) == 'W' ? -1 : 1; break;
                    case LatitudeTag: latitude = tiff.Degrees(tiff.Int(entry + 8)); break;
                    case LongitudeTag: longitude = tiff.Degrees(tiff.Int(entry + 8)); break;
                }
            }
            if (double.IsNaN(latitude) || double.IsNaN(longitude)) return null;
            var point = new GeoPoint(latitude * latitudeSign, longitude * longitudeSign);
            return point.IsValid ? point : (GeoPoint?)null;
        }

        private readonly struct TiffReader
        {
            private readonly byte[] _data;
            private readonly int _start;
            private readonly bool _isLittleEndian;

            public TiffReader(byte[] data, int start)
            {
                _data = data;
                _start = start;
                _isLittleEndian = data[start] == 'I';
            }

            public int Byte(int at) => _data[_start + at];

            public int Short(int at) =>
                _isLittleEndian ? Byte(at) | Byte(at + 1) << 8 : Byte(at) << 8 | Byte(at + 1);

            public int Int(int at) =>
                _isLittleEndian ? Short(at) | Short(at + 2) << 16 : Short(at) << 16 | Short(at + 2);

            /// <summary>도, 분, 초가 각각 분수로 적혀 있다.</summary>
            public double Degrees(int at) => Fraction(at) + Fraction(at + 8) / 60 + Fraction(at + 16) / 3600;

            private double Fraction(int at)
            {
                double bottom = (uint)Int(at + 4);
                return bottom > 0 ? (uint)Int(at) / bottom : 0;
            }
        }
    }
}
