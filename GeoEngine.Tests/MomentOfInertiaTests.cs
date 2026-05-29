namespace GeoEngine.Tests;

[TestFixture]
public class MomentOfInertiaTests
{
    private const double Tol = 1e-9;

    [Test]
    public void SinglePointOnAxis_MomentIsZero()
    {
        var body = new[] { new MassPoint(new Point(0, 0, 5), 10) };
        var axis = new Axis(new Point(0, 0, 0), new Vector(0, 0, 1));
        Assert.That(GeoEngine.MomentOfInertia(body, axis), Is.EqualTo(0).Within(Tol));
    }

    [Test]
    public void SinglePointAtUnitDistance_MomentEqualsMass()
    {
        var body = new[] { new MassPoint(new Point(1, 0, 7), 3) };
        var axis = new Axis(new Point(0, 0, 0), new Vector(0, 0, 1));
        Assert.That(GeoEngine.MomentOfInertia(body, axis), Is.EqualTo(3).Within(Tol));
    }

    [Test]
    public void TwoPointsAtSameRadius_SumsContributions()
    {
        // Две точки массой 2 на расстоянии 3 от оси Z: I = 2·3² + 2·3² = 36
        var body = new[]
        {
            new MassPoint(new Point(3, 0, 0), 2),
            new MassPoint(new Point(0, 3, 0), 2),
        };
        var axis = new Axis(new Point(0, 0, 0), new Vector(0, 0, 1));
        Assert.That(GeoEngine.MomentOfInertia(body, axis), Is.EqualTo(36).Within(Tol));
    }

    [Test]
    public void NonUnitDirectionVector_GivesSameResult()
    {
        // Длина направляющего вектора не должна влиять на результат
        var body = new[] { new MassPoint(new Point(4, 0, 0), 1.5) };
        var i1 = GeoEngine.MomentOfInertia(body, new Axis(new Point(0, 0, 0), new Vector(0, 0, 1)));
        var i2 = GeoEngine.MomentOfInertia(body, new Axis(new Point(0, 0, 0), new Vector(0, 0, 7)));
        Assert.That(i2, Is.EqualTo(i1).Within(Tol));
    }

    [Test]
    public void EmptyBody_Throws()
    {
        var axis = new Axis(new Point(0, 0, 0), new Vector(1, 0, 0));
        Assert.Throws<ArgumentException>(() => GeoEngine.MomentOfInertia(Array.Empty<MassPoint>(), axis));
    }

    [Test]
    public void ZeroAxisDirection_Throws()
    {
        var body = new[] { new MassPoint(new Point(1, 0, 0), 1) };
        var axis = new Axis(new Point(0, 0, 0), new Vector(0, 0, 0));
        Assert.Throws<ArgumentException>(() => GeoEngine.MomentOfInertia(body, axis));
    }

    [Test]
    public void NegativeMass_Throws()
    {
        var body = new[] { new MassPoint(new Point(1, 0, 0), -1) };
        var axis = new Axis(new Point(0, 0, 0), new Vector(0, 0, 1));
        Assert.Throws<ArgumentException>(() => GeoEngine.MomentOfInertia(body, axis));
    }
}
