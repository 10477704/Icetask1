using System;

class Pool
{
    // Method to calculate perimeter
    public static double CalculatePerimeter(double length, double width)
    {
        return 2 * (length + width);
    }

    // Method to calculate area
    public static double CalculateArea(double length, double width)
    {
        return length * width;
    }

    static void Main(string[] args)
    {
        // All inputs done in Main method
        Console.Write("Which pool are you interested in? ");
        string poolName = Console.ReadLine();

        Console.Write("What is its Length? ");
        double length = Convert.ToDouble(Console.ReadLine());

        Console.Write("What is its Width? ");
        double width = Convert.ToDouble(Console.ReadLine());

        // Call methods
        double perimeter = CalculatePerimeter(length, width);
        double area = CalculateArea(length, width);

        // Output results
        Console.WriteLine("\nThe Perimeter of " + poolName + " is " + perimeter + " meters,");
        Console.WriteLine("and its Area is " + area + " square meters");

        Console.ReadLine();
    }
}