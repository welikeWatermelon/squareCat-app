using System.IO;
using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.Scripting;

namespace SquareCat
{
    /// <summary>
    /// 폰의 사진첩과 누끼 기능. 부탁하고 기다리는 순서는 폰마다 같고, 부르는 방법만 IosPhotos와 AndroidPhotos가 정한다.
    /// 폰은 결과를 파일로 남기고 끝났다는 것만 알려 준다.
    /// </summary>
    public abstract class PhonePhotos : MonoBehaviour, IPhotoPicker, ICutoutMaker
    {
        private const string Succeeded = "OK", NotFound = "NOT_FOUND", NotReady = "NOT_READY", Cancelled = "CANCELLED";

        private TaskCompletionSource<string> _picking, _cutting;

        /// <summary>고른 사진을 outputPath에 JPEG으로 적고 OnPhotoPicked를 부른다.</summary>
        protected abstract void Pick(string outputPath);

        /// <summary>photoPath에서 고양이를 찾아 투명도를 outputPath에 적고 OnCatFound를 부른다.</summary>
        protected abstract void FindCat(string photoPath, string outputPath);

        public async Task<byte[]> PickAsync()
        {
            string output = TemporaryPath("picked.jpg");
            _picking?.TrySetResult(Cancelled);
            _picking = new TaskCompletionSource<string>();
            Pick(output);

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
            FindCat(photo, output);

            string result = await _cutting.Task;
            File.Delete(photo);
            if (result == NotReady) throw new CutoutNotReadyException();
            if (result != Succeeded) return null;
            byte[] alpha = TakeFile(output);
            if (alpha.Length != picture.Width * picture.Height) return null;
            // 네이티브 쪽은 맨 위 줄부터 적는다.
            return new PixelGrid<byte>(alpha, picture.Width, picture.Height).FlipVertical();
        }

        /// <summary>아이폰에서는 SquareCatPhotos.mm이 이름으로 부른다.</summary>
        [Preserve]
        public void OnPhotoPicked(string result) => _picking?.TrySetResult(result);

        /// <summary>아이폰에서는 SquareCatPhotos.mm이 이름으로 부른다.</summary>
        [Preserve]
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
