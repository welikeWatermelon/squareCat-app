namespace SquareCat
{
    /// <summary>화면 하나. 한 번에 하나만 보인다.</summary>
    public abstract class AppView : Layer
    {
        /// <summary>뒤에 공원이 비쳐 보이는 화면이면 true. 아니면 공원을 멈춰 둔다.</summary>
        public virtual bool ShowsPark => false;

        public override void Fit(ScreenFit fit)
        {
            style.paddingTop = fit.Top;
            style.paddingBottom = fit.Bottom + 4f;
        }
    }
}
