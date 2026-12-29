using System;
using System.Collections.Generic;

namespace SquareCat.Core
{
    /// <summary>cats.json의 모양. 나중에 모양이 바뀌면 Version을 보고 옮긴다.</summary>
    [Serializable]
    public sealed class CatList
    {
        public int Version = 1;
        public List<CatRecord> Cats = new List<CatRecord>();
    }
}
