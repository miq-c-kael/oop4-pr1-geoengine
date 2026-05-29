namespace GeoEngine.Tests;

[TestFixture]
public class VectorProductTests
{
    [Test]
    public void DotProduct_OrthogonalVectors_ReturnsZero()
    {
        var result = GeoEngine.DotProduct(new Vector(1, 0, 0), new Vector(0, 1, 0));
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void DotProduct_ParallelVectors_EqualsProductOfLengths()
    {
        var result = GeoEngine.DotProduct(new Vector(3, 0, 0), new Vector(2, 0, 0));
        Assert.That(result, Is.EqualTo(6));
    }

    [Test]
    public void DotProduct_AntiParallelVectors_NegativeProductOfLengths()
    {
        var result = GeoEngine.DotProduct(new Vector(1, 2, 3), new Vector(-1, -2, -3));
        Assert.That(result, Is.EqualTo(-14));
    }

    [Test]
    public void DotProduct_GeneralCase()
    {
        var result = GeoEngine.DotProduct(new Vector(1, 2, 3), new Vector(4, -5, 6));
        Assert.That(result, Is.EqualTo(1 * 4 + 2 * -5 + 3 * 6));
    }

    [Test]
    public void CrossProduct_StandardBasis_FollowsRightHandRule()
    {
        var result = GeoEngine.CrossProduct(new Vector(1, 0, 0), new Vector(0, 1, 0));
        Assert.That(result, Is.EqualTo(new Vector(0, 0, 1)));
    }

    [Test]
    public void CrossProduct_CollinearVectors_ReturnsZeroVector()
    {
        var result = GeoEngine.CrossProduct(new Vector(2, 4, 6), new Vector(1, 2, 3));
        Assert.That(result, Is.EqualTo(new Vector(0, 0, 0)));
    }

    [Test]
    public void CrossProduct_IsAntiCommutative()
    {
        var a = new Vector(1, 2, 3);
        var b = new Vector(4, 5, 6);
        var ab = GeoEngine.CrossProduct(a, b);
        var ba = GeoEngine.CrossProduct(b, a);
        Assert.That(ab, Is.EqualTo(new Vector(-ba.X, -ba.Y, -ba.Z)));
    }

    [Test]
    public void CrossProduct_IsOrthogonalToBothOperands()
    {
        var a = new Vector(3, -2, 5);
        var b = new Vector(1, 7, -4);
        var c = GeoEngine.CrossProduct(a, b);
        Assert.That(GeoEngine.DotProduct(c, a), Is.EqualTo(0).Within(1e-9));
        Assert.That(GeoEngine.DotProduct(c, b), Is.EqualTo(0).Within(1e-9));
    }
}
