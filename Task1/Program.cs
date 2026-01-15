using System;
using System.Collections.Generic;

namespace Task1;

class Program
{
    public static void Main(string[] args)
    {
        Shape[] arr =
        {
            new Circle(3),
            new Rectangle(4, 5),
            new Rectangle(12, 20),
            new Triangle(3, 4, 5),
            new Triangle(10.5, 12.15, 14.66)
        };
        Console.WriteLine("Інформація про фігури:");
        double maxArea = arr[0].CalculateArea();
        Shape shapeWithMaxArea = arr[0];
        foreach (var e in arr)
        {
            e.GetInfo();
            double area = e.CalculateArea();
            if (area > maxArea)
            {
                maxArea = area;
                shapeWithMaxArea = e;
            }
        }
        Console.WriteLine("\nФігура з найбільшою площею: ");
        shapeWithMaxArea.GetInfo();
    }
}