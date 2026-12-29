using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>앱이 쓰는 파일과 주소. 비밀 값은 넣지 않는다.</summary>
    public sealed class AppConfig : ScriptableObject
    {
        [SerializeField, Tooltip("예: http://localhost:8000. 비워 두면 서버 없이 연습 모드로 돈다.")]
        private string _serverUrl = "";

        [SerializeField, Tooltip("개인정보 처리방침 주소. 비워 두면 '준비 중'으로 보인다.")]
        private string _privacyUrl = "";

        [Header("에디터에서만 쓰는 미리 보기")]
        [SerializeField, Tooltip("폰이 어두운 화면일 때의 모습을 본다.")]
        private bool _previewsDark;

        [SerializeField, Tooltip("폰의 '동작 줄이기'가 켜져 있을 때의 모습을 본다.")]
        private bool _previewsCalm;

        [Header("메뉴 '네모냥이 > 앱 장면 만들기'가 채우는 것")]
        [SerializeField] private AppAssets _assets = new AppAssets();

        public string ServerUrl => (_serverUrl ?? "").Trim().TrimEnd('/');
        public string PrivacyUrl => (_privacyUrl ?? "").Trim();
        public bool PreviewsDark => _previewsDark;
        public bool PreviewsCalm => _previewsCalm;
        public AppAssets Assets => _assets;

        /// <summary>에디터 메뉴에서 파일을 연결할 때 쓴다. 사람이 적은 값은 건드리지 않는다.</summary>
        public void Connect(AppAssets assets) => _assets = assets;

        [Serializable]
        public sealed class AppAssets
        {
            [Tooltip("빛을 받는 기본 재질")] public Material Surface;
            [Tooltip("빛을 받지 않는 재질")] public Material Glow;
            public PanelSettings Panel;
            [Tooltip("뒤에 있는 것이 앞의 것을 덮어쓴다.")] public StyleSheet[] Styles = new StyleSheet[0];
            [Tooltip("다른 글꼴에 없는 글자를 대신 그린다.")] public Font SpareFont;
            public TextAsset[] Licenses = new TextAsset[0];

            public string LicenseText => string.Join("\n\n\n", Licenses.Select(license => license.text));
        }
    }
}
