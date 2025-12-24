//program 11 inversam numere
using System;

class Program
{
    static void Main()
    {
        Console.Write("n =  ");
        long n = long.Parse(Console.ReadLine());

        long a = 0; //inversul

        while (n > 0)
        {
            long b = n % 10;
            a = a * 10 + b;
            n = n / 10;
        }
        Console.WriteLine("inversul lui n este " + a);
        
    }
}