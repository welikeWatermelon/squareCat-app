using SquareCat.Core;

namespace SquareCat.Tests
{
    /// <summary>Unity 안에서는 실제 앱과 같은 JsonUtility로, 밖에서는 .NET 도구로 테스트한다.</summary>
    public sealed class TestJson : IJson
    {
#if UNITY_5_3_OR_NEWER
        public string Write<T>(T value) => UnityEngine.JsonUtility.ToJson(value);

        public T Read<T>(string text) where T : class
        {
            try { return UnityEngine.JsonUtility.FromJson<T>(text); }
            catch (System.ArgumentException) { return null; }
        }
#else
        private static readonly System.Text.Json.JsonSerializerOptions Options =
            new System.Text.Json.JsonSerializerOptions { IncludeFields = true, IgnoreReadOnlyProperties = true };

        public string Write<T>(T value) => System.Text.Json.JsonSerializer.Serialize(value, Options);

        public T Read<T>(string text) where T : class
        {
            try { return System.Text.Json.JsonSerializer.Deserialize<T>(text, Options); }
            catch (System.Text.Json.JsonException) { return null; }
        }
#endif
    }
}
