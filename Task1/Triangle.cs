namespace Task1;

public class Triangle : Shape
{
    public double A { get; }
    public double B { get; }
    public double C { get; }

    public Triangle(double a, double b, double c)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(a);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(b);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(c);
        if (!CheckTriangleInequality(a, b, c))
            throw new ArgumentException("Triangle inequality does not hold.");
        this.A = a;
        this.B = b;
        this.C = c;
    }

    public Triangle(Triangle triangle)
    {
        this.A = triangle.A;
        this.B = triangle.B;
        this.C = triangle.C;
    }

    private bool CheckTriangleInequality(double a, double b, double c)
    {
        return a + b > c && a + c > b && b + c > a;
    }

    public override double CalculateArea()
    {
        double halfp = CalculatePerimeter() / 2.0;
        return Math.Sqrt(halfp * (halfp - A) * (halfp - B) * (halfp - C));
    }

    public override double CalculatePerimeter()
    {
        return A + B + C;
    }

    public override void GetInfo()
    {
        Console.WriteLine($"Трикутник зі сторонами: {A:F4} {B:F4} {C:F4}, периметром {CalculatePerimeter():F4}, площею {CalculateArea():F4}");
    }
}