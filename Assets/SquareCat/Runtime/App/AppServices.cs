using SquareCat.Core;

namespace SquareCat
{
    /// <summary>앱이 켜져 있는 동안 하나씩만 있는 것. AppController가 만들어 화면을 다루는 쪽에 넘긴다.</summary>
    public sealed class AppServices
    {
        public AppConfig Config;
        public IDevice Device;
        public CatLibrary Library;
        public AdoptionDesk Desk;
        public ParkController Park;
        public ParkResidents Residents;
        public PhotoStudio Photos;
        public IPhotoPicker Picker;
        public LocationFinder Locations;

        /// <summary>지도를 그릴 수 없는 폰이면 null.</summary>
        public IMapPainter Maps;

        /// <summary>'사진을 보내는 방식'에 덧붙일, 이 폰에서만 해당하는 안내.</summary>
        public string SendingNote;
    }
}
