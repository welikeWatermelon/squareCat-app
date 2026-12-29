namespace SquareCat.Core
{
    /// <summary>재질이 다른 것끼리 나눈다. 같은 재질은 메시 하나로 합쳐 한 번에 그린다.</summary>
    public enum SurfaceKind
    {
        Matte,

        /// <summary>반짝이는 물.</summary>
        Water,

        /// <summary>밤에 빛나는 창.</summary>
        Window,
    }
}
