using System;
using System.Collections.Generic;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace SquareCat
{
    /// <summary>마름 · 보통 · 뚱뚱 중에서 고른다. 그림은 앱의 3D 모델을 찍은 것이다.</summary>
    public sealed class BodyPicker : VisualElement
    {
        private const int FirstRoom = 10, Pixels = 256;
        private const float PictureWidth = 2.6f, CatSize = 1f, FloorY = -1f;
        private static readonly BodyType[] Order = { BodyType.Slim, BodyType.Normal, BodyType.Chubby };

        private readonly Dictionary<BodyType, VisualElement> _choices = new Dictionary<BodyType, VisualElement>();
        private readonly List<CatStudio> _studios = new List<CatStudio>();
        private readonly Action<BodyType> _onChanged;

        public BodyPicker(BodyType body, Material surface, Action<BodyType> onChanged)
        {
            Body = body;
            _onChanged = onChanged;
            this.With("body-picker");
            foreach (var type in Order) Add(_choices[type] = NewChoice(type, surface));
            Mark();
            RegisterCallback<DetachFromPanelEvent>(_ => CloseStudios());
        }

        public BodyType Body { get; private set; }

        private Button NewChoice(BodyType type, Material surface)
        {
            var studio = CatStudio.Create(FirstRoom + _studios.Count, Pixels, PictureWidth, Color.white);
            var cat = studio.AddCat(type, new CatLook(), CatPaint.Blank, null, surface);
            cat.Refresh();
            CatStudio.Stand(cat, CatSize, FloorY);
            studio.TakeOnce();
            _studios.Add(studio);
            return Ui.Press(() => Choose(type), "body-choice").Holding(
                new Image { image = studio.Picture }.With("body-choice__picture"),
                Ui.Text(Texts.BodyName(type), "body-choice__name"),
                Ui.Box("body-choice__check").Holding(Ui.Icon("check")));
        }

        private void Choose(BodyType type)
        {
            if (Body == type) return;
            Body = type;
            Mark();
            _onChanged?.Invoke(type);
        }

        private void Mark()
        {
            foreach (var pair in _choices) pair.Value.EnableInClassList("body-choice--chosen", pair.Key == Body);
        }

        private void CloseStudios()
        {
            foreach (var studio in _studios)
                if (studio != null) Object.Destroy(studio.gameObject);
            _studios.Clear();
        }
    }
}
