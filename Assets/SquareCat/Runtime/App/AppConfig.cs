using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>앱이 쓰는 파일과 서버 주소. 비밀 값은 넣지 않는다.</summary>
    public sealed class AppConfig : ScriptableObject
    {
        [SerializeField, Tooltip("예: http://localhost:8000. 비워 두면 서버 없이 연습 모드로 돈다.")]
        private string _serverUrl = "";

        [SerializeField] private Material _surface;
        [SerializeField] private PanelSettings _panel;
        [SerializeField] private StyleSheet _style;
        [SerializeField] private Font _font;

        public string ServerUrl => (_serverUrl ?? "").Trim().TrimEnd('/');
        public Material Surface => _surface;
        public PanelSettings Panel => _panel;
        public StyleSheet Style => _style;

        /// <summary>한글이 들어 있는 글꼴. Unity의 기본 글꼴에는 한글이 없다.</summary>
        public Font Font => _font;

        /// <summary>에디터 메뉴에서 파일을 연결할 때 쓴다. 서버 주소는 건드리지 않는다.</summary>
        public void Connect(Material surface, PanelSettings panel, StyleSheet style, Font font)
        {
            _surface = surface;
            _panel = panel;
            _style = style;
            _font = font;
        }
    }
}
