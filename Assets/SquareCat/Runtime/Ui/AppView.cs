using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>화면 하나. AppController가 한 번에 하나만 보여 준다.</summary>
    public abstract class AppView : VisualElement
    {
        protected AppView() => this.With("view");

        /// <summary>화면에서 내려갔으면 true. 기다리던 일이 늦게 끝났을 때 확인한다.</summary>
        protected bool IsClosed { get; private set; }

        public virtual void Tick() { }

        public void Close()
        {
            IsClosed = true;
            OnClose();
            RemoveFromHierarchy();
        }

        protected virtual void OnClose() { }
    }
}
