using UnityEngine;

namespace SquareCat
{
    /// <summary>사진을 서버와 Gemini로 보내도 된다고 했는지. 보내는 곳이 바뀌면 Key를 바꿔 다시 묻는다.</summary>
    public static class PhotoConsent
    {
        private const string Key = "photo-consent-v1";

        public static bool IsGiven => PlayerPrefs.GetInt(Key, 0) == 1;

        public static void Give()
        {
            PlayerPrefs.SetInt(Key, 1);
            PlayerPrefs.Save();
        }
    }
}
