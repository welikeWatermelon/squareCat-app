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

        /// <summary>"2026.12.30"처럼 짧게. 읽지 못하면 빈 글자.</summary>
        public string MetOn =>
            DateTimeOffset.TryParse(MetAt, CultureInfo.InvariantCulture, DateTimeStyles.None, out var at)
                ? at.ToString("yyyy.MM.dd", CultureInfo.InvariantCulture)
                : "";
    }
}
