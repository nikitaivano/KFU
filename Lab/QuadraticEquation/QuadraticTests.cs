using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class QuadraticTests
{
    //x2 - 3x + 2 = 0
    [TestMethod]
    public void Solve_twoRoots()
    {
        QuadraticEquation eq = new QuadraticEquation();
        var roots = eq.Solve(1, -3, 2);
        Assert.AreEqual(2, roots.Length);
        Assert.AreEqual(1.0, roots[0]);
        Assert.AreEqual(2.0, roots[1]);
    }

    //x2 - 2x + 1 = 0
    [TestMethod]
    public void Solve_oneRoot()
    {
        QuadraticEquation eq = new QuadraticEquation();
        var roots = eq.Solve(1, -2, 1);
        Assert.AreEqual(1, roots.Length);
        Assert.AreEqual(1.0, roots[0]);
    }

    //x2 + 1 = 0
    [TestMethod]
    public void Solve_noRoots()
    {
        QuadraticEquation eq = new QuadraticEquation();
        var roots = eq.Solve(1, 0, 1);
        Assert.AreEqual(0, roots.Length);
    }
}