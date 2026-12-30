using System;
using SquareCat.Core;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>사진을 서버와 Gemini로 보내도 되는지 처음 한 번 묻는다.</summary>
    public sealed class ConsentSheet : BottomSheet
    {
        public ConsentSheet(Action onAgree, Action onRefuse) : base(onRefuse) => Fill(
            Ui.Title(Texts.ConsentTitle, "sheet__title"),
            NewPoint("send", Texts.ConsentSend),
            NewPoint("face", Texts.ConsentDraw),
            NewPoint("phone", Texts.ConsentKeep),
            Ui.Text(Texts.ConsentOnce, "consent__once"),
            Ui.MainButton(Texts.ConsentAgree, onAgree, "beam"),
            Ui.QuietButton(Texts.ConsentRefuse, onRefuse));

        private static VisualElement NewPoint(string icon, string text) => Ui.Box("consent__point").Holding(
            Ui.Box("consent__spot").Holding(Ui.Icon(icon)), Ui.Text(text, "consent__text"));
    }
}
