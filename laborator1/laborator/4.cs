using System;

class Program
{
    static void Main()
    {
        Console.Write("Introdu anul: ");
        int y = int.Parse(Console.ReadLine() ?? "0");

        if ((y % 4 == 0 && y % 100 != 0) || y % 400 == 0)
            Console.WriteLine("Anul este bisect");
        else 
            Console.WriteLine("Anul nu e bisect");
    }
}