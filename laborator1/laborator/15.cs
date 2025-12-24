//program ............15
using System;

class Program
{
    static void Main()
    {
        Console.Write("a =  ");
        long a = long.Parse(Console.ReadLine()); 
        Console.Write("b =  ");
        long b = long.Parse(Console.ReadLine()); 
        Console.Write("c =  ");
        long c = long.Parse(Console.ReadLine()); 

        long a1 , b1 , c1;

        if (a <= b && a <= c)
        {
            a1 = a;
            if (b <= c)
            {b1 = b; c1 = c;}
            else
            {b1 = c; c1 = b;}
        }
        else if (b <= a && b <= c)
        {
            a1 = b;
            if (a <= c)
            {b1 = a; c1 = c;}
            else
            {b1 = c; c1 = a;}
        }
        else
        {
            a1 = c;
            if (a <= b)
            {b1 = a; c1 = b;}
            else
            {b1 = b; c1 = a;}
        }
        Console.WriteLine($"{a1} {b1} {c1}");
    }
}