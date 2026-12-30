using System;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>둘레에 흩어진 네모 조각.</summary>
    public sealed class Sparks : VisualElement
    {
        private static readonly int[] Colors = { 0xFFE27A, 0xFFFFFF, 0x79CCE4, 0xFF8466 };

        private readonly (float X, float Y, float Size)[] _spots;

        /// <param name="spots">가운데에서 떨어진 거리와 크기(pt).</param>
        public Sparks(params (float X, float Y, float Size)[] spots)
        {
            this.With("sparks").Untouchable();
            _spots = spots;
            for (int i = 0; i < spots.Length; i++)
            {
                var spark = Ui.Box("spark").Untouchable();
                spark.style.backgroundColor = Bridge.ToColor(Colors[(i * 3 + i / 4) % Colors.Length]);
                spark.style.width = spark.style.height = spots[i].Size;
                spark.style.rotate = new Rotate(i * 37f % 90f - 45f);
                Add(spark);
            }
            Spread(1f);
        }

        /// <summary>가운데(0)에서 제자리(1)로 퍼진다.</summary>
        public void Spread(float amount)
        {
            for (int i = 0; i < _spots.Length; i++)
            {
                var (x, y, size) = _spots[i];
                this[i].style.left = x * amount - size / 2f;
                this[i].style.top = y * amount - size / 2f;
            }
            style.opacity = Math.Min(1f, amount * 4f);
        }
    }
}
