using System;
using System.Globalization;

namespace SquareCat.Core
{
    /// <summary>고양이를 만난 곳. 좌표는 이 폰 밖으로 보내지 않는다.</summary>
    [Serializable]
    public sealed class CatPlace
    {
        public string Label = "";
        public PlaceSource Source = PlaceSource.None;
        public double Latitude;
        public double Longitude;

        public bool HasCoordinates => Source != PlaceSource.None;

        public static CatPlace At(string label, GeoPoint? point, PlaceSource source)
        {
            var place = new CatPlace { Label = (label ?? "").Trim() };
            if (point is GeoPoint found && found.IsValid)
            {
                place.Source = source;
                place.Latitude = found.Latitude;
                place.Longitude = found.Longitude;
            }
            return place;
        }

        /// <summary>폰의 지도 앱을 여는 주소. 좌표가 없으면 빈 글자.</summary>
        public string MapUrl(string pinName)
        {
            if (!HasCoordinates) return "";
            string at = string.Format(CultureInfo.InvariantCulture, "{0:0.######},{1:0.######}", Latitude, Longitude);
            return $"https://maps.apple.com/?ll={at}&q={Uri.EscapeDataString(pinName)}";
        }
    }
}
