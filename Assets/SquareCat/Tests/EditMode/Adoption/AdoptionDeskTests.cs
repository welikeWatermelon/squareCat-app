using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using SquareCat.Core;

namespace SquareCat.Tests
{
    public class AdoptionDeskTests
    {
        private sealed class MemoryStore : ICatStore
        {
            public List<CatRecord> Load() => new List<CatRecord>();
            public void Save(IReadOnlyList<CatRecord> cats) { }
            public void SaveImage(string catId, CatImage image, byte[] data) { }
            public byte[] LoadImage(string catId, CatImage image) => new byte[] { 1 };
            public void DeleteImages(string catId) { }
        }

        private sealed class Server : IAdoptionClient
        {
            public int Calls;
            public Func<Task<AdoptionResult>> Answer = () => Task.FromResult(
                new AdoptionResult { Traits = new CatTraits(), FaceImage = new byte[] { 2 }, RemainingToday = 1 });
            public bool IsOffline;
            public bool IsDemo => false;

            public Task<AdoptionResult> AdoptAsync(byte[] photo)
            {
                Calls++;
                return Answer();
            }

            public Task<AdoptionQuota> GetQuotaAsync() => IsOffline
                ? Task.FromException<AdoptionQuota>(new AdoptionException(AdoptionError.Offline))
                : Task.FromResult(new AdoptionQuota(2, 5));
        }

        private Server _server;
        private CatRecord _cat;
        private AdoptionDesk _desk;

        [SetUp]
        public void SetUp()
        {
            _server = new Server();
            var library = new CatLibrary(new MemoryStore(), () => DateTimeOffset.UnixEpoch);
            _cat = library.Add(new NewCat());
            _desk = new AdoptionDesk(library, _server, TimeSpan.FromMilliseconds(50));
        }

        [Test]
        public void 입양하면_저장하고_남은_빔을_기억한다()
        {
            _desk.AdoptAsync(_cat).GetAwaiter().GetResult();

            Assert.That(_cat.IsAdopted, Is.True);
            Assert.That(_desk.Remaining, Is.EqualTo(1));
        }

        [Test]
        public void 남은_빔을_묻지_못하면_모르는_채로_둔다()
        {
            _desk.RefreshAsync().GetAwaiter().GetResult();
            Assert.That((_desk.Remaining, _desk.DailyLimit), Is.EqualTo(((int?)2, 5)));

            _server.IsOffline = true;
            _desk.RefreshAsync().GetAwaiter().GetResult();
            Assert.That(_desk.Remaining, Is.Null);
            Assert.That(_desk.IsUsedUp, Is.False);
        }

        [Test]
        public void 하루_한도에_걸리면_남은_빔이_0이_된다()
        {
            _server.Answer = () => Task.FromException<AdoptionResult>(new AdoptionException(AdoptionError.LimitReached));

            var error = Assert.Throws<AdoptionException>(() => _desk.AdoptAsync(_cat).GetAwaiter().GetResult());
            Assert.That(error.Error, Is.EqualTo(AdoptionError.LimitReached));
            Assert.That(_desk.IsUsedUp, Is.True);
        }

        [Test]
        public void 늦게_온_답도_저장하고_빔을_두_번_쓰지_않는다()
        {
            var late = new TaskCompletionSource<AdoptionResult>();
            _server.Answer = () => late.Task;
            var error = Assert.Throws<AdoptionException>(() => _desk.AdoptAsync(_cat).GetAwaiter().GetResult());
            Assert.That(error.Error, Is.EqualTo(AdoptionError.Offline));

            late.SetResult(new AdoptionResult { Traits = new CatTraits(), FaceImage = new byte[] { 2 } });
            Assert.That(() => _cat.IsAdopted, Is.True.After(1000, 10));

            _desk.AdoptAsync(_cat).GetAwaiter().GetResult();
            Assert.That(_server.Calls, Is.EqualTo(1));
        }
    }
}
