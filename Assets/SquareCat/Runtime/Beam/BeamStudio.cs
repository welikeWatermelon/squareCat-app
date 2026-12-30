using System;
using System.Collections.Generic;
using SquareCat.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SquareCat
{
    /// <summary>
    /// 네모네모빔의 입체 부분. 조각과 민무늬 고양이를 한 방에서, 칠한 고양이를 다른 방에서 찍는다.
    /// 언제 무엇이 어디에 있는지는 BeamShow가 정하고, 여기서는 그대로 옮긴다.
    /// </summary>
    public sealed class BeamStudio : IDisposable
    {
        /// <summary>그림 한 변에 담기는 길이. 1이 화면 100pt이다.</summary>
        public const float Width = 4.4f;

        private const int Pixels = 1024, PlainRoom = 0, PaintedRoom = 1;
        private static readonly CatPart[] Parts = (CatPart[])Enum.GetValues(typeof(CatPart));

        private readonly BeamShow _show;
        private readonly Material _surface;
        private readonly Color _tile;
        private readonly CatStudio _plainRoom;
        private readonly CatView _plain;
        private readonly BeamCellMesh _cells;
        private CatStudio _paintedRoom;
        private CatView _painted;
        private Outfit _outfit;
        private bool _hasFace;

        /// <param name="tile">그림 뒤에 놓일 받침의 색.</param>
        public BeamStudio(BeamShow show, BodyType body, Material surface, Color tile)
        {
            _show = show;
            _surface = surface;
            _tile = tile;
            _plainRoom = CatStudio.Create(PlainRoom, Pixels, Width, tile);
            _plain = _plainRoom.AddCat(body, new CatLook(), CatPaint.Blank, null, surface);
            _cells = new BeamCellMesh(_plainRoom.transform, show.Cells, surface);
            Move(0f);
        }

        /// <summary>아직 칠하지 않은 고양이와 조각.</summary>
        public Texture PlainPicture => _plainRoom.Picture;

        /// <summary>칠한 고양이. 얼굴이 도착하기 전에는 null.</summary>
        public Texture PaintedPicture => _paintedRoom != null ? _paintedRoom.Picture : null;

        /// <summary>칠이 올라온 높이를 그림 아래에서부터 0~1로 바꾼 값.</summary>
        public float CoatLine
        {
            get
            {
                const float toes = -0.35f, tips = 0.25f; // 앞발은 발 높이보다 조금 아래, 귀는 키보다 조금 위에 보인다.
                float bottom = _show.FloorY + toes;
                float top = _show.FloorY + _plain.Cat.Body.Height * _show.CatSize + tips;
                return Mathf.Lerp(bottom, top, _show.CoatLine) / Width + 0.5f;
            }
        }

        public void SetBody(BodyType body)
        {
            _plain.SetBody(body);
            if (_painted != null) _painted.SetBody(body);
        }

        /// <param name="facelessCoat">얼굴이 나타나기 전에 입고 있을 칠.</param>
        public void Dress(Outfit outfit, byte[] facelessCoat)
        {
            _outfit = outfit;
            _plain.SetLook(outfit.Look);
            _paintedRoom = CatStudio.Create(PaintedRoom, Pixels, Width, _tile);
            _painted = _paintedRoom.AddCat(
                _plain.Cat.Body.Type, outfit.Look, outfit.Paint.WithoutFace(), facelessCoat, _surface);
            Move(0f);
        }

        public void Move(float deltaTime)
        {
            _cells.Move(_show);
            Move(_plain, deltaTime);
            if (_painted == null) return;
            if (_show.HasFace && !_hasFace)
            {
                _hasFace = true;
                _painted.SetPaint(_outfit.Paint, _outfit.Coat);
            }
            Move(_painted, deltaTime);
        }

        public void Dispose()
        {
            _cells.Dispose();
            Object.Destroy(_plainRoom.gameObject);
            if (_paintedRoom != null) Object.Destroy(_paintedRoom.gameObject);
        }

        private void Move(CatView view, float deltaTime)
        {
            view.transform.parent.gameObject.SetActive(_show.CatSize > 0.01f);
            view.Cat.Age += deltaTime;
            view.Cat.SitBlend = _show.CatSit;
            foreach (var part in Parts) view.Loosen(part, _show.PartOffset(part), _show.PartScale(part));
            view.Refresh();
            CatStudio.Stand(view, _show.CatSize, _show.FloorY, _show.CatStretch);
        }
    }
}
