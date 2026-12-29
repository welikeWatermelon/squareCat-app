using System.Collections.Generic;

namespace SquareCat.Core
{
    public interface ICatStore
    {
        public List<CatRecord> Load();

        public void Save(IReadOnlyList<CatRecord> cats);

        public void SaveImage(string catId, CatImage image, byte[] data);

        /// <summary>파일이 없으면 null.</summary>
        public byte[] LoadImage(string catId, CatImage image);

        public void DeleteImages(string catId);
    }
}
