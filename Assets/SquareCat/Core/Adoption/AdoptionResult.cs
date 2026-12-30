namespace SquareCat.Core
{
    /// <summary>입양에 성공했을 때 서버가 준 것.</summary>
    public sealed class AdoptionResult
    {
        public CatTraits Traits;

        /// <summary>정사각형 PNG.</summary>
        public byte[] FaceImage;

        public int RemainingToday;
    }
}
