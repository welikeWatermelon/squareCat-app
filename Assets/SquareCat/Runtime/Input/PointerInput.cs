using UnityEngine;

namespace SquareCat
{
    /// <summary>
    /// 마우스 클릭과 손가락 터치를 같은 방식으로 읽는다.
    /// 새 Input System을 쓰는 프로젝트와 예전 Input Manager 프로젝트에서 모두 동작한다.
    /// </summary>
    public static class PointerInput
    {
        /// <summary>이번 프레임에 눌렀으면 true. position은 화면 왼쪽 아래가 (0,0)이다.</summary>
        public static bool TryGetPress(out Vector2 position)
        {
#if ENABLE_INPUT_SYSTEM && SQUARECAT_INPUT_SYSTEM
            var pointer = UnityEngine.InputSystem.Pointer.current;
            if (pointer != null && pointer.press.wasPressedThisFrame)
            {
                position = pointer.position.ReadValue();
                return true;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetMouseButtonDown(0))
            {
                position = Input.mousePosition;
                return true;
            }
#endif
            position = default;
            return false;
        }
    }
}
