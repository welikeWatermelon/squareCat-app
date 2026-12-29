using UnityEngine;

namespace SquareCat
{
    /// <summary>공원을 위에서 비스듬히 내려다보는, 움직이지 않는 카메라.</summary>
    internal static class ParkCamera
    {
        private const float Tilt = 55f, HalfHeight = 8.5f;

        /// <summary>직교 카메라라서 멀어져도 크기는 같다. 너무 멀면 그림자가 그려지지 않는다.</summary>
        private const float Distance = 22f;
        private static readonly Vector3 Target = new Vector3(0f, 0f, 3.6f);

        public static void Place(Camera camera)
        {
            var view = camera.transform;
            view.rotation = Quaternion.Euler(Tilt, 0f, 0f);
            view.position = Target - view.forward * Distance;
            camera.orthographic = true;
            camera.orthographicSize = HalfHeight;
            camera.farClipPlane = Distance * 2f;
        }
    }
}
