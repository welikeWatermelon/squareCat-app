using System;
using UnityEngine;

namespace SquareCat
{
    /// <summary>
    /// 하루 입양 횟수를 세는 데만 쓰는 임의의 번호. 폰의 고유 번호가 아니라서 앱을 지우면 새로 만들어진다.
    /// </summary>
    public static class DeviceId
    {
        private const string Key = "device-id";

        public static string Get()
        {
            string id = PlayerPrefs.GetString(Key, "");
            if (Guid.TryParse(id, out _)) return id;
            id = Guid.NewGuid().ToString();
            PlayerPrefs.SetString(Key, id);
            PlayerPrefs.Save();
            return id;
        }
    }
}
