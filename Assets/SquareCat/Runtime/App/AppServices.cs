using SquareCat.Core;

namespace SquareCat
{
    /// <summary>앱이 켜져 있는 동안 하나씩만 있는 것. AppController가 만들어 화면을 다루는 쪽에 넘긴다.</summary>
    public sealed class AppServices
    {
        public AppConfig Config;
        public IPhoneSettings Phone;
        public CatLibrary Library;
        public AdoptionDesk Desk;
        public ParkController Park;
        public ParkResidents Residents;
        public PhotoStudio Photos;
        public IPhotoPicker Picker;
        public LocationFinder Locations;
        public IMapPainter Maps;
    }
}
