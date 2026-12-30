using System;
using System.Globalization;

namespace SquareCat.Core
{
    /// <summary>
    /// 만난 고양이 한 마리의 기록. JsonUtility가 null과 날짜를 저장하지 못해서
    /// 날짜는 글자로 두고, 비어 있으면 아직 없다는 뜻으로 쓴다.
    /// </summary>
    [Serializable]
    public sealed class CatRecord
    {
        public string Id = "";
        public string Name = "";
        public string MetAt = "";
        public CatPlace Place = new CatPlace();
        public string AdoptedAt = "";
        public BodyType Body = BodyType.Normal;
        public CatTraits Traits = new CatTraits();

        public bool IsAdopted => !string.IsNullOrEmpty(AdoptedAt);

        /// <summary>사진에 날짜가 없으면 null.</summary>
        public DateTimeOffset? MetDate => Parse(MetAt);

        public DateTimeOffset? AdoptedDate => Parse(AdoptedAt);

        /// <summary>목록과 이름표에 보여 줄 만난 곳. 글로 적지 않았으면 위치가 있는지만 알려 준다.</summary>
        public string PlaceText =>
            Place.Label.Length > 0 ? Place.Label : Place.HasCoordinates ? Texts.PlaceUnnamed : "";

        internal static string Format(DateTimeOffset date) =>
            date.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture);

        private static DateTimeOffset? Parse(string text) =>
            DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
                ? date
                : (DateTimeOffset?)null;
    }
}
