using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>AppRouter가 띄우고 내리는 것. 화면(AppView)과 그 위에 덮는 창(Overlay)이 있다.</summary>
    public abstract class Layer : VisualElement
    {
        protected Layer() => this.With("layer");

        /// <summary>내려갔으면 true. 기다리던 일이 늦게 끝났을 때 확인한다.</summary>
        public bool IsClosed { get; private set; }

        /// <summary>매 프레임 불린다.</summary>
        public virtual void Tick() { }

        /// <summary>처음 뜰 때와 화면 크기나 글자판이 바뀔 때 불린다.</summary>
        public virtual void Fit(ScreenFit fit) { }

        public void Close()
        {
            if (IsClosed) return;
            IsClosed = true;
            OnClose();
            RemoveFromHierarchy();
        }

        protected virtual void OnClose() { }
    }
}
