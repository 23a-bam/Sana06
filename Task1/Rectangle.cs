namespace Task1;

public class Rectangle : Shape
{
    public double Length { get; }
    public double Width { get; }
    
    public Rectangle(double length, double width) {
        if (length <= 0)
            throw new ArgumentOutOfRangeException(nameof(length));
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width));
        this.Length = length;
        this.Width = width;
    }

    public Rectangle(Rectangle rectangle)
    {
        this.Length = rectangle.Length;
        this.Width = rectangle.Width;
    }

    public override double CalculateArea()
    {
        return Length * Width;
    }

    public override double CalculatePerimeter()
    {
        return 2 * (Length + Width);
    }

    public override void GetInfo()
    {
        Console.WriteLine($"Прямокутник з довжиною {Length:F4}, шириною {Width:F4}, периметром {CalculatePerimeter():F4}, площею  {CalculateArea():F4}");
    }
}