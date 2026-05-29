namespace GeoEngine;

public readonly record struct Vector(double X, double Y, double Z)
{
    public Vector(Point from, Point to) : this(to.X - from.X, to.Y - from.Y, to.Z - from.Z) { }

    public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);
    public double LengthSquared => X * X + Y * Y + Z * Z;

    public static Vector operator +(Vector a, Vector b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static Vector operator -(Vector a, Vector b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    public static Vector operator *(Vector v, double k) => new(v.X * k, v.Y * k, v.Z * k);
    public static Vector operator *(double k, Vector v) => v * k;

    public override string ToString() => $"[{X}, {Y}, {Z}]";
}
