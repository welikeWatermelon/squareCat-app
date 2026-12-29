using System;
using System.Collections.Generic;
using System.Linq;
using SquareCat.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SquareCat
{
    /// <summary>공원의 땅, 나무, 덤불과 선택 표시. 디자인이 정해지면 프리팹으로 바꾼다.</summary>
    public sealed class ParkScenery : IDisposable
    {
        // 키 큰 나무는 고양이를 가리지 않게 뒤쪽에만 두고, 앞쪽에는 낮은 덤불을 둔다.
        private static readonly Obstacle[] Trees =
        {
            new Obstacle(-2.4f, 3.5f, 0.32f),
            new Obstacle(2.3f, 3.3f, 0.32f),
        };

        private static readonly Obstacle[] Bushes =
        {
            new Obstacle(-2.4f, -1.4f, 0.34f),
            new Obstacle(2.5f, 0.2f, 0.34f),
        };

        private readonly Transform _parent;
        private readonly Material _surface;
        private readonly List<Material> _materials = new List<Material>();
        private readonly Transform _marker;

        public ParkScenery(Transform parent, Material surface, Vector2 parkSize)
        {
            _parent = parent;
            _surface = surface;
            var grass = CreateMaterial(new Color(0.56f, 0.72f, 0.42f));
            var trunk = CreateMaterial(new Color(0.49f, 0.36f, 0.27f));
            var leaf = CreateMaterial(new Color(0.36f, 0.56f, 0.34f));

            var groundSize = new Vector3(parkSize.x + 0.8f, 0.3f, parkSize.y + 0.8f);
            AddBox("Ground", new Vector3(0f, -0.15f, 0f), groundSize, grass);
            foreach (var tree in Trees)
            {
                AddBox("Trunk", new Vector3(tree.X, 0.35f, tree.Z), new Vector3(0.3f, 0.7f, 0.3f), trunk);
                AddBox("Leaf", new Vector3(tree.X, 1.15f, tree.Z), new Vector3(1.1f, 1f, 1.1f), leaf);
            }

            foreach (var bush in Bushes)
                AddBox("Bush", new Vector3(bush.X, 0.2f, bush.Z), new Vector3(0.6f, 0.4f, 0.6f), leaf);
            _marker = AddMarker();
        }

        public static IEnumerable<Obstacle> Obstacles => Trees.Concat(Bushes);

        /// <summary>선택한 고양이의 발밑으로 옮긴다. null이면 숨긴다.</summary>
        public void MoveMarker(Cat cat)
        {
            _marker.gameObject.SetActive(cat != null);
            if (cat != null) _marker.localPosition = new Vector3(cat.X, 0.012f, cat.Z);
        }

        public void Dispose()
        {
            foreach (var material in _materials) Object.Destroy(material);
        }

        private Transform AddMarker()
        {
            var disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            disc.name = "SelectedMarker";
            Object.Destroy(disc.GetComponent<Collider>()); // 터치가 고양이에 닿는 것을 막지 않게 한다.
            disc.GetComponent<Renderer>().sharedMaterial = CreateMaterial(new Color(0.98f, 0.86f, 0.45f));
            disc.transform.SetParent(_parent, false);
            disc.transform.localScale = new Vector3(1.35f, 0.01f, 1.35f);
            return disc.transform;
        }

        private void AddBox(string name, Vector3 position, Vector3 size, Material material)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(_parent, false);
            box.transform.localPosition = position;
            box.transform.localScale = size;
            box.GetComponent<Renderer>().sharedMaterial = material;
        }

        private Material CreateMaterial(Color color)
        {
            var material = new Material(_surface) { color = color };
            _materials.Add(material);
            return material;
        }
    }
}
