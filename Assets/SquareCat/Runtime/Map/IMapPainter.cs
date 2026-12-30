using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>만난 곳 둘레의 지도를 그림 한 장으로 그린다.</summary>
    public interface IMapPainter
    {
        /// <summary>center가 그림 가운데에 온다. 그리지 못하면 null. 받은 쪽이 Destroy한다.</summary>
        /// <param name="width">그림의 너비(pt).</param>
        /// <param name="height">그림의 높이(pt).</param>
        Task<Texture2D> DrawAsync(GeoPoint center, int width, int height, bool isDark);
    }
}
