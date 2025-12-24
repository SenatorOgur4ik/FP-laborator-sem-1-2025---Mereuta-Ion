//program 12
using System;

class Program
{
    static void Main()
    {
        Console.Write("a = ");
        long a = long.Parse(Console.ReadLine());

        Console.Write("b = ");
        long b = long.Parse(Console.ReadLine());

        Console.Write("n = ");
        long n = long.Parse(Console.ReadLine());

        long c = 0;

        for (long i = a; i <= b; i++)
        {
             if (i % n == 0)
                 c++;
        }
        Console.WriteLine(c + " numere din intervalul [A,B] se divid cu " + n);

    }
}