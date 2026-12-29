using System.Threading.Tasks;

namespace SquareCat.Core
{
    /// <summary>실패하면 AdoptionException을 던진다.</summary>
    public interface IAdoptionClient
    {
        /// <summary>서버 없이 흉내만 내는 중이면 true.</summary>
        public bool IsDemo { get; }

        /// <param name="photo">촬영 정보가 들어 있지 않은 JPEG.</param>
        public Task<AdoptionResult> AdoptAsync(byte[] photo);

        public Task<int> GetRemainingAsync();
    }
}
