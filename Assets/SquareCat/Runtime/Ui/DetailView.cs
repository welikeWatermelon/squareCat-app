using System;
using System.Collections.Generic;
using System.Linq;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>고양이 한 마리. 입양 전이면 체형을 고르고 입양할 수 있다.</summary>
    public sealed class DetailView : AppView
    {
        private static readonly BodyType[] Bodies = { BodyType.Chubby, BodyType.Normal, BodyType.Slim };

        private readonly PictureView _picture;
        private readonly Dictionary<BodyType, Button> _bodyButtons = new Dictionary<BodyType, Button>();
        private readonly Label _remaining;
        private readonly Button _adopt;
        private BodyType _body = BodyType.Normal;

        public DetailView(
            CatRecord cat, CatLibrary library, IAdoptionClient client,
            Action<BodyType> onAdopt, Action onPark, Action onDelete, Action onBack)
        {
            _picture = new PictureView(library.LoadImage(cat, CatImage.Cutout), "portrait__picture");
            var scroll = new ScrollView().With("page__scroll").Holding(
                Ui.Box("portrait").Holding(_picture),
                Ui.Text(cat.Name, "title"),
                Ui.Text(Describe(cat), "body"));
            if (cat.Place.HasCoordinates)
                scroll.Add(Ui.Button(Texts.OpenMap, () => Application.OpenURL(cat.Place.MapUrl(cat.Name)), "button--small"));

            var bottom = Ui.Box("page__bottom");
            if (cat.IsAdopted)
            {
                bottom.Add(Ui.Button(Texts.GoToPark, onPark, "button--main"));
            }
            else
            {
                scroll.Add(Ui.Text(Texts.ChooseBody, "label"));
                scroll.Add(NewBodyPicker());
                scroll.Add(Ui.Text(Texts.AdoptNote, "note"));
                _remaining = Ui.Text(client.IsDemo ? Texts.DemoNotice : "", "note", "note--center");
                _adopt = Ui.Button(Texts.Adopt, () => onAdopt(_body), "button--main");
                bottom.Holding(_remaining, _adopt);
                if (!client.IsDemo) ShowRemaining(client);
            }
            scroll.Add(Ui.Button(Texts.Delete, onDelete, "button--quiet", "detail__delete"));
            this.With("page").Holding(Ui.Header("", Texts.Back, onBack), scroll, bottom);
        }

        protected override void OnClose() => _picture.Release();

        private static string Describe(CatRecord cat) =>
            string.Join(" · ", new[] { cat.MetOn, cat.Place.Label }.Where(text => text.Length > 0));

        private VisualElement NewBodyPicker()
        {
            var row = Ui.Box("choices");
            foreach (var body in Bodies)
            {
                var button = Ui.Button(Texts.BodyName(body), () => Choose(body), "choice");
                _bodyButtons[body] = button;
                row.Add(button);
            }
            Choose(_body);
            return row;
        }

        private void Choose(BodyType body)
        {
            _body = body;
            foreach (var pair in _bodyButtons) pair.Value.EnableInClassList("choice--on", pair.Key == body);
        }

        private async void ShowRemaining(IAdoptionClient client)
        {
            try
            {
                int remaining = await client.GetRemainingAsync();
                _remaining.text = Texts.RemainingToday(remaining);
                _adopt.SetEnabled(remaining > 0);
            }
            catch (AdoptionException)
            {
                // 횟수를 몰라도 입양은 눌러 볼 수 있다. 정확한 이유는 그때 알려 준다.
            }
        }
    }
}
