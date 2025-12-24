//program 14
using System;

class Program
{
    static void Main()
    {
        Console.Write("a = ");
        long a = long.Parse(Console.ReadLine());

        long n = 0; //inversul
        long c = a;

        while (a > 0)
        {
            long b = a % 10;
            n = n * 10 + b;
            a = a / 10;
        }
        if (n == c)
            Console.WriteLine("este un palindrom");
        else 
            Console.WriteLine("nu este un palindrom");
    }
}