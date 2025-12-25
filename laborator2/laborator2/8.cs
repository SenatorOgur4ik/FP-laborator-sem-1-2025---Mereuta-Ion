//program 8
using System;

class Program
{
    static void Main()
    {
        Console.Write("n = ");
        int n = int.Parse(Console.ReadLine());

        long fibonaci = 0;

        if(n == 1){fibonaci = 0;}
        if(n == 2){fibonaci = 1;}

        long a = 0, b = 1;

        for (int i = 3; i <= n ; i++ )
        {
            fibonaci = a + b;
            a = b;
            b = fibonaci;
        }
        Console.WriteLine("Fibonacci = " + fibonaci);

        
    }
}