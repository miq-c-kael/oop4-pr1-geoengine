namespace GeoEngine.Tests;

[TestFixture]
public class PolyhedronTests
{
    /// <summary>Единичный куб [0,1]³ как 12 треугольных граней с нормалями наружу</summary>
    private static readonly Face[] UnitCube =
    {
        // z = 0, нормаль (0,0,-1)
        new(new(0,0,0), new(0,1,0), new(1,0,0)),
        new(new(0,1,0), new(1,1,0), new(1,0,0)),
        // z = 1, нормаль (0,0,+1)
        new(new(0,0,1), new(1,0,1), new(0,1,1)),
        new(new(1,0,1), new(1,1,1), new(0,1,1)),
        // x = 0, нормаль (-1,0,0)
        new(new(0,0,0), new(0,0,1), new(0,1,0)),
        new(new(0,0,1), new(0,1,1), new(0,1,0)),
        // x = 1, нормаль (+1,0,0)
        new(new(1,0,0), new(1,1,0), new(1,0,1)),
        new(new(1,1,0), new(1,1,1), new(1,0,1)),
        // y = 0, нормаль (0,-1,0)
        new(new(0,0,0), new(1,0,0), new(0,0,1)),
        new(new(1,0,0), new(1,0,1), new(0,0,1)),
        // y = 1, нормаль (0,+1,0)
        new(new(0,1,0), new(0,1,1), new(1,1,0)),
        new(new(0,1,1), new(1,1,1), new(1,1,0)),
    };

    [Test]
    public void PointInsideCube_ReturnsTrue()
    {
        Assert.That(GeoEngine.IsPointInsideConvexPolyhedron(new Point(0.5, 0.5, 0.5), UnitCube), Is.True);
    }

    [Test]
    public void PointOutsideCube_ReturnsFalse()
    {
        Assert.That(GeoEngine.IsPointInsideConvexPolyhedron(new Point(2, 0.5, 0.5), UnitCube), Is.False);
    }

    [Test]
    public void PointOnFace_TreatedAsInside()
    {
        Assert.That(GeoEngine.IsPointInsideConvexPolyhedron(new Point(0.5, 0.5, 0), UnitCube), Is.True);
    }

    [Test]
    public void PointAtVertex_TreatedAsInside()
    {
        Assert.That(GeoEngine.IsPointInsideConvexPolyhedron(new Point(0, 0, 0), UnitCube), Is.True);
    }

    [Test]
    public void PointSlightlyOutsideFace_ReturnsFalse()
    {
        Assert.That(GeoEngine.IsPointInsideConvexPolyhedron(new Point(0.5, 0.5, -0.001), UnitCube), Is.False);
    }

    [Test]
    public void EmptyFaceList_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => GeoEngine.IsPointInsideConvexPolyhedron(new Point(0, 0, 0), Array.Empty<Face>()));
    }
}
