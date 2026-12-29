#if UNITY_IOS && !UNITY_EDITOR
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>
    /// 아이폰의 사진첩과 누끼 기능을 부른다. 짝이 되는 코드는 Plugins/iOS/SquareCatPhotos.mm이다.
    /// 결과는 UnitySendMessage로 돌아오므로 GameObject에 붙어 있어야 한다.
    /// </summary>
    public sealed class IosPhotos : MonoBehaviour, IPhotoPicker, ICutoutMaker
    {
        private const string Succeeded = "OK", NotFound = "NOT_FOUND", Cancelled = "CANCELLED";

        private TaskCompletionSource<string> _picking, _cutting;

        [DllImport("__Internal")]
        private static extern void SquareCat_PickPhoto(string receiver, string outputPath);

        [DllImport("__Internal")]
        private static extern void SquareCat_FindCat(string receiver, string photoPath, string outputPath);

        public static IosPhotos Create(Transform parent)
        {
            var photos = new GameObject("IosPhotos").AddComponent<IosPhotos>();
            photos.transform.SetParent(parent, false);
            return photos;
        }

        public async Task<byte[]> PickAsync()
        {
            string output = TemporaryPath("picked.jpg");
            _picking?.TrySetResult(Cancelled);
            _picking = new TaskCompletionSource<string>();
            SquareCat_PickPhoto(name, output);

            string result = await _picking.Task;
            if (result == Cancelled) return null;
            return result == Succeeded ? TakeFile(output) : new byte[0]; // 빈 파일은 읽지 못한 사진으로 처리된다.
        }

        public async Task<PixelGrid<byte>> FindCatAsync(PixelGrid<Color32> picture)
        {
            string photo = TemporaryPath("cutout.jpg"), output = TemporaryPath("cutout.alpha");
            File.WriteAllBytes(photo, Pictures.ToJpeg(picture));
            _cutting?.TrySetResult(NotFound);
            _cutting = new TaskCompletionSource<string>();
            SquareCat_FindCat(name, photo, output);

            string result = await _cutting.Task;
            File.Delete(photo);
            if (result != Succeeded) return null;
            byte[] alpha = TakeFile(output);
            if (alpha.Length != picture.Width * picture.Height) return null;
            // 네이티브 쪽은 맨 위 줄부터 적는다.
            return new PixelGrid<byte>(alpha, picture.Width, picture.Height).FlipVertical();
        }

        /// <summary>SquareCatPhotos.mm이 이름으로 부른다.</summary>
        public void OnPhotoPicked(string result) => _picking?.TrySetResult(result);

        /// <summary>SquareCatPhotos.mm이 이름으로 부른다.</summary>
        public void OnCatFound(string result) => _cutting?.TrySetResult(result);

        private static string TemporaryPath(string fileName) =>
            Path.Combine(Application.temporaryCachePath, fileName);

        /// <summary>사진에 촬영 위치가 들어 있을 수 있어서 읽은 뒤 바로 지운다.</summary>
        private static byte[] TakeFile(string path)
        {
            byte[] data = File.ReadAllBytes(path);
            File.Delete(path);
            return data;
        }
    }
}
#endif
