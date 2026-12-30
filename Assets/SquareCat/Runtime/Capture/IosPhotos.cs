#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
using UnityEngine;

namespace SquareCat
{
    /// <summary>
    /// 짝이 되는 코드는 Plugins/iOS/SquareCatPhotos.mm이다.
    /// 결과는 UnitySendMessage로 돌아오므로 GameObject의 이름을 넘긴다.
    /// </summary>
    public sealed class IosPhotos : PhonePhotos
    {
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

        protected override void Pick(string outputPath) => SquareCat_PickPhoto(name, outputPath);

        protected override void FindCat(string photoPath, string outputPath) =>
            SquareCat_FindCat(name, photoPath, outputPath);
    }
}
#endif
