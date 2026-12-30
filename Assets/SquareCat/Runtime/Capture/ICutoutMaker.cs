using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>사진에서 고양이가 있는 자리를 찾는다.</summary>
    public interface ICutoutMaker
    {
        /// <summary>사진과 같은 크기의 투명도. 고양이를 찾지 못하면 null.</summary>
        Task<PixelGrid<byte>> FindCatAsync(PixelGrid<Color32> picture);
    }
}
