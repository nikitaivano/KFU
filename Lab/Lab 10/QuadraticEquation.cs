public class QuadraticEquation
{
    public double[] Solve(double a, double b, double c)
    {
        double d = b * b - 4 * a * c;

        if (d < 0)
        {
            return new double[0];
        }
        if (d == 0)
        {
            double x = -b / (2 * a);
            return new double[] { x };
        }

        double x1 = (-b - Math.Sqrt(d)) / (2 * a);
        double x2 = (-b + Math.Sqrt(d)) / (2 * a);
        return new double[] { x1, x2 };
    }
}