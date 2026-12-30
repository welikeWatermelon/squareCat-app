using System;
using System.Collections.Generic;
using SquareCat.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SquareCat
{
    /// <summary>공원의 땅과 소품을 그린다. 무엇을 어디에 둘지는 Core의 ParkLayout이 정한다.</summary>
    internal sealed class ParkScenery : IDisposable
    {
        private const float WaterSmoothness = 0.86f;
        private static readonly int Smoothness = Shader.PropertyToID("_Smoothness");
        private static readonly int BuiltInSmoothness = Shader.PropertyToID("_Glossiness");

        private readonly List<Object> _owned = new List<Object>(); // 끝나면 함께 지울 재질, 그림, 메시
        private readonly Material _matte, _windowLight;
        private readonly MeshRenderer _windows;
        private readonly Fireflies _fireflies;

        /// <param name="glow">빛을 받지 않고 제 색으로 보이는 재질.</param>
        public ParkScenery(Transform parent, Material surface, Material glow)
        {
            var scenery = SceneryMesh.Build(ParkLayout.Props);
            _matte = Own(new Material(surface) { mainTexture = Own(PaletteOf(scenery)) });
            var water = Own(new Material(_matte));
            foreach (int property in new[] { Smoothness, BuiltInSmoothness })
                if (water.HasProperty(property)) water.SetFloat(property, WaterSmoothness);

            foreach (var pair in scenery.Meshes)
            {
                var mesh = Own(Meshing.ToMesh(pair.Value, "Park " + pair.Key));
                var renderer = Meshing.Place(parent, mesh, pair.Key == SurfaceKind.Water ? water : _matte);
                if (pair.Key == SurfaceKind.Window) _windows = renderer;
            }

            _windowLight = Own(new Material(glow) { color = Bridge.ToColor(0xFFD873) });
            var fireflyLight = Own(new Material(glow) { color = Bridge.ToColor(0xFFF2A0) });
            _fireflies = new Fireflies(parent, Own(UnitCube.Shared.ToMesh()), fireflyLight);
            SetNight(false);
        }

        /// <summary>밤에는 길냥이 집에 불이 켜지고 작은 빛이 떠다닌다.</summary>
        public void SetNight(bool isNight)
        {
            if (_windows != null) _windows.sharedMaterial = isNight ? _windowLight : _matte;
            _fireflies.Show(isNight);
        }

        public void Move(float time) => _fireflies.Move(time);

        public void Dispose()
        {
            foreach (var item in _owned) Object.Destroy(item);
        }

        private static Texture2D PaletteOf(SceneryMesh scenery)
        {
            var colors = new Color32[SceneryMesh.PaletteSize];
            for (int i = 0; i < scenery.Palette.Count; i++) colors[i] = Bridge.ToColor(scenery.Palette[i]);
            var texture = Pictures.ToTexture(new PixelGrid<Color32>(colors, colors.Length, 1));
            texture.filterMode = FilterMode.Point; // 옆 색과 섞이지 않게 한다.
            return texture;
        }

        private T Own<T>(T item) where T : Object
        {
            _owned.Add(item);
            return item;
        }
    }
}
