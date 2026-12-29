using System;
using SquareCat.Core;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>아래 막대: 공원, 데려오기, 길냥이.</summary>
    public sealed class TabBar : VisualElement
    {
        public enum Tab { Park, Album }

        public TabBar(Tab current, Action onPark, Action onBring, Action onAlbum)
        {
            this.With("raised", "tab-bar").Holding(Ui.Box("tab-bar__face").Holding(
                NewTab("tree", Texts.TabPark, current == Tab.Park, onPark),
                Ui.MainButton(Texts.TabBring, onBring, "catplus").With("tab-bar__bring"),
                NewTab("cat", Texts.TabAlbum, current == Tab.Album, onAlbum)));
        }

        public void Fit(ScreenFit fit) => style.bottom = fit.Bottom - 5f; // 그림자 두께만큼 내린다.

        private static Button NewTab(string icon, string name, bool isCurrent, Action onClick)
        {
            var tab = Ui.Press(isCurrent ? () => { } : onClick, "tab").Holding(
                Ui.Box("tab__spot").Holding(Ui.Icon(icon)),
                Ui.Text(name, "tab__name"));
            tab.EnableInClassList("tab--current", isCurrent);
            return tab;
        }
    }
}
