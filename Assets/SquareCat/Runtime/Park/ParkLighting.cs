using UnityEngine;
using UnityEngine.Rendering;

namespace SquareCat
{
    /// <summary>해와 주변광. 장면에 빛이 하나뿐이라 공원과 CatStudio가 함께 쓴다.</summary>
    public sealed class ParkLighting
    {
        private readonly Light _sun;

        public ParkLighting(Light sun)
        {
            _sun = sun;
            _sun.type = LightType.Directional;
            _sun.shadows = LightShadows.Soft;
            RenderSettings.ambientMode = AmbientMode.Flat;
        }

        public void Set(LightMood mood)
        {
            var outside = Quaternion.Euler(52f, 40f, 0f);
            var front = Quaternion.Euler(34f, 40f, 0f); // 정면에서 보는 얼굴이 어두워지지 않게 빛을 낮춘다.
            if (mood == LightMood.Night) Set(outside, 0xB9CCFF, 0.45f, 0x4A6CA8, 0.6f, 0.4f);
            else if (mood == LightMood.Studio) Set(front, 0xFFF4E2, 0.95f, 0xE6ECF4, 0.5f, 0.5f);
            else Set(outside, 0xFFF0D2, 1.1f, 0xDDEFFF, 0.42f, 0.55f);
        }

        private void Set(
            Quaternion direction, int color, float strength, int ambient, float ambientStrength, float shadow)
        {
            _sun.transform.rotation = direction;
            _sun.color = Bridge.ToColor(color);
            _sun.intensity = strength;
            _sun.shadowStrength = shadow;
            RenderSettings.ambientLight = (Bridge.ToColor(ambient).linear * ambientStrength).gamma;
        }
    }
}
