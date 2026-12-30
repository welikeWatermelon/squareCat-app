using System;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>빔 화면에서 무대 앞에 놓이는 것: 제목, 단계 표시, 사진 카드, 이름, 버튼.</summary>
    public sealed class BeamCurtain : VisualElement
    {
        private const float WaitStepsTop = 254f, SmallWaitStepsTop = 161f, PaintStepsTop = 620f;

        /// <summary>받침이 이만큼 작아져야 단계 표시와 겹치지 않는다.</summary>
        private const float WaitTileScale = 0.7f;

        private readonly VisualElement _upper, _launcher, _faceSpot, _photoCard, _ending, _flash;
        private readonly Label _title, _body, _name, _metAt;
        private readonly StepStrip _steps = new StepStrip();
        private readonly Sparks _waitSparks, _confetti;
        private readonly Button _send;
        private readonly bool _isDemo;
        private float _lift;
        private bool _isBlocked;

        public BeamCurtain(byte[] sticker, bool isDemo, Action onArrive)
        {
            _isDemo = isDemo;
            _title = Ui.Title("", "beam__title");
            _body = Ui.Text("", "beam__body");
            // 숫자는 디자인 화면의 자리다. 가운데(195, 156)에서 떨어진 거리로 옮겼다.
            _waitSparks = new Sparks(
                (-124f, -59f, 14f), (114f, -71f, 18f), (-98f, 15f, 10f), (98f, 25f, 14f), (-143f, -12f, 8f),
                (140f, -17f, 10f)).With("beam__wait-sparks");
            _confetti = new Sparks(
                (-153f, -200f, 16f), (153f, -190f, 20f), (-119f, -148f, 12f), (130f, -121f, 14f), (-158f, -25f, 18f),
                (157f, 14f, 12f), (-136f, 113f, 14f), (140f, 145f, 18f), (-81f, -210f, 8f), (86f, -189f, 10f),
                (-130f, 281f, 10f), (139f, 288f, 12f)).With("beam__confetti");
            _faceSpot = Ui.Box("beam__face").Untouchable();
            _photoCard = new PhotoCard(sticker, Texts.TakenPhoto, "beam__photo-card").Untouchable();
            _name = Ui.Title("", "beam__name");
            _metAt = Ui.Text("", "beam__met-at");
            _ending = Ui.Box("beam__ending").Untouchable().Holding(_name, _metAt);
            _upper = Ui.Box("beam__upper").Untouchable().Holding(
                _waitSparks, _confetti, _title, _body, _faceSpot, _photoCard, _steps, _ending);
            _launcher = Ui.Box("beam__launcher").Untouchable().Holding(Ui.Icon("beam"));
            _send = Ui.MainButton(Texts.SendToPark, onArrive, "tree").With("beam__send");
            _flash = Ui.Box("beam__flash").Untouchable();
            this.With("layer").Untouchable().Holding(_upper, _launcher, _send, _flash);
        }

        /// <param name="lift">작은 화면에서 위로 올리는 거리.</param>
        public void Fit(ScreenFit fit, float lift)
        {
            _lift = lift;
            _upper.style.top = lift;
            _send.style.bottom = fit.Bottom + (fit.IsSmall ? 0f : 14f);
        }

        /// <summary>서버가 그린 얼굴 그림.</summary>
        public void SetFace(byte[] face) => _faceSpot.Add(new PhotoCard(face, Texts.DrawnFace, "beam__face-card"));

        public void ShowBlocked()
        {
            _isBlocked = true;
            _waitSparks.AddToClassList("sparks--blocked");
            _steps.Set(1, isBlocked: true);
        }

        public void Draw(BeamShow show, CatRecord cat)
        {
            var stage = show.Stage;
            bool isPainting = stage >= BeamStage.Assemble && stage <= BeamStage.Face;
            bool isWaiting = stage == BeamStage.Wait || stage == BeamStage.Return;
            bool isRevealed = stage >= BeamStage.Reveal;
            bool isSmallTile = stage != BeamStage.Wait || show.Tile.Scale < WaitTileScale;
            WriteTitle(stage);

            _launcher.Show(stage <= BeamStage.Flatten);
            _steps.Show(isWaiting && isSmallTile || isPainting);
            // 단계 표시는 무대를 따라 내려가고, 작은 화면에서는 무대만큼만 올라가 있다.
            float waitTop = _lift < 0f ? SmallWaitStepsTop - _lift : WaitStepsTop;
            _steps.style.top = stage == BeamStage.Wait ? waitTop
                : stage == BeamStage.Return ? Mathf.SmoothStep(waitTop, PaintStepsTop, show.Progress)
                : PaintStepsTop;
            if (!_isBlocked) _steps.Set(show.Step);

            _waitSparks.Show(stage == BeamStage.Wait && isSmallTile);
            _faceSpot.Show(isPainting);
            _confetti.Show(isRevealed);
            _confetti.Spread(show.Burst);
            _photoCard.Show(isRevealed);
            _photoCard.style.opacity = show.Burst;
            _ending.Show(isRevealed);
            _ending.style.opacity = show.Burst;
            _send.Show(stage == BeamStage.Hold);
            _flash.style.opacity = show.Flash;
            _flash.Show(show.Flash > 0f);
            if (!isRevealed) return;
            _name.text = cat.Name;
            _metAt.text = Texts.MetAt(cat.Place.Label) + "\n" + (_isDemo ? Texts.DemoNotice : Texts.DrawnByAi);
        }

        private void WriteTitle(BeamStage stage)
        {
            (string title, string body) = stage <= BeamStage.Flatten ? (Texts.BeamTitle, Texts.BeamBody)
                : stage == BeamStage.Build ? (Texts.BuildTitle, Texts.BuildBody)
                : stage <= BeamStage.Return ? ("", "")
                : stage <= BeamStage.Face ? (Texts.PaintTitle, Texts.PaintBody)
                : (Texts.RevealTitle, "");
            _title.text = title;
            _body.text = body;
            _title.EnableInClassList("beam__title--shout", stage <= BeamStage.Flatten);
            _title.EnableInClassList("beam__title--reveal", stage >= BeamStage.Reveal);
        }
    }
}
