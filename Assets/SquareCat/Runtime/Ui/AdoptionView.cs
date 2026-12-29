using System;
using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace SquareCat
{
    /// <summary>네모네모빔을 보여 주면서 서버의 답을 기다린다.</summary>
    public sealed class AdoptionView : AppView
    {
        private readonly CatRecord _cat;
        private readonly BodyType _body;
        private readonly CatLibrary _library;
        private readonly IAdoptionClient _client;
        private readonly Action _onDone;
        private readonly BeamStageView _stage;
        private readonly Label _caption, _name, _failure;
        private readonly VisualElement _flash, _failed;
        private readonly Button _retry;

        public AdoptionView(
            CatRecord cat, BodyType body, CatLibrary library, IAdoptionClient client, Material surface,
            Action onDone, Action onBack)
        {
            _cat = cat;
            _body = body;
            _library = library;
            _client = client;
            _onDone = onDone;
            _stage = BeamStageView.Create(
                surface, library.LoadImage(cat, CatImage.Photo), library.LoadImage(cat, CatImage.Cutout));
            _flash = Ui.Box("adoption__flash");
            _flash.pickingMode = PickingMode.Ignore;
            _caption = Ui.Text(Texts.BeamWaiting, "adoption__caption");
            _name = Ui.Text(cat.Name, "adoption__name");
            _failure = Ui.Text("", "body");
            _retry = Ui.Button(Texts.Retry, Adopt, "button--main");
            _failed = Ui.Box("dialog").Holding(
                Ui.Box("dialog__card").Holding(_failure, _retry, Ui.Button(Texts.Close, onBack, "button--quiet")));

            this.With("adoption").Holding(_flash, _name, _caption, _failed);
            Adopt();
        }

        public override void Tick()
        {
            var show = _stage.Show;
            _flash.style.opacity = show.Flash;
            _name.Show(show.Stage == BeamStage.Hold);
            _caption.Show(show.Stage < BeamStage.Gather || show.Stage == BeamStage.Hold);
            _caption.text = show.Stage == BeamStage.Charge ? Texts.BeamWaiting
                : show.Stage == BeamStage.Hold ? Texts.BeamDone : Texts.BeamFire;
            if (show.Stage == BeamStage.Done) _onDone();
        }

        protected override void OnClose() => Object.Destroy(_stage.gameObject);

        private async void Adopt()
        {
            _failed.Show(false);
            try
            {
                var result = await _client.AdoptAsync(_library.LoadImage(_cat, CatImage.Photo));
                // 서버에서 횟수를 썼으니 화면을 나갔더라도 받은 얼굴은 저장한다.
                _library.Adopt(_cat, _body, result);
                var paint = CatDresser.Dress(_cat.Traits, result.FaceImage);
                var coat = await Task.Run(() => PaintAtlas.Render(paint));
                if (!IsClosed) _stage.Reveal(_body, paint, CatAppearance.ToLook(_cat.Traits), coat);
            }
            catch (AdoptionException error)
            {
                Fail(error.Message, error.CanRetry);
            }
            catch (Exception error)
            {
                Debug.LogException(error);
                Fail(Texts.AdoptionFailed, true);
            }
        }

        private void Fail(string message, bool canRetry)
        {
            if (IsClosed) return;
            _failure.text = message;
            _retry.Show(canRetry);
            _failed.Show(true);
        }
    }
}
