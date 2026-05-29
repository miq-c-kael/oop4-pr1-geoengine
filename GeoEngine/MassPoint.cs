namespace GeoEngine;

/// <summary>Материальная точка: позиция в пространстве и масса</summary>
public readonly record struct MassPoint(Point Position, double Mass);
