namespace SquareCat.Core
{
    /// <summary>
    /// 고양이마다 다른 생김새 중 텍스처로 표현할 수 없는 것: 귀, 얼굴 폭, 악세사리.
    /// 사진을 분석한 결과가 이 값으로 들어온다. 사진에 악세사리가 없으면 None이다.
    /// 왼쪽·오른쪽은 고양이를 마주 본 사람 기준이 아니라 고양이 자신의 왼쪽·오른쪽이다.
    /// </summary>
    public sealed class CatLook
    {
        public EarStyle Ears = EarStyle.Pointy;
        public HeadWidth Head = HeadWidth.Normal;
        public Accessory Accessory = Accessory.None;
        public Rgb AccessoryColor = new Rgb(0x3A3431);
        public Rgb CharmColor = new Rgb(0xD9A93A); // 방울이나 이름표 색

        public static readonly CatLook[] Presets =
        {
            new CatLook(),
            new CatLook { Ears = EarStyle.TippedLeft, Head = HeadWidth.Wide },
            new CatLook { Accessory = Accessory.CollarBell, AccessoryColor = new Rgb(0xB23A3A) },
            new CatLook { Head = HeadWidth.Narrow, Accessory = Accessory.Scarf, AccessoryColor = new Rgb(0x3E6B73) },
            new CatLook { Ears = EarStyle.Folded },
            new CatLook { Accessory = Accessory.NameTag, AccessoryColor = new Rgb(0xC9833B), CharmColor = new Rgb(0xD8DCE0) },
        };
    }
}
