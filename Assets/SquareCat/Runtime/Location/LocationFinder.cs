using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>지금 있는 곳을 한 번만 찾고 바로 끈다. 계속 따라다니지 않는다.</summary>
    public sealed class LocationFinder
    {
        private const float AccuracyInMeters = 20f, GiveUpSeconds = 15f;

        private static readonly GeoPoint SeoulCityHall = new GeoPoint(37.5663, 126.9779);

        private readonly IDevice _device;

        public LocationFinder(IDevice device) => _device = device;

        /// <summary>허락하지 않았거나 찾지 못하면 null.</summary>
        public async Task<GeoPoint?> FindAsync()
        {
            if (Application.isEditor) return SeoulCityHall; // 컴퓨터에는 GPS가 없어서 화면 확인용으로 넣는다.
            if (!await _device.AllowLocationAsync()) return null;

            var service = Input.location;
            service.Start(AccuracyInMeters);
            try
            {
                float startedAt = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - startedAt < GiveUpSeconds)
                {
                    if (service.status == LocationServiceStatus.Failed) return null;
                    if (service.status == LocationServiceStatus.Running)
                    {
                        var found = service.lastData;
                        var point = new GeoPoint(found.latitude, found.longitude);
                        if (point.IsValid) return point;
                    }
                    await Task.Delay(100);
                }
                return null;
            }
            finally
            {
                service.Stop();
            }
        }
    }
}
