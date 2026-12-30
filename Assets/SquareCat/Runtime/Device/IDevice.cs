using System.Threading.Tasks;

namespace SquareCat
{
    /// <summary>폰의 상태를 묻고 폰에 시킨다.</summary>
    public interface IDevice
    {
        /// <summary>폰이 어두운 화면을 쓰는지.</summary>
        bool IsDark { get; }

        /// <summary>움직임을 줄이는 설정(iOS '동작 줄이기', 안드로이드 '애니메이션 삭제')이 켜져 있는지.</summary>
        bool IsCalm { get; }

        /// <summary>글자판이 화면 아래를 가린 높이(px). 떠 있지 않으면 0.</summary>
        float KeyboardHeight { get; }

        /// <summary>카메라를 써도 되는지. 아직 묻지 않았으면 묻는다.</summary>
        Task<bool> AllowCameraAsync();

        /// <summary>지금 있는 곳을 알아도 되는지. 아직 묻지 않았으면 묻는다.</summary>
        Task<bool> AllowLocationAsync();

        /// <summary>설정 앱에서 이 앱의 권한 화면을 연다.</summary>
        void OpenSettings();

        /// <summary>앱을 끄지 않고 뒤로 내린다. 뒤로 가기 버튼이 있는 폰에서만 쓴다.</summary>
        void Leave();
    }
}
