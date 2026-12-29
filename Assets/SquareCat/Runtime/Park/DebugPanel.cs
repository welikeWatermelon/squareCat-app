using System;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>
    /// 칠·체형·악세사리가 실행 중에 바뀌는지 보려는 임시 버튼. 실제 화면이 나오면 이 파일만 지운다.
    /// 새 Input System만 켜진 프로젝트에서는 GUI.Button이 입력을 못 받는다.
    /// 그래서 그리기만 OnGUI로 하고, 눌렀는지는 TryPress로 직접 확인한다.
    /// </summary>
    public sealed class DebugPanel : MonoBehaviour
    {
        private const int ButtonCount = 4;
        private static readonly string[] BodyNames = { "뚱뚱", "보통", "마름" };
        private static readonly string[] AccessoryNames = { "없음", "목걸이", "방울", "이름표", "스카프" };

        private ParkController _park;
        private GUIStyle _button, _label;

        private static float Scale => Mathf.Min(Screen.width / 400f, Screen.height / 500f);

        public void Init(ParkController park) => _park = park;

        /// <summary>버튼을 눌렀으면 처리하고 true. screenPoint는 왼쪽 아래가 (0,0)이다.</summary>
        public bool TryPress(Vector2 screenPoint)
        {
            var point = new Vector2(screenPoint.x, Screen.height - screenPoint.y); // GUI는 위에서부터 잰다.
            var view = _park.Selected;
            if (ButtonRect(0).Contains(point)) view.SetPaint(Next(CatPaint.Presets, view.Cat.Paint));
            else if (ButtonRect(1).Contains(point)) view.SetBody((BodyType)(((int)view.Cat.Body.Type + 1) % BodyNames.Length));
            else if (ButtonRect(2).Contains(point)) view.SetLook(Next(CatLook.Presets, view.Cat.Look));
            else if (ButtonRect(3).Contains(point)) _park.AddCat();
            else return false;
            return true;
        }

        private void OnGUI()
        {
            if (_park == null || _park.Selected == null) return;
            PrepareStyles();

            float top = Screen.height - Screen.safeArea.yMax + 10f * Scale;
            GUI.Label(
                new Rect(0f, top, Screen.width, 60f * Scale),
                $"고양이 {_park.Views.Count}마리 · 고양이를 누르면 반응해요",
                _label);

            var cat = _park.Selected.Cat;
            GUI.Box(ButtonRect(0), "칠: " + cat.Paint.Name, _button);
            GUI.Box(ButtonRect(1), "체형: " + BodyNames[(int)cat.Body.Type], _button);
            GUI.Box(ButtonRect(2), "악세: " + AccessoryNames[(int)cat.Look.Accessory], _button);
            GUI.Box(ButtonRect(3), "추가", _button);
        }

        private void PrepareStyles()
        {
            // GUI.skin은 OnGUI 안에서만 읽을 수 있다.
            _button ??= new GUIStyle(GUI.skin.button) { alignment = TextAnchor.MiddleCenter };
            _label ??= new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.UpperCenter,
                normal = { textColor = Color.white },
            };
            _button.fontSize = _label.fontSize = Mathf.RoundToInt(14f * Scale);
        }

        private static Rect ButtonRect(int index)
        {
            float gap = 8f * Scale, height = 46f * Scale;
            float width = (Mathf.Min(Screen.width, 560f * Scale) - gap * (ButtonCount + 1)) / ButtonCount;
            float left = (Screen.width - width * ButtonCount - gap * (ButtonCount - 1)) / 2f;
            float bottom = Screen.height - Screen.safeArea.yMin;
            return new Rect(left + index * (width + gap), bottom - height - gap, width, height);
        }

        private static T Next<T>(T[] items, T current) => items[(Array.IndexOf(items, current) + 1) % items.Length];
    }
}
