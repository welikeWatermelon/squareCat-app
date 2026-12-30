using System.Threading.Tasks;
using UnityEngine;

namespace SquareCat
{
    /// <summary>Unity가 묻는 카메라 권한. 아이폰과 에디터에서 쓴다.</summary>
    public static class CameraPermission
    {
        public static async Task<bool> AskAsync()
        {
            if (!Application.HasUserAuthorization(UserAuthorization.WebCam))
                await Application.RequestUserAuthorization(UserAuthorization.WebCam);
            return Application.HasUserAuthorization(UserAuthorization.WebCam);
        }
    }
}
