using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>화면을 어둡게 덮고 그 위에 뜨는 창.</summary>
    public abstract class Overlay : Layer
    {
        protected Overlay() => this.With("overlay");

        /// <summary>창 바깥을 누르면 불린다. 꼭 골라야 하는 창이면 아무 일도 하지 않는다.</summary>
        protected virtual void OnTapOutside() { }

        /// <summary>폰의 뒤로 가기를 눌렀다. 창 바깥을 누른 것과 같다.</summary>
        public void GoBack() => OnTapOutside();

        protected void ListenOutside() => RegisterCallback<PointerDownEvent>(pressed =>
        {
            if (pressed.target == this) OnTapOutside();
        });
    }
}
