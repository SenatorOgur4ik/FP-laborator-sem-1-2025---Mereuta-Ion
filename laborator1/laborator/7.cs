//program 7 inversarea lui a si b
using System;
class Program
{
    static void Main()
    {
        Console.Write("a = ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("b = ");
        int b = int.Parse(Console.ReadLine());

        int c = a;
        a = b;
        b = c;

        Console.WriteLine("a = " + a + " b = " + b);
    }
}