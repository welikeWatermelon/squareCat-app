using SquareCat.Core;

namespace SquareCat
{
    /// <summary>고양이에 맞춰 잘라 둔, 저장할 준비가 된 사진.</summary>
    public sealed class CatPhoto
    {
        /// <summary>JPEG. 촬영 정보는 들어 있지 않다.</summary>
        public byte[] Photo;

        /// <summary>배경이 투명한 PNG.</summary>
        public byte[] Cutout;

        /// <summary>방금 앱에서 찍었으면 true, 사진첩에서 골랐으면 false.</summary>
        public bool IsFresh;

        /// <summary>사진에 적혀 있던 촬영 위치.</summary>
        public GeoPoint? TakenAt;
    }
}
