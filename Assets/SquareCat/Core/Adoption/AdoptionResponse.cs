using System;

namespace SquareCat.Core
{
    /// <summary>서버 응답의 모양. 성공과 실패를 한 타입으로 읽어서 JsonUtility로도 다룰 수 있게 한다.</summary>
    [Serializable]
    public sealed class AdoptionResponse
    {
        private static readonly byte[] PngHeader = { 0x89, 0x50, 0x4E, 0x47 };

        public CatTraits look;
        public string faceImage = "";
        public int remainingToday;
        public int dailyLimit;
        public string code = "";

        public static AdoptionResult ToResult(IJson json, bool succeeded, string body)
        {
            var response = Read(json, succeeded, body);
            if (response.look == null || !TryDecode(response.faceImage, out var face))
                throw new AdoptionException(AdoptionError.Unknown);
            return new AdoptionResult
            {
                Traits = response.look,
                FaceImage = face,
                RemainingToday = Math.Max(0, response.remainingToday),
            };
        }

        public static AdoptionQuota ToQuota(IJson json, bool succeeded, string body)
        {
            var response = Read(json, succeeded, body);
            return new AdoptionQuota(Math.Max(0, response.remainingToday), response.dailyLimit);
        }

        private static AdoptionResponse Read(IJson json, bool succeeded, string body)
        {
            var response = string.IsNullOrEmpty(body) ? null : json.Read<AdoptionResponse>(body);
            if (!succeeded || response == null) throw AdoptionException.FromServer(response?.code);
            return response;
        }

        private static bool TryDecode(string base64, out byte[] png)
        {
            png = null;
            if (string.IsNullOrEmpty(base64)) return false;
            try
            {
                png = Convert.FromBase64String(base64);
            }
            catch (FormatException)
            {
                return false;
            }
            return png.Length > PngHeader.Length && png.AsSpan(0, PngHeader.Length).SequenceEqual(PngHeader);
        }
    }
}
