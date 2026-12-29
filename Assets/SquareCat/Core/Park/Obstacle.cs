namespace SquareCat.Core
{
    public readonly struct Obstacle
    {
        public readonly float X, Z, Radius;
        public Obstacle(float x, float z, float radius) { X = x; Z = z; Radius = radius; }
    }
}
