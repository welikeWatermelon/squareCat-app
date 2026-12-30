using System;

namespace SquareCat.Core
{
    /// <summary>입양에 실패한 이유. Message는 실패 화면에 보여 줄 까닭이다.</summary>
    public sealed class AdoptionException : Exception
    {
        public AdoptionError Error { get; }

        public AdoptionException(AdoptionError error) : base(Describe(error)) => Error = error;

        /// <summary>서버의 오류 코드(squareCat-server의 app/errors.py)를 옮긴다.</summary>
        public static AdoptionException FromServer(string code)
        {
            switch (code)
            {
                case "DAILY_LIMIT_REACHED": return new AdoptionException(AdoptionError.LimitReached);
                case "NOT_A_CAT": return new AdoptionException(AdoptionError.NotACat);
                case "PHOTO_TOO_LARGE":
                case "PHOTO_NOT_ALLOWED":
                case "UNSUPPORTED_PHOTO": return new AdoptionException(AdoptionError.PhotoRejected);
                case "SERVICE_LIMIT_REACHED": return new AdoptionException(AdoptionError.ServiceBusy);
                case "ARTIST_UNAVAILABLE": return new AdoptionException(AdoptionError.ArtistUnavailable);
                default: return new AdoptionException(AdoptionError.Unknown);
            }
        }

        private static string Describe(AdoptionError error) =>
            error == AdoptionError.Offline ? Texts.ReasonOffline : Texts.ReasonBusy;
    }
}
