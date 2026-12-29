using System;
using System.IO;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>앱의 시작점. 필요한 것을 만들어 연결하고, 화면을 바꾼다.</summary>
    public sealed class AppController : MonoBehaviour
    {
        [SerializeField] private AppConfig _config;
        [SerializeField] private Camera _camera;

        private CatLibrary _library;
        private ParkController _park;
        private ParkResidents _residents;
        private IAdoptionClient _adoptions;
        private IPhotoPicker _picker;
        private PhotoStudio _studio;
        private readonly LocationFinder _locations = new LocationFinder();
        private VisualElement _root;
        private AppView _view;
        private Rect _safeArea;

        /// <summary>에디터 메뉴에서 장면을 만들 때 쓴다.</summary>
        public void Connect(AppConfig config, Camera viewCamera)
        {
            _config = config;
            _camera = viewCamera;
        }

        private async void Start()
        {
            Application.targetFrameRate = 60;
            var json = new UnityJson();
            string folder = Path.Combine(Application.persistentDataPath, "cats");
            _library = new CatLibrary(new FileCatStore(folder, json), () => DateTimeOffset.Now);
            _adoptions = _config.ServerUrl.Length > 0
                ? new HttpAdoptionClient(_config.ServerUrl, DeviceId.Get(), json)
                : (IAdoptionClient)new DemoAdoptionClient();
            ConnectPhotos();

            _park = new GameObject("Park").AddComponent<ParkController>();
            _park.Init(_config.Surface, _camera, Environment.TickCount);
            _residents = new ParkResidents(_library, _park);

            BuildScreen();
            ShowPark();
            await _residents.MoveInAllAsync();
        }

        private void Update()
        {
            if (_view == null) return;
            KeepInSafeArea();
            _view.Tick();
        }

        private void ConnectPhotos()
        {
#if UNITY_IOS && !UNITY_EDITOR
            var photos = IosPhotos.Create(transform);
            _picker = photos;
            _studio = new PhotoStudio(photos);
#else
            _picker = new EditorPhotoPicker();
            _studio = new PhotoStudio(new OvalCutoutMaker());
#endif
        }

        private void BuildScreen()
        {
            var document = new GameObject("Screen").AddComponent<UIDocument>();
            document.panelSettings = _config.Panel;
            _root = document.rootVisualElement;
            _root.styleSheets.Add(_config.Style);
            _root.style.unityFontDefinition = FontDefinition.FromFont(_config.Font);
            _root.With("root");
        }

        private void Show(AppView view)
        {
            _view?.Close();
            _view = view;
            _root.Add(view);
        }

        private void ShowPark() => Show(new ParkView(_park, _residents, ShowCamera, ShowCollection, ShowDetail));

        private void ShowCamera() => Show(new CameraView(_studio, _picker, ShowSave, ShowPark));

        private void ShowSave(CatPhoto photo) =>
            Show(new SaveView(photo, _library, _locations, ShowDetail, ShowCamera));

        private void ShowCollection() => Show(new CollectionView(_library, ShowDetail, ShowPark));

        private void ShowDetail(CatRecord cat) => Show(new DetailView(
            cat, _library, _adoptions, body => AskConsent(cat, body), ShowPark, () => AskDelete(cat), ShowCollection));

        private void AskConsent(CatRecord cat, BodyType body)
        {
            if (_adoptions.IsDemo || PhotoConsent.IsGiven)
            {
                ShowAdoption(cat, body);
                return;
            }
            _root.Add(new ConfirmDialog(Texts.ConsentTitle, Texts.ConsentBody, Texts.ConsentAgree, false, () =>
            {
                PhotoConsent.Give();
                ShowAdoption(cat, body);
            }));
        }

        private void ShowAdoption(CatRecord cat, BodyType body) => Show(new AdoptionView(
            cat, body, _library, _adoptions, _config.Surface, () => WelcomeToPark(cat), () => ShowDetail(cat)));

        private async void WelcomeToPark(CatRecord cat)
        {
            ShowPark();
            var view = await _residents.MoveInAsync(cat);
            if (view != null) _park.DropIn(view);
        }

        private void AskDelete(CatRecord cat) => _root.Add(new ConfirmDialog(
            Texts.DeleteTitle, Texts.DeleteBody, Texts.Delete, true, () =>
            {
                _residents.MoveOut(cat);
                _library.Delete(cat);
                ShowCollection();
            }));

        /// <summary>노치와 아래쪽 홈 막대에 버튼이 가리지 않게 한다.</summary>
        private void KeepInSafeArea()
        {
            var area = Screen.safeArea;
            float width = _root.layout.width;
            if (area == _safeArea || !(width > 0f) || Screen.width == 0) return;
            _safeArea = area;
            float scale = width / Screen.width;
            _root.style.paddingLeft = area.xMin * scale;
            _root.style.paddingRight = (Screen.width - area.xMax) * scale;
            _root.style.paddingTop = (Screen.height - area.yMax) * scale;
            _root.style.paddingBottom = area.yMin * scale;
        }
    }
}
