//program 19 okay
using System;

class Program
{
    static void Main()
    {
        Console.Write(" n = ");
        long n = long.Parse(Console.ReadLine());

        long a = -1, b = -1;

        while (n > 0)
        {
            long c = n % 10;
            if ( a == -1) a = c;
            else if ( c != a && b == -1) b = c;
            else if ( c != a && c != b)
            {
                Console.WriteLine(" negative ");
                return;
            }
            n = n / 10;
        } 
        Console.WriteLine("n e format din 2 cifre");
    }
}