using System;
using System.Threading.Tasks;

namespace SquareCat.Core
{
    /// <summary>
    /// 입양 창구. 서버에 부탁하고, 받은 얼굴을 저장하고, 오늘 남은 빔을 기억한다.
    /// 화면은 서버를 직접 부르지 않고 여기만 부른다.
    /// </summary>
    public sealed class AdoptionDesk
    {
        private const int UsualDailyLimit = 3;

        private readonly CatLibrary _library;
        private readonly IAdoptionClient _client;
        private readonly TimeSpan _patience;

        /// <param name="patience">답을 기다리는 시간. 서버의 ADOPTION_TIMEOUT_SECONDS보다 길어야 한다.</param>
        public AdoptionDesk(CatLibrary library, IAdoptionClient client, TimeSpan patience)
        {
            _library = library;
            _client = client;
            _patience = patience;
        }

        public bool IsDemo => _client.IsDemo;

        /// <summary>오늘 남은 빔. 서버에 묻지 못했으면 null.</summary>
        public int? Remaining { get; private set; }

        public int DailyLimit { get; private set; } = UsualDailyLimit;

        public bool IsUsedUp => Remaining == 0;

        /// <summary>남은 빔을 새로 묻는다. 실패하면 모르는 채로 둔다. 빔은 쏴 볼 수 있고 까닭은 그때 알려 준다.</summary>
        public async Task RefreshAsync()
        {
            try
            {
                var quota = await _client.GetQuotaAsync();
                Remaining = quota.RemainingToday;
                if (quota.DailyLimit > 0) DailyLimit = quota.DailyLimit;
            }
            catch (AdoptionException)
            {
                Remaining = null;
            }
        }

        /// <summary>실패하면 AdoptionException을 던진다.</summary>
        public async Task AdoptAsync(CatRecord cat)
        {
            // 지난번에 늦게 온 답으로 이미 입양됐을 수 있다. 다시 부르면 빔을 한 번 더 쓴다.
            if (cat.IsAdopted) return;

            var adoption = AskAndSaveAsync(cat);
            if (await Task.WhenAny(adoption, Task.Delay(_patience)) != adoption)
            {
                // 기다리기를 그만두어도 답이 오면 저장은 된다. 그 뒤의 오류는 알릴 화면이 없다.
                _ = adoption.ContinueWith(late => late.Exception, TaskContinuationOptions.OnlyOnFaulted);
                throw new AdoptionException(AdoptionError.Offline);
            }
            await adoption;
        }

        private async Task AskAndSaveAsync(CatRecord cat)
        {
            try
            {
                var result = await _client.AdoptAsync(_library.LoadImage(cat, CatImage.Photo));
                Remaining = result.RemainingToday;
                _library.Adopt(cat, result);
            }
            catch (AdoptionException error) when (error.Error == AdoptionError.LimitReached)
            {
                Remaining = 0;
                throw;
            }
        }
    }
}
