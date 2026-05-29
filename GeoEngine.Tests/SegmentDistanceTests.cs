namespace GeoEngine.Tests;

[TestFixture]
public class SegmentDistanceTests
{
    private const double Tol = 1e-9;

    [Test]
    public void IntersectingSegments_DistanceIsZero()
    {
        var s1 = new Segment(new(-1, 0, 0), new(1, 0, 0));
        var s2 = new Segment(new(0, -1, 0), new(0, 1, 0));
        Assert.That(GeoEngine.DistanceBetweenSegments(s1, s2), Is.EqualTo(0).Within(Tol));
    }

    [Test]
    public void ParallelSegments_DistanceIsPerpendicularOffset()
    {
        var s1 = new Segment(new(0, 0, 0), new(1, 0, 0));
        var s2 = new Segment(new(0, 5, 0), new(1, 5, 0));
        Assert.That(GeoEngine.DistanceBetweenSegments(s1, s2), Is.EqualTo(5).Within(Tol));
    }

    [Test]
    public void SkewSegments_ComputesClosestApproach()
    {
        // x-ось от 0 до 1 на z=0; y-ось от 0 до 1 на z=2 — кратчайший зазор = 2
        var s1 = new Segment(new(0, 0, 0), new(1, 0, 0));
        var s2 = new Segment(new(0, 0, 2), new(0, 1, 2));
        Assert.That(GeoEngine.DistanceBetweenSegments(s1, s2), Is.EqualTo(2).Within(Tol));
    }

    [Test]
    public void NonOverlappingCollinearSegments_DistanceIsGap()
    {
        var s1 = new Segment(new(0, 0, 0), new(1, 0, 0));
        var s2 = new Segment(new(3, 0, 0), new(5, 0, 0));
        Assert.That(GeoEngine.DistanceBetweenSegments(s1, s2), Is.EqualTo(2).Within(Tol));
    }

    [Test]
    public void DegenerateSegments_BothPoints_ReturnsEuclideanDistance()
    {
        var s1 = new Segment(new(1, 2, 3), new(1, 2, 3));
        var s2 = new Segment(new(4, 6, 3), new(4, 6, 3));
        Assert.That(GeoEngine.DistanceBetweenSegments(s1, s2), Is.EqualTo(5).Within(Tol));
    }

    [Test]
    public void PointToSegment_PerpendicularFootInside()
    {
        var s1 = new Segment(new(0.5, 1, 0), new(0.5, 1, 0));
        var s2 = new Segment(new(0, 0, 0), new(1, 0, 0));
        Assert.That(GeoEngine.DistanceBetweenSegments(s1, s2), Is.EqualTo(1).Within(Tol));
    }
}
