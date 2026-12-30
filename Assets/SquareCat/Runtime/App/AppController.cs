using System;
using System.Collections.Generic;
using System.IO;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>앱의 시작점. 필요한 것을 만들어 연결한다. 화면을 오가는 일은 AppScreens가 맡는다.</summary>
    public sealed class AppController : MonoBehaviour
    {
        /// <summary>서버는 28초에 그리기를 멈추고 횟수를 돌려준다. 앱은 그 답이 올 때까지 기다린다.</summary>
        private const float AdoptionPatienceSeconds = 30f;

        [SerializeField] private AppConfig _config;
        [SerializeField] private Camera _camera;
        [SerializeField] private Light _sun;

        private AppServices _app;
        private AppRouter _router;
        private VisualElement _root;

        /// <summary>에디터 메뉴에서 장면을 만들 때 쓴다.</summary>
        public void Connect(AppConfig config, Camera viewCamera, Light sun)
        {
            _config = config;
            _camera = viewCamera;
            _sun = sun;
        }

        private async void Start()
        {
            Application.targetFrameRate = 60;
            _app = CreateServices();
            _root = CreateRoot();
            _router = new AppRouter(_root, _app.Device, view => _app.Park.SetVisible(view.ShowsPark));
            FollowPhoneTheme();
            new AppScreens(_router, _app).ShowPark();
            await _app.Desk.RefreshAsync();
        }

        private void Update() => _router?.Tick();

        /// <summary>다른 앱에서 돌아오면 폰의 밝기 설정이 바뀌어 있을 수 있다.</summary>
        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus && _router != null) FollowPhoneTheme();
        }

        private void FollowPhoneTheme()
        {
            bool isDark = _app.Device.IsDark;
            _root.EnableInClassList("theme--dark", isDark);
            _root.EnableInClassList("root--calm", _app.Device.IsCalm);
            _app.Park.SetNight(isDark);
        }

        private AppServices CreateServices()
        {
            var json = new UnityJson();
            string folder = Path.Combine(Application.persistentDataPath, "cats");
            var library = new CatLibrary(new FileCatStore(folder, json), () => DateTimeOffset.Now);
            var client = _config.ServerUrl.Length > 0
                ? new HttpAdoptionClient(_config.ServerUrl, DeviceId.Get(), json)
                : (IAdoptionClient)new DemoAdoptionClient();
            var park = new GameObject("Park").AddComponent<ParkController>();
            park.Init(_config.Assets.Surface, _config.Assets.Glow, _camera, _sun, Environment.TickCount);

            var app = new AppServices
            {
                Config = _config,
                Library = library,
                Desk = new AdoptionDesk(library, client, TimeSpan.FromSeconds(AdoptionPatienceSeconds)),
                Park = park,
                Residents = new ParkResidents(library, park),
            };
            ConnectDevice(app);
            app.Locations = new LocationFinder(app.Device);
            return app;
        }

        /// <summary>폰에서만 되는 기능. 에디터에서는 화면을 확인할 수 있게 가짜를 쓴다.</summary>
        private void ConnectDevice(AppServices app)
        {
#if UNITY_IOS && !UNITY_EDITOR
            var photos = IosPhotos.Create(transform);
            app.Picker = photos;
            app.Photos = new PhotoStudio(photos);
            app.Maps = IosMapPainter.Create(transform);
            app.Device = new IosDevice();
            app.SendingNote = Texts.SendingToAppleMap;
#elif UNITY_ANDROID && !UNITY_EDITOR
            var photos = AndroidPhotos.Create(transform);
            app.Picker = photos;
            app.Photos = new PhotoStudio(photos);
            app.Device = new AndroidDevice();
            app.SendingNote = Texts.SendingToMlKit;
#else
            app.Picker = new EditorPhotoPicker();
            app.Photos = new PhotoStudio(new OvalCutoutMaker());
            app.Maps = new SketchMapPainter();
            app.Device = new EditorDevice(_config);
            app.SendingNote = Texts.SendingToAppleMap;
#endif
        }

        private VisualElement CreateRoot()
        {
            var assets = _config.Assets;
            var panel = Instantiate(assets.Panel); // 파일을 고치지 않게 복사해서 쓴다.
            var text = ScriptableObject.CreateInstance<PanelTextSettings>();
#pragma warning disable CS0618 // 새 글자 엔진은 알아서 하지만, 지금 엔진에는 이 설정이 있어야 한다.
            text.lineBreakingRules.useModernHangulLineBreakingRules = true; // 낱말 가운데에서 줄이 바뀌지 않게 한다.
#pragma warning restore CS0618
            // 제목 글꼴에는 자주 쓰는 한글만 있다. 이름은 사용자가 적으므로 없는 글자가 나올 수 있다.
            text.fallbackFontAssets = new List<FontAsset> { FontAsset.CreateFontAsset(assets.SpareFont) };
            panel.textSettings = text;

            var document = new GameObject("Screen").AddComponent<UIDocument>();
            document.panelSettings = panel;
            var root = document.rootVisualElement.With("root");
            foreach (var style in assets.Styles) root.styleSheets.Add(style);
            return root;
        }
    }
}
