using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>즉석 사진처럼 살짝 기울어진 흰 카드. 놓일 자리와 기울기는 화면의 uss가 정한다.</summary>
    public sealed class PhotoCard : VisualElement
    {
        public PhotoCard(byte[] picture, string caption, params string[] classes)
        {
            this.With("photo-card").With(classes);
            Add(new PictureView(picture, "photo-card__picture"));
            Add(Ui.Text(caption, "photo-card__caption"));
        }
    }
}
