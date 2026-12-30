#if UNITY_IOS && !UNITY_EDITOR
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>
    /// Apple 지도로 그린다. 따로 가입하거나 키를 받을 것이 없다.
    /// 짝이 되는 코드는 Plugins/iOS/SquareCatMap.mm이다.
    /// </summary>
    public sealed class IosMapPainter : MonoBehaviour, IMapPainter
    {
        private const string Succeeded = "OK", Failed = "FAILED";

        private TaskCompletionSource<string> _drawing;

        [DllImport("__Internal")]
        private static extern void SquareCat_DrawMap(
            string receiver, double latitude, double longitude, int width, int height, int isDark, string outputPath);

        public static IosMapPainter Create(Transform parent)
        {
            var painter = new GameObject("IosMap").AddComponent<IosMapPainter>();
            painter.transform.SetParent(parent, false);
            return painter;
        }

        public async Task<Texture2D> DrawAsync(GeoPoint center, int width, int height, bool isDark)
        {
            string output = Path.Combine(Application.temporaryCachePath, "map.png");
            _drawing?.TrySetResult(Failed);
            _drawing = new TaskCompletionSource<string>();
            SquareCat_DrawMap(name, center.Latitude, center.Longitude, width, height, isDark ? 1 : 0, output);

            if (await _drawing.Task != Succeeded) return null;
            byte[] file = File.ReadAllBytes(output);
            File.Delete(output); // 만난 곳이 그려져 있어서 남겨 두지 않는다.
            return Pictures.Open(file);
        }

        /// <summary>SquareCatMap.mm이 이름으로 부른다.</summary>
        public void OnMapDrawn(string result) => _drawing?.TrySetResult(result);
    }
}
#endif
