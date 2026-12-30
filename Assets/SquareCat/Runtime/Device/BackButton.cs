using UnityEngine;

namespace SquareCat
{
    /// <summary>안드로이드의 뒤로 가기. Unity에는 Esc 키로 들어와서, 에디터에서는 Esc로 확인할 수 있다.</summary>
    public static class BackButton
    {
        public static bool IsPressed =>
#if ENABLE_INPUT_SYSTEM && SQUARECAT_INPUT_SYSTEM
            UnityEngine.InputSystem.Keyboard.current?.escapeKey.wasPressedThisFrame ?? false;
#else
            Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}
