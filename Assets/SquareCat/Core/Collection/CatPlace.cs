using System;

namespace SquareCat.Core
{
    /// <summary>고양이를 만난 곳. 좌표는 서버로 보내지 않는다.</summary>
    [Serializable]
    public sealed class CatPlace
    {
        public string Label = "";
        public PlaceSource Source = PlaceSource.None;
        public double Latitude;
        public double Longitude;

        public bool HasCoordinates => Source != PlaceSource.None;

        /// <summary>좌표가 없으면 null.</summary>
        public GeoPoint? Point => HasCoordinates ? new GeoPoint(Latitude, Longitude) : (GeoPoint?)null;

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
    }
}
