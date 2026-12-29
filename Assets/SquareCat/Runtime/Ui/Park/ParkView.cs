using System;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>첫 화면. 뒤에 공원이 보이고, 고양이를 누르면 반응한다.</summary>
    public sealed class ParkView : AppView
    {
        private const int SamplesAtOnce = 3;
        private const float ToastSeconds = 2.5f, ArrivalTagSeconds = 3f;

        private readonly ParkController _park;
        private readonly ParkResidents _residents;
        private readonly VisualElement _top, _toast, _empty;
        private readonly Label _count, _toastText;
        private readonly NameTag _tag;
        private readonly Sparks _sparks;
        private readonly TabBar _tabs;
        private CatView _arrived;
        private float _arrivedAt;

        public ParkView(
            ParkController park, ParkResidents residents,
            Action onBring, Action onAlbum, Action onMore, Action<CatRecord> onDetail)
        {
            _park = park;
            _residents = residents;
            var ground = Ui.Box("layer");
            ground.RegisterCallback<PointerDownEvent>(OnTapGround);

            _count = Ui.Text("", "badge");
            _top = Ui.Box("park__top").Untouchable().Holding(
                Ui.Raised(Ui.Box("park__chip").Holding(Ui.Title(Texts.MyPark, "park__chip-name"), _count)),
                Ui.Raised(Ui.SquareButton("dots", onMore)));
            _toastText = Ui.Title("", "toast__text");
            _toast = Ui.Box("park__toast").Untouchable().Holding(Ui.Raised(
                Ui.Box("toast__face").Holding(Ui.Box("toast__check").Holding(Ui.Icon("check")), _toastText), "toast"));
            _toast.Show(false);
            _empty = NewEmptyCard();
            _tag = new NameTag(onDetail);
            _sparks = new Sparks(
                (-47f, -90f, 12f), (69f, -102f, 16f), (-61f, -13f, 10f), (80f, 0f, 12f), (-77f, -54f, 8f), (96f, -51f, 10f));
            _tabs = new TabBar(TabBar.Tab.Park, () => { }, onBring, onAlbum);

            this.With("park").Untouchable().Holding(ground, _sparks, _tag, _top, _toast, _empty, _tabs);
            Refresh();
        }

        public override bool ShowsPark => true;

        public override void Fit(ScreenFit fit)
        {
            _top.style.top = fit.Top;
            _toast.style.top = fit.Top + 64f;
            _empty.style.bottom = fit.Bottom + 86f;
            _tabs.Fit(fit);
        }

        public override void Tick() => Refresh();

        /// <summary>새 네모냥이가 들어왔다고 알린다.</summary>
        public void Welcome(CatView cat, string text)
        {
            _arrived = cat;
            _arrivedAt = Time.time;
            _toastText.text = text;
        }

        private void Refresh()
        {
            int count = _residents.Count;
            _count.text = Texts.Count(count);
            _empty.Show(count == 0);

            float age = _arrived != null ? Time.time - _arrivedAt : float.MaxValue;
            _toast.Show(age < ToastSeconds);
            RefreshSparks(age);
            if (_arrived != null && age > ArrivalTagSeconds)
            {
                if (_park.Selected == _arrived) _park.Select(null);
                _arrived = null;
            }
            var record = _park.Selected != null ? _residents.RecordOf(_park.Selected) : null;
            _tag.Show(record != null);
            if (record != null) _tag.Follow(record, ToPanel(_park.AboveHead(_park.Selected)), layout.width);
        }

        /// <summary>땅에 닿을 때 조각이 튀고 사라진다.</summary>
        private void RefreshSparks(float age)
        {
            float t = (age - 0.3f) / 0.35f;
            _sparks.Show(t > 0f && age < 1.4f);
            if (!(t > 0f && age < 1.4f)) return;
            var head = ToPanel(_park.AboveHead(_arrived));
            _sparks.style.left = head.x;
            _sparks.style.top = head.y + 60f;
            _sparks.Spread(Mathf.SmoothStep(0f, 1f, t));
        }

        private Vector2 ToPanel(Vector2 viewport) =>
            new Vector2(viewport.x * layout.width, (1f - viewport.y) * layout.height);

        private void OnTapGround(PointerDownEvent pressed)
        {
            _arrived = null;
            // 화면 요소는 왼쪽 위부터, 카메라는 왼쪽 아래부터 잰다.
            _park.TapAt(new Vector2(
                pressed.position.x / layout.width * Screen.width,
                (1f - pressed.position.y / layout.height) * Screen.height));
        }

        private VisualElement NewEmptyCard()
        {
            var face = Ui.Box("park__empty-face").Holding(
                Ui.Title(Texts.ParkEmptyTitle, "park__empty-title"), Ui.Text(Texts.ParkEmptyBody, "park__empty-body"));
            if (Debug.isDebugBuild) face.Add(Ui.QuietButton(Texts.AddSamples, AddSamples));
            return Ui.Box("park__empty").Untouchable().Holding(
                Ui.Raised(face, "raised--card"), Ui.Box("pointer", "park__empty-pointer").Untouchable());
        }

        private void AddSamples()
        {
            for (int i = 0; i < SamplesAtOnce; i++) _park.AddSample();
        }
    }
}
