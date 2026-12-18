using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class CalculatorTests
{
    // плюс
    [TestMethod]
    public void Add_2and3_returned5()
    {
        Calculator calc = new Calculator();
        var result = calc.Add(2, 3);
        Assert.AreEqual(5, result);
    }

    [TestMethod]
    public void Add_resultIsInt()
    {
        Calculator calc = new Calculator();
        var result = calc.Add(1, 1);
        Assert.IsInstanceOfType(result, typeof(int));
    }

    // минус
    [TestMethod]
    public void Sub_5and3_returned2()
    {
        Calculator calc = new Calculator();
        var result = calc.Sub(5, 3);
        Assert.AreEqual(2, result);
    }

    [TestMethod]
    public void Sub_3and5_resultNegative()
    {
        Calculator calc = new Calculator();
        var result = calc.Sub(3, 5);
        Assert.IsTrue(result < 0);
    }

    // умножение
    [TestMethod]
    public void Mul_2and4_returned8()
    {
        Calculator calc = new Calculator();
        var result = calc.Mul(2, 4);
        Assert.AreEqual(8, result);
    }

    [TestMethod]
    public void Mul_by0_resultZero()
    {
        Calculator calc = new Calculator();
        var result = calc.Mul(7, 0);
        Assert.IsTrue(result == 0);
    }

    // деление
    [TestMethod]
    public void Div_10and2_returned5()
    {
        Calculator calc = new Calculator();
        var result = calc.Div(10, 2);
        Assert.AreEqual(5.0, result);
    }

    [TestMethod]
    public void Div_resultIsDouble()
    {
        Calculator calc = new Calculator();
        var result = calc.Div(1, 4);
        Assert.IsInstanceOfType(result, typeof(double));
    }
}