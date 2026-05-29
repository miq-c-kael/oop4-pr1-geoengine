namespace GeoEngine;

/// <summary>
/// Треугольная грань выпуклого многогранника, заданная тремя точками
/// Порядок вершин определяет направление нормали по правилу правой руки
/// </summary>
public readonly record struct Face(Point A, Point B, Point C)
{
    /// <summary> Нормаль к грани (не нормированная), направление — наружу </summary>
    public Vector Normal => GeoEngine.CrossProduct(new Vector(A, B), new Vector(A, C));
}
