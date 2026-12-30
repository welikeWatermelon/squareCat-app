namespace SquareCat
{
    /// <summary>폰의 설정 중 앱이 따르는 것.</summary>
    public interface IPhoneSettings
    {
        /// <summary>폰이 어두운 화면을 쓰는지.</summary>
        bool IsDark { get; }

        /// <summary>'동작 줄이기'가 켜져 있는지.</summary>
        bool IsCalm { get; }

        /// <summary>설정 앱에서 이 앱의 권한 화면을 연다.</summary>
        void Open();
    }
}
