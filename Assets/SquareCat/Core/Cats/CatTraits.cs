using System;

namespace SquareCat.Core
{
    /// <summary>
    /// 서버가 사진에서 뽑아 준 생김새. JSON 이름과 짝이 맞아야 해서 필드가 camelCase이다.
    /// 파일에도 이 모양 그대로 저장한다.
    /// </summary>
    [Serializable]
    public sealed class CatTraits
    {
        public string pattern = "";
        public string baseColor = "";
        public string markColor = "";
        public string patchColor = "";
        public string chestColor = "";
        public string ears = "";
        public string headWidth = "";
        public string accessory = "";
        public string accessoryColor = "";
        public string charmColor = "";
    }
}
