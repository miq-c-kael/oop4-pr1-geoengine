namespace GeoEngine;

/// <summary>Отрезок в трёхмерном пространстве, заданный двумя концевыми точками</summary>
public readonly record struct Segment(Point Start, Point End)
{
    public Vector Direction => new(Start, End);
}
