using System.Collections.Generic;

namespace SquareCat.Core
{
    public interface ICatStore
    {
        List<CatRecord> Load();

        void Save(IReadOnlyList<CatRecord> cats);

        void SaveImage(string catId, CatImage image, byte[] data);

        /// <summary>파일이 없으면 null.</summary>
        byte[] LoadImage(string catId, CatImage image);

        void DeleteImages(string catId);
    }
}
