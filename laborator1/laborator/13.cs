//program 13
using System;

class Program
{
    static void Main()
    {
        Console.Write("a = ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("b = ");
        int b = int.Parse(Console.ReadLine());

        int c = 0; //ani bisecti

        for (int i = a; i <= b; i++)
        {
             if ((i % 4 == 0 && i % 100 != 0) || i % 400 == 0)
                 c++;
        }
        Console.WriteLine("intre anii " + a + "-" + b + " sint " + c + " ani bisecti");
    }
}