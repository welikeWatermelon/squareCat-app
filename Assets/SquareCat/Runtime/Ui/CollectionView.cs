using System;
using System.Collections.Generic;
using SquareCat.Core;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>지금까지 만난 고양이. 입양하지 않은 고양이도 여기에 있다.</summary>
    public sealed class CollectionView : AppView
    {
        private readonly CatLibrary _library;
        private readonly List<PictureView> _pictures = new List<PictureView>();
        private readonly Queue<(CatRecord Cat, VisualElement Frame)> _waiting =
            new Queue<(CatRecord, VisualElement)>();

        public CollectionView(CatLibrary library, Action<CatRecord> onOpen, Action onBack)
        {
            _library = library;
            var grid = Ui.Box("grid");
            foreach (var cat in library.Cats) grid.Add(NewCard(cat, onOpen));

            this.With("page").Holding(Ui.Header(Texts.CollectionTitle, Texts.Back, onBack));
            if (library.Cats.Count == 0) Add(Ui.Box("page__empty").Holding(Ui.Text(Texts.CollectionEmpty, "body")));
            else Add(new ScrollView().With("page__scroll").Holding(grid));
        }

        /// <summary>그림을 한 프레임에 하나씩 열어서 고양이가 많아도 화면이 멈추지 않는다.</summary>
        public override void Tick()
        {
            if (_waiting.Count == 0) return;
            var (cat, frame) = _waiting.Dequeue();
            var picture = new PictureView(_library.LoadImage(cat, CatImage.Cutout), "card__picture");
            _pictures.Add(picture);
            frame.Add(picture);
        }

        protected override void OnClose()
        {
            foreach (var picture in _pictures) picture.Release();
        }

        private VisualElement NewCard(CatRecord cat, Action<CatRecord> onOpen)
        {
            var frame = Ui.Box("card__frame");
            _waiting.Enqueue((cat, frame));
            return Ui.Block("", () => onOpen(cat), "card").Holding(
                frame,
                Ui.Text(cat.Name, "card__name"),
                cat.IsAdopted
                    ? Ui.Text(Texts.InPark, "card__state", "card__state--in")
                    : Ui.Text(Texts.NotAdopted, "card__state", "card__state--out"));
        }
    }
}
