using System.Collections.Generic;
using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.Networking;

namespace SquareCat
{
    /// <summary>squareCat-server를 부른다.</summary>
    public sealed class HttpAdoptionClient : IAdoptionClient
    {
        // 화면은 30초까지만 기다린다. 그 뒤에 온 얼굴도 저장할 수 있게 연결은 조금 더 둔다.
        private const int AdoptTimeout = 60, QuotaTimeout = 10;

        private readonly string _serverUrl, _deviceId;
        private readonly IJson _json;

        public HttpAdoptionClient(string serverUrl, string deviceId, IJson json)
        {
            _serverUrl = serverUrl;
            _deviceId = deviceId;
            _json = json;
        }

        public bool IsDemo => false;

        public async Task<AdoptionResult> AdoptAsync(byte[] photo)
        {
            var form = new List<IMultipartFormSection>
            {
                new MultipartFormFileSection("photo", photo, "cat.jpg", "image/jpeg"),
            };
            using var request = UnityWebRequest.Post(_serverUrl + "/v1/adoptions", form);
            string body = await SendAsync(request, AdoptTimeout);
            return AdoptionResponse.ToResult(_json, IsSuccess(request), body);
        }

        public async Task<AdoptionQuota> GetQuotaAsync()
        {
            using var request = UnityWebRequest.Get(_serverUrl + "/v1/adoptions/quota");
            string body = await SendAsync(request, QuotaTimeout);
            return AdoptionResponse.ToQuota(_json, IsSuccess(request), body);
        }

        private async Task<string> SendAsync(UnityWebRequest request, int timeout)
        {
            request.timeout = timeout;
            request.SetRequestHeader("X-Device-Id", _deviceId);
            await request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.ConnectionError)
                throw new AdoptionException(AdoptionError.Offline);
            return request.downloadHandler.text;
        }

        private static bool IsSuccess(UnityWebRequest request) => request.result == UnityWebRequest.Result.Success;
    }
}
