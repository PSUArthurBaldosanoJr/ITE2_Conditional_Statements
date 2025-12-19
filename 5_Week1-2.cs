using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Choose an option:");
        Console.WriteLine("A - Compute Area");
        Console.WriteLine("P - Compute Perimeter");
        Console.WriteLine("X - Exit");
        Console.Write("Enter choice: ");

        char choice = char.ToUpper(Console.ReadLine()[0]);

        if (choice == 'X')
        {
            Console.WriteLine("Application exited.");
            return;
        }

        Console.Write("Enter radius: ");
        double radius = double.Parse(Console.ReadLine());

        if (choice == 'A')
        {
            double area = Math.PI * radius * radius;
            Console.WriteLine("Area: " + area);
        }
        else if (choice == 'P')
        {
            double perimeter = 2 * Math.PI * radius;
            Console.WriteLine("Perimeter: " + perimeter);
        }
        else
        {
            Console.WriteLine("Invalid choice.");
        }
    }
}
