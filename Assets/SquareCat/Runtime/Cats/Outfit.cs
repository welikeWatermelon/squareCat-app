using SquareCat.Core;

namespace SquareCat
{
    /// <summary>네모냥이 한 마리에 입힐 것. 서버가 준 생김새와 얼굴 그림으로 만든다.</summary>
    public sealed class Outfit
    {
        public CatPaint Paint;
        public CatLook Look;

        /// <summary>Paint를 미리 그려 둔 그림(PaintAtlas.Render).</summary>
        public byte[] Coat;
    }
}
