using System;

namespace SquareCat
{
    /// <summary>
    /// 화면 크기에 맞춘 여백. 단위는 pt이고, 너비는 늘 390으로 맞춰 그린다.
    /// </summary>
    public readonly struct ScreenFit : IEquatable<ScreenFit>
    {
        private const float SmallHeight = 740f;

        /// <summary>노치 바로 아래에 붙지 않게 띄우는 거리.</summary>
        private const float NotchGap = 8f;

        public readonly float Height;

        /// <summary>첫 줄의 위치.</summary>
        public readonly float Top;

        /// <summary>맨 아래 여백.</summary>
        public readonly float Bottom;

        /// <summary>올라와 있는 글자판의 높이. 없으면 0.</summary>
        public readonly float Keyboard;

        public ScreenFit(float height, float safeTop, float safeBottom, float keyboard)
        {
            Height = height;
            bool isSmall = height < SmallHeight;
            Top = Math.Max(isSmall ? 28f : 62f, safeTop > 0f ? safeTop + NotchGap : 0f);
            Bottom = Math.Max(isSmall ? 16f : 30f, safeBottom);
            Keyboard = keyboard;
        }

        /// <summary>아이폰 SE처럼 세로가 짧은 폰.</summary>
        public bool IsSmall => Height < SmallHeight;

        public bool Equals(ScreenFit other) =>
            Height == other.Height && Top == other.Top && Bottom == other.Bottom && Keyboard == other.Keyboard;

        public override bool Equals(object other) => other is ScreenFit fit && Equals(fit);
        public override int GetHashCode() => (Height, Top, Bottom, Keyboard).GetHashCode();
    }
}
