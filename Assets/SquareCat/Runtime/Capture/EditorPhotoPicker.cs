using System.IO;
using System.Threading.Tasks;

namespace SquareCat
{
    /// <summary>에디터에서는 컴퓨터의 파일을 고른다.</summary>
    public sealed class EditorPhotoPicker : IPhotoPicker
    {
        public Task<byte[]> PickAsync()
        {
            string path = "";
#if UNITY_EDITOR
            path = UnityEditor.EditorUtility.OpenFilePanelWithFilters(
                "고양이 사진 고르기", "", new[] { "사진", "jpg,jpeg,png" });
#endif
            return Task.FromResult(string.IsNullOrEmpty(path) ? null : File.ReadAllBytes(path));
        }
    }
}
