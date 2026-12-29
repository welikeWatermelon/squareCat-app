using System.Threading.Tasks;

namespace SquareCat
{
    /// <summary>찍어 둔 사진을 고른다.</summary>
    public interface IPhotoPicker
    {
        /// <summary>고른 사진 파일의 내용. 취소하면 null.</summary>
        Task<byte[]> PickAsync();
    }
}
