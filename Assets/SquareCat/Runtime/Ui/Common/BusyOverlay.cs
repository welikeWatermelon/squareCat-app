namespace SquareCat
{
    /// <summary>잠깐 걸리는 일을 하는 동안 다른 것을 누르지 못하게 덮는다.</summary>
    public sealed class BusyOverlay : Overlay
    {
        public BusyOverlay(string text) =>
            this.With("overlay--center").Holding(Ui.Raised(Ui.Title(text, "toast__text"), "toast"));
    }
}
