namespace GeoEngine;

/// <summary>
/// Ось в пространстве, заданная точкой на ней и направляющим вектором
/// Направляющий вектор не обязан быть единичным
/// </summary>
public readonly record struct Axis(Point Origin, Vector Direction)
{
    public Axis EnsureNonZero()
    {
        if (Direction.LengthSquared < 1e-24)
            throw new ArgumentException("Направляющий вектор оси нулевой длины");
        return this;
    }
}
