namespace SquareCat.Core
{
    public readonly struct GeoPoint
    {
        public readonly double Latitude, Longitude;

        public GeoPoint(double latitude, double longitude)
        {
            Latitude = latitude;
            Longitude = longitude;
        }

        public bool IsValid =>
            Latitude >= -90 && Latitude <= 90 && Longitude >= -180 && Longitude <= 180
            && (Latitude != 0 || Longitude != 0); // 위치를 못 잡은 카메라는 0,0을 적기도 한다.
    }
}
