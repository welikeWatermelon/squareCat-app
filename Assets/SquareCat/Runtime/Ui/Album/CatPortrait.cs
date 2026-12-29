using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>앉아서 숨 쉬는 네모냥이 한 마리. 3D 모델을 따로 찍어서 보여 준다.</summary>
    public sealed class CatPortrait : Image
    {
        private const int Room = 20, Pixels = 1024;
        private const float PictureWidth = 2.9f, CatSize = 1.12f, FloorY = -1.02f;

        private readonly CatStudio _studio;
        private readonly CatView _cat;

        /// <param name="tile">뒤에 깔릴 바탕의 색.</param>
        public CatPortrait(BodyType body, Outfit outfit, Material surface, Color tile)
        {
            this.With("portrait").Untouchable();
            _studio = CatStudio.Create(Room, Pixels, PictureWidth, tile);
            _cat = _studio.AddCat(body, outfit.Look, outfit.Paint, outfit.Coat, surface);
            _cat.Cat.SitBlend = 1f;
            CatStudio.Stand(_cat, CatSize, FloorY);
            image = _studio.Picture;
            RegisterCallback<DetachFromPanelEvent>(_ => Object.Destroy(_studio.gameObject));
        }

        public void SetBody(BodyType body) => _cat.SetBody(body);

        public void Tick()
        {
            _cat.Cat.Age += Time.deltaTime;
            _cat.Refresh();
        }
    }
}
