using System;

namespace SquareCat.Core
{
    /// <summary>
    /// 서버의 생김새를 칠과 모양으로 바꾼다.
    /// 앱보다 새로운 서버가 모르는 값을 보내도 고양이가 사라지지 않게 기본값으로 대신한다.
    /// </summary>
    public static class CatAppearance
    {
        private static readonly Rgb DefaultCoat = new Rgb(0xEBCB9C);
        private static readonly Rgb DefaultEye = new Rgb(0x8A8B45);

        public static CatPaint ToPaint(CatTraits traits, FaceImage face)
        {
            var coat = ParseColor(traits.baseColor, DefaultCoat);
            return new CatPaint
            {
                Pattern = ParseEnum(traits.pattern, Pattern.Solid),
                Base = coat,
                Mark = ParseColor(traits.markColor, coat),
                Patch = ParseColor(traits.patchColor, coat),
                Chest = ParseColor(traits.chestColor, coat),
                Eye = DefaultEye,
                Face = face,
            };
        }

        public static CatLook ToLook(CatTraits traits)
        {
            var defaults = new CatLook();
            return new CatLook
            {
                Ears = ParseEnum(traits.ears, defaults.Ears),
                Head = ParseEnum(traits.headWidth, defaults.Head),
                Accessory = ParseEnum(traits.accessory, defaults.Accessory),
                AccessoryColor = ParseColor(traits.accessoryColor, defaults.AccessoryColor),
                CharmColor = ParseColor(traits.charmColor, defaults.CharmColor),
            };
        }

        private static Rgb ParseColor(string hex, Rgb fallback) => Rgb.TryParse(hex, out var color) ? color : fallback;

        private static T ParseEnum<T>(string name, T fallback) where T : struct, Enum =>
            Enum.TryParse(name, ignoreCase: true, out T value) && Enum.IsDefined(typeof(T), value) ? value : fallback;
    }
}
