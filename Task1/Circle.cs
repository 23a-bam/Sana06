namespace Task1;

public class Circle : Shape
{
    public double Radius { get; }
    public Circle(double radius)
    {
        if (radius <= 0)
            throw new ArgumentOutOfRangeException(nameof(radius));
        this.Radius = radius;
    }

    public Circle(Circle circle)
    {
        this.Radius = circle.Radius;
    }

    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }

    public override double CalculatePerimeter()
    {
        return 2 * Math.PI * Radius;
    }

    public override void GetInfo()
    {
        Console.WriteLine($"Коло з радіусом {Radius:F4}, периметром {CalculatePerimeter():F4}, площею  {CalculateArea():F4}");
    }
}