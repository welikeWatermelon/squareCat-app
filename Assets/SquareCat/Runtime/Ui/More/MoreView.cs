using System;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>사진을 어떻게 다루는지와 앱 정보.</summary>
    public sealed class MoreView : AppView
    {
        /// <param name="onPrivacy">개인정보 처리방침이 아직 없으면 null.</param>
        public MoreView(Action onBack, Action onSending, Action onAi, Action onPrivacy, Action onLicenses) =>
            this.With("page").Holding(
                Ui.Header(Texts.MoreTitle, onBack),
                Ui.Box("menu").Holding(
                    NewRow(Texts.MoreSending, onSending),
                    NewRow(Texts.MoreAi, onAi),
                    onPrivacy != null
                        ? NewRow(Texts.MorePrivacy, onPrivacy)
                        : NewFact(Texts.MorePrivacy, Texts.NotReady),
                    NewRow(Texts.MoreLicenses, onLicenses),
                    NewFact(Texts.MoreVersion, Application.version).With("menu__row--last")),
                Ui.Text(Texts.MoreNote, "more__note"));

        private static VisualElement NewRow(string name, Action onClick) =>
            Ui.Press(onClick, "menu__row").Holding(Ui.Text(name, "menu__name"), Ui.Icon("chev"));

        private static VisualElement NewFact(string name, string value) =>
            Ui.Box("menu__row").Holding(Ui.Text(name, "menu__name"), Ui.Text(value, "menu__value"));
    }
}
