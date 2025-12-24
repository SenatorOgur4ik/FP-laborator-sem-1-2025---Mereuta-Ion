//program ecuatie grad 2 ax^2 + bx + c = 0
using System;

class Program
{
    static void Main()
    {
        Console.Write("introdu valoarea lui a ");
        int a = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("introdu valoarea lui b ");
        int b = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("introdu valoarea lui c ");
        int c = int.Parse(Console.ReadLine() ?? "0");

        int delta = b * b - 4 * a * c;

        if (delta < 0)
            Console.WriteLine("no solution");
        else if (delta == 0)
            Console.WriteLine("singura solutie: -b / 2*a = " + (-b / (2 * a)));
        else
        {
            double x1 = (-b + Math.Sqrt(delta)) / (a * b);
            double x2 = (-b - Math.Sqrt(delta)) / (a * b);
            Console.Write("solutia x1 = " + x1 + " x2 = " + x2);
        }
    }
}