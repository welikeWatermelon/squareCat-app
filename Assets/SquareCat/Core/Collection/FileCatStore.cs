using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SquareCat.Core
{
    /// <summary>고양이 기록을 폴더 하나에 저장한다. cats.json과 고양이마다 그림 폴더 하나.</summary>
    public sealed class FileCatStore : ICatStore
    {
        private readonly string _root;
        private readonly IJson _json;

        public FileCatStore(string root, IJson json)
        {
            _root = root;
            _json = json;
            Directory.CreateDirectory(root);
        }

        private string ListPath => Path.Combine(_root, "cats.json");

        public List<CatRecord> Load()
        {
            if (!File.Exists(ListPath)) return new List<CatRecord>();
            var list = _json.Read<CatList>(File.ReadAllText(ListPath));
            if (list?.Cats != null) return list.Cats.Where(cat => cat != null && !string.IsNullOrEmpty(cat.Id)).ToList();

            // 읽지 못한 파일을 덮어쓰면 되살릴 방법이 없다. 옆으로 옮겨 둔다.
            string broken = Path.Combine(_root, "cats.broken.json");
            if (File.Exists(broken)) File.Delete(broken);
            File.Move(ListPath, broken);
            return new List<CatRecord>();
        }

        public void Save(IReadOnlyList<CatRecord> cats) =>
            WriteSafely(ListPath, path => File.WriteAllText(path, _json.Write(new CatList { Cats = cats.ToList() })));

        public void SaveImage(string catId, CatImage image, byte[] data)
        {
            Directory.CreateDirectory(Folder(catId));
            WriteSafely(ImagePath(catId, image), path => File.WriteAllBytes(path, data));
        }

        public byte[] LoadImage(string catId, CatImage image)
        {
            string path = ImagePath(catId, image);
            return File.Exists(path) ? File.ReadAllBytes(path) : null;
        }

        public void DeleteImages(string catId)
        {
            if (Directory.Exists(Folder(catId))) Directory.Delete(Folder(catId), true);
        }

        /// <summary>쓰는 도중에 앱이 꺼져도 예전 파일이 남도록, 다 쓴 다음에 바꿔 끼운다.</summary>
        private static void WriteSafely(string path, Action<string> write)
        {
            string temporary = path + ".tmp";
            write(temporary);
            if (File.Exists(path)) File.Replace(temporary, path, null);
            else File.Move(temporary, path);
        }

        private string Folder(string catId) => Path.Combine(_root, catId);

        private string ImagePath(string catId, CatImage image)
        {
            string extension = image == CatImage.Photo ? ".jpg" : ".png";
            return Path.Combine(Folder(catId), image.ToString().ToLowerInvariant() + extension);
        }
    }
}
