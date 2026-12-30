using System;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>긴 글을 읽는 화면.</summary>
    public sealed class DocumentView : AppView
    {
        public DocumentView(string title, string text, Action onBack)
        {
            var page = new ScrollView().With("document").Holding(Ui.Text(text, "document__text"));
            page.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            this.With("page").Holding(Ui.Header(title, onBack), page);
        }
    }
}
