#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine;
using UnityEngine.Android;

namespace SquareCat
{
    /// <summary>짝이 되는 코드는 Plugins/Android/SquareCat.androidlib의 PhotoPickerActivity.java와 CatFinder.java이다.</summary>
    public sealed class AndroidPhotos : PhonePhotos
    {
        public static AndroidPhotos Create(Transform parent)
        {
            var photos = new GameObject("AndroidPhotos").AddComponent<AndroidPhotos>();
            photos.transform.SetParent(parent, false);
            using var finder = new AndroidJavaClass("com.squarecat.phone.CatFinder");
            finder.CallStatic("prepare", AndroidApplication.currentActivity);
            return photos;
        }

        protected override void Pick(string outputPath)
        {
            using var picker = new AndroidJavaClass("com.squarecat.phone.PhotoPickerActivity");
            picker.CallStatic("open", AndroidApplication.currentActivity, outputPath, new AndroidAnswer(OnPhotoPicked));
        }

        protected override void FindCat(string photoPath, string outputPath)
        {
            using var finder = new AndroidJavaClass("com.squarecat.phone.CatFinder");
            finder.CallStatic(
                "find", AndroidApplication.currentActivity, photoPath, outputPath, new AndroidAnswer(OnCatFound));
        }
    }
}
#endif
