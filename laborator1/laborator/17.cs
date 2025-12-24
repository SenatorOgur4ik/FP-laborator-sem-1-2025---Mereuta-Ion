//program 17
using System;

class Program
{
    static void Main()
    {
        Console.Write("a = ");
        long a = long.Parse(Console.ReadLine());
        Console.Write("b = ");
        long b = long.Parse(Console.ReadLine());

        long x = a;
        long y = b;

        while (b != 0)
        {
            long r = a % b;
            a = b;
            b = r;
        }
        long divizor = a;
        long multiplu = (x / divizor) * y;

        Console.WriteLine("cel mai mare divizor comun = " + divizor);
        Console.WriteLine("cel mai mic multiplu comun =" + multiplu);



    }
}