using System;
using SquareCat.Core;

namespace SquareCat
{
    /// <summary>고양이를 찾아 둔, 저장할 준비가 된 사진.</summary>
    public sealed class CatPhoto
    {
        /// <summary>고양이에 맞춰 정사각형으로 자른 JPEG. 촬영 정보는 들어 있지 않다.</summary>
        public byte[] Photo;

        /// <summary>배경이 투명한 PNG.</summary>
        public byte[] Cutout;

        /// <summary>누끼에 흰 테두리를 두른 PNG.</summary>
        public byte[] Sticker;

        /// <summary>확인 화면에 보여 줄 JPEG. 사진은 어둡고 고양이만 밝다.</summary>
        public byte[] Preview;

        /// <summary>방금 앱에서 찍었으면 true, 사진첩에서 골랐으면 false.</summary>
        public bool IsFresh;

        /// <summary>사진에 적혀 있던 촬영 위치.</summary>
        public GeoPoint? TakenAt;

        /// <summary>사진에 날짜가 없으면 null.</summary>
        public DateTimeOffset? TakenOn;

        public NewCat ToNewCat() => new NewCat
        {
            Photo = Photo, Cutout = Cutout, Sticker = Sticker, MetDate = TakenOn,
            Place = CatPlace.At("", TakenAt, PlaceSource.Photo),
        };
    }
}
