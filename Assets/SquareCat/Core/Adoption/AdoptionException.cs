using System;

namespace SquareCat.Core
{
    /// <summary>입양에 실패한 이유. Message는 화면에 그대로 보여 줘도 되는 글이다.</summary>
    public sealed class AdoptionException : Exception
    {
        public AdoptionError Error { get; }

        public AdoptionException(AdoptionError error) : base(Describe(error)) => Error = error;

        /// <summary>같은 사진으로 다시 해도 되는 실패인지.</summary>
        public bool CanRetry =>
            Error == AdoptionError.Unknown || Error == AdoptionError.Offline || Error == AdoptionError.ArtistUnavailable;

        /// <summary>서버의 오류 코드(squareCat-server의 app/errors.py)를 옮긴다.</summary>
        public static AdoptionException FromServer(string code)
        {
            switch (code)
            {
                case "DAILY_LIMIT_REACHED": return new AdoptionException(AdoptionError.LimitReached);
                case "NOT_A_CAT": return new AdoptionException(AdoptionError.NotACat);
                case "PHOTO_TOO_LARGE":
                case "UNSUPPORTED_PHOTO": return new AdoptionException(AdoptionError.PhotoRejected);
                case "SERVICE_LIMIT_REACHED": return new AdoptionException(AdoptionError.ServiceBusy);
                case "ARTIST_UNAVAILABLE": return new AdoptionException(AdoptionError.ArtistUnavailable);
                default: return new AdoptionException(AdoptionError.Unknown);
            }
        }

        private static string Describe(AdoptionError error)
        {
            switch (error)
            {
                case AdoptionError.Offline: return Texts.Offline;
                case AdoptionError.LimitReached: return Texts.LimitReached;
                case AdoptionError.NotACat: return Texts.NotACat;
                case AdoptionError.PhotoRejected: return Texts.PhotoUnreadable;
                case AdoptionError.ServiceBusy: return Texts.ServiceBusy;
                case AdoptionError.ArtistUnavailable: return Texts.ArtistUnavailable;
                default: return Texts.AdoptionFailed;
            }
        }
    }
}
