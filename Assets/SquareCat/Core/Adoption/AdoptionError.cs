namespace SquareCat.Core
{
    public enum AdoptionError
    {
        Unknown,
        /// <summary>연결하지 못했거나 너무 오래 답이 없다.</summary>
        Offline,
        LimitReached,
        NotACat,
        PhotoRejected,
        ServiceBusy,
        ArtistUnavailable,
    }
}
