namespace SquareCat.Core
{
    /// <summary>오늘 남은 빔과 하루 한도.</summary>
    public readonly struct AdoptionQuota
    {
        public readonly int RemainingToday, DailyLimit;

        public AdoptionQuota(int remainingToday, int dailyLimit)
        {
            RemainingToday = remainingToday;
            DailyLimit = dailyLimit;
        }
    }
}
