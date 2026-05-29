namespace GeoEngine;

public readonly record struct Point(double X, double Y, double Z)
{
    public override string ToString() => $"({X}, {Y}, {Z})";
}
