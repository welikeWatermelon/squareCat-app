using UnityEngine;

namespace SquareCat
{
    /// <summary>세로 화면이든 가로 화면이든 공원 전체가 보이는 거리에 카메라를 둔다.</summary>
    public sealed class ParkCamera
    {
        private const float Tilt = 48f;
        private const float NearestDistance = 6f, FarthestDistance = 40f, DistanceStep = 0.5f;
        private const float TallestThing = 1.6f;

        private readonly Camera _camera;
        private readonly Vector2 _parkSize;
        private Vector2Int _fittedScreen;

        public ParkCamera(Camera camera, Vector2 parkSize)
        {
            _camera = camera;
            _parkSize = parkSize;
        }

        /// <summary>매 프레임 불러도 된다. 화면 크기가 바뀌었을 때만 다시 계산한다.</summary>
        public void Fit()
        {
            var screen = new Vector2Int(_camera.pixelWidth, _camera.pixelHeight);
            if (screen == _fittedScreen) return;
            _fittedScreen = screen;

            var view = _camera.transform;
            view.rotation = Quaternion.Euler(Tilt, 0f, 0f);
            for (float distance = NearestDistance; distance < FarthestDistance; distance += DistanceStep)
            {
                view.position = new Vector3(0f, 0.3f, -0.4f) - view.forward * distance;
                if (SeesWholePark()) return;
            }
        }

        private bool SeesWholePark()
        {
            float x = _parkSize.x / 2f, z = _parkSize.y / 2f;
            return Sees(-x, 0f, -z) && Sees(x, 0f, -z) && Sees(-x, TallestThing, z) && Sees(x, TallestThing, z);
        }

        private bool Sees(float x, float y, float z)
        {
            var p = _camera.WorldToViewportPoint(new Vector3(x, y, z));
            return p.z > 0f && p.x > 0.02f && p.x < 0.98f && p.y > 0.12f && p.y < 0.95f; // 아래쪽은 버튼 자리
        }
    }
}
