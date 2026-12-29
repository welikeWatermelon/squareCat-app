using UnityEngine;
using UnityEngine.Rendering;

namespace SquareCat
{
    /// <summary>밤 공원에 떠다니는 작은 네모 빛.</summary>
    internal sealed class Fireflies
    {
        private const int Count = 10;
        private const float Size = 0.13f;

        private readonly Transform _root;
        private readonly Vector3[] _homes = new Vector3[Count];

        public Fireflies(Transform parent, Mesh cube, Material glow)
        {
            _root = new GameObject("Fireflies").transform;
            _root.SetParent(parent, false);
            for (int i = 0; i < Count; i++)
            {
                // 서로 겹치지 않게 공원에 고루 흩어 놓는다.
                _homes[i] = new Vector3(-3.4f + 7f * (i * 0.618f % 1f), 1f + 1.6f * (i * 0.37f % 1f), -4f + 1.5f * i);
                var light = Meshing.Place(_root, cube, glow);
                light.shadowCastingMode = ShadowCastingMode.Off;
                light.transform.localScale = Vector3.one * Size;
            }
        }

        public void Show(bool visible) => _root.gameObject.SetActive(visible);

        public void Move(float time)
        {
            for (int i = 0; i < Count; i++)
            {
                float t = time * 0.5f + i * 1.7f;
                var drift = new Vector3(Mathf.Sin(t), Mathf.Sin(t * 1.3f), Mathf.Cos(t * 0.8f)) * 0.35f;
                _root.GetChild(i).localPosition = _homes[i] + drift;
            }
        }
    }
}
