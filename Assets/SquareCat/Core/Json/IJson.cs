namespace SquareCat.Core
{
    /// <summary>앱에서는 JsonUtility, 테스트에서는 .NET의 JSON 도구를 쓴다.</summary>
    public interface IJson
    {
        string Write<T>(T value);

        /// <summary>읽지 못하면 null.</summary>
        T Read<T>(string text) where T : class;
    }
}
