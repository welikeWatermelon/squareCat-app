using System;

namespace SquareCat.Core
{
    /// <summary>사진에서 찾은, 아직 저장하지 않은 고양이.</summary>
    public sealed class NewCat
    {
        /// <summary>고양이에 맞춰 자른 JPEG. 촬영 정보는 들어 있지 않다.</summary>
        public byte[] Photo;

        /// <summary>배경이 투명한 PNG.</summary>
        public byte[] Cutout;

        /// <summary>누끼에 흰 테두리를 두른 PNG.</summary>
        public byte[] Sticker;

        /// <summary>사진에 날짜가 없으면 null.</summary>
        public DateTimeOffset? MetDate;

        public CatPlace Place = new CatPlace();
    }
}
