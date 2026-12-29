using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    /// <summary>
    /// 네모냥이를 화면 조각에 넣을 그림으로 찍는 방. 공원에서 멀리 떨어진 곳에 만들고 전용 카메라로 찍는다.
    /// 배경은 투명하다. 다 쓰면 GameObject를 지운다.
    /// </summary>
    public sealed class CatStudio : MonoBehaviour
    {
        private const float CameraDistance = 10f, RoomWidth = 40f;
        private const int Smoothness = 4; // MSAA
        private static readonly Vector3 FarFromPark = new Vector3(0f, 300f, 0f);

        private Camera _camera;
        private RenderTexture _texture;
        private bool _isStill;
        private int _framesLeft;

        /// <summary>찍은 그림.</summary>
        public Texture Picture => _texture;

        /// <param name="room">방 번호. 같은 때에 쓰는 방끼리는 달라야 서로 찍히지 않는다.</param>
        /// <param name="pixels">그림 한 변의 픽셀 수.</param>
        /// <param name="width">그림 한 변에 담기는 길이.</param>
        /// <param name="edge">그림이 놓일 바탕색. 투명한 가장자리에 다른 색이 묻지 않게 한다.</param>
        public static CatStudio Create(int room, int pixels, float width, Color edge)
        {
            var studio = new GameObject("CatStudio " + room).AddComponent<CatStudio>();
            studio.transform.position = FarFromPark + Vector3.right * (RoomWidth * room);
            studio.Build(pixels, width, edge);
            return studio;
        }

        /// <summary>움직이지 않는 그림이면 한 번만 찍고 카메라를 끈다.</summary>
        public void TakeOnce()
        {
            _isStill = true;
            _framesLeft = 2;
        }

        public CatView AddCat(BodyType body, CatLook look, CatPaint paint, byte[] coat, Material surface)
        {
            var cat = new Cat { Body = CatBody.Create(body, look), Look = look, Paint = paint };
            var view = new GameObject("Cat").AddComponent<CatView>();
            var spot = new GameObject("Spot").transform;
            spot.SetParent(transform, false);
            view.transform.SetParent(spot, false);
            view.Init(cat, surface, coat);
            return view;
        }

        /// <summary>고양이를 보는 사람 쪽으로 비스듬히 세운다.</summary>
        /// <param name="floor">발이 닿는 높이. 그림 가운데가 0이다.</param>
        /// <param name="stretch">1보다 크면 위로 늘어난다.</param>
        public static void Stand(CatView view, float size, float floor, float stretch = 1f)
        {
            var spot = view.transform.parent;
            spot.localPosition = new Vector3(0f, floor, 0f);
            spot.localRotation = Quaternion.Euler(BeamShow.CatPitch, 0f, 0f) * Quaternion.Euler(0f, BeamShow.CatTurn, 0f);
            float side = size / Mathf.Sqrt(stretch);
            spot.localScale = new Vector3(side, size * stretch, side);
        }

        private void Build(int pixels, float width, Color edge)
        {
            _texture = new RenderTexture(pixels, pixels, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
            {
                name = "CatPicture", antiAliasing = Smoothness,
            };
            _camera = new GameObject("StudioCamera").AddComponent<Camera>();
            _camera.transform.SetParent(transform, false);
            _camera.transform.localPosition = new Vector3(0f, 0f, -CameraDistance);
            _camera.orthographic = true;
            _camera.orthographicSize = width / 2f;
            _camera.farClipPlane = CameraDistance * 2f;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            edge.a = 0f;
            _camera.backgroundColor = edge;
            _camera.allowHDR = false; // HDR 그림에는 투명도가 남지 않는다.
            _camera.targetTexture = _texture;
        }

        private void LateUpdate()
        {
            if (_isStill && _framesLeft-- <= 0) _camera.enabled = false;
        }

        private void OnDestroy()
        {
            if (_camera != null) _camera.targetTexture = null;
            _texture.Release();
            Destroy(_texture);
        }
    }
}
