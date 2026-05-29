namespace GeoEngine;

/// <summary>
/// Геометрический движок: скалярное/векторное произведение, проверка точки в
/// выпуклом многограннике, расстояние между отрезками в 3D и осевой момент инерции.
/// </summary>
public static class GeoEngine
{
    private const double Eps = 1e-10;

    // Векторные операции 

    public static double DotProduct(Vector a, Vector b)
        => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

    public static Vector CrossProduct(Vector a, Vector b) => new(
        a.Y * b.Z - a.Z * b.Y,
        a.Z * b.X - a.X * b.Z,
        a.X * b.Y - a.Y * b.X);

    // Точка в выпуклом многограннике 

    /// <summary>
    /// Проверяет, что точка лежит внутри выпуклого многогранника (или на его границе)
    /// Многогранник задан коллекцией треугольных граней, нормали которых направлены наружу
    /// </summary>
    public static bool IsPointInsideConvexPolyhedron(Point point, IEnumerable<Face> faces)
    {
        ArgumentNullException.ThrowIfNull(faces);

        var any = false;
        foreach (var face in faces)
        {
            any = true;
            // Если точка лежит снаружи хотя бы одной грани, она вне многогранника
            // Снаружи = вектор из вершины грани в точку сонаправлен с внешней нормалью
            var toPoint = new Vector(face.A, point);
            if (DotProduct(toPoint, face.Normal) > Eps)
                return false;
        }
        if (!any)
            throw new ArgumentException("Список граней пуст", nameof(faces));
        return true;
    }

    //  Расстояние между двумя отрезками в 3D 

    /// <summary>
    /// Кратчайшее расстояние между двумя отрезками в трёхмерном пространстве
    /// Алгоритм: параметризация точки на отрезках как s1.A + t·d1 и s2.A + u·d2
    /// минимум |P1(t) - P2(u)|² по (t, u) ∈ [0,1]²
    /// </summary>
    public static double DistanceBetweenSegments(Segment s1, Segment s2)
    {
        var d1 = s1.Direction;
        var d2 = s2.Direction;
        var r = new Vector(s2.Start, s1.Start);

        var a = DotProduct(d1, d1);
        var e = DotProduct(d2, d2);
        var f = DotProduct(d2, r);

        double s, t;

        if (a <= Eps && e <= Eps)
            return new Vector(s1.Start, s2.Start).Length; // обе вырождены в точки

        if (a <= Eps)
        {
            // первый отрезок — точка
            s = 0;
            t = Math.Clamp(f / e, 0, 1);
        }
        else
        {
            var c = DotProduct(d1, r);
            if (e <= Eps)
            {
                // второй отрезок — точка
                t = 0;
                s = Math.Clamp(-c / a, 0, 1);
            }
            else
            {
                // общий случай
                var b = DotProduct(d1, d2);
                var denom = a * e - b * b;

                s = denom != 0 ? Math.Clamp((b * f - c * e) / denom, 0, 1) : 0;
                t = (b * s + f) / e;

                if (t < 0)
                {
                    t = 0;
                    s = Math.Clamp(-c / a, 0, 1);
                }
                else if (t > 1)
                {
                    t = 1;
                    s = Math.Clamp((b - c) / a, 0, 1);
                }
            }
        }

        var closest1 = new Point(s1.Start.X + d1.X * s, s1.Start.Y + d1.Y * s, s1.Start.Z + d1.Z * s);
        var closest2 = new Point(s2.Start.X + d2.X * t, s2.Start.Y + d2.Y * t, s2.Start.Z + d2.Z * t);
        return new Vector(closest1, closest2).Length;
    }

    // Осевой момент инерции 

    /// <summary>
    /// Осевой (геометрический) момент инерции системы материальных точек
    /// относительно произвольной прямой в пространстве:
    /// I = Σ mᵢ · rᵢ², где rᵢ — расстояние от i-й точки до оси
    /// </summary>
    public static double MomentOfInertia(IEnumerable<MassPoint> body, Axis axis)
    {
        ArgumentNullException.ThrowIfNull(body);
        axis.EnsureNonZero();

        var dirSquared = axis.Direction.LengthSquared;
        double total = 0;
        var empty = true;

        foreach (var mp in body)
        {
            empty = false;
            if (mp.Mass < 0)
                throw new ArgumentException("Масса материальной точки отрицательна", nameof(body));

            // Расстояние от точки до оси: |(P - O) × d| / |d|
            var fromAxis = new Vector(axis.Origin, mp.Position);
            var cross = CrossProduct(fromAxis, axis.Direction);
            var rSquared = cross.LengthSquared / dirSquared;
            total += mp.Mass * rSquared;
        }

        if (empty)
            throw new ArgumentException("Тело не содержит ни одной материальной точки", nameof(body));
        return total;
    }
}
