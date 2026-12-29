using System;

namespace SquareCat.Core
{
    /// <summary>사진 파일에 적혀 있던 정보.</summary>
    public sealed class PhotoInfo
    {
        /// <summary>EXIF 방향 1~8. 1이면 바로 서 있다.</summary>
        public int Orientation = 1;

        /// <summary>사진에 촬영 위치가 없으면 null.</summary>
        public GeoPoint? TakenAt;

        /// <summary>찍은 곳의 시각. 사진에 날짜가 없으면 null.</summary>
        public DateTime? TakenOn;
    }
}
