//program ecuatie grad 1 x = -b / a
using System;

class Program
{
    static void Main()
    {
        Console.Write("Introdu valoarea lui a ");
        int.TryParse(Console.ReadLine(), out int a);

        Console.Write("Introdu valoarea lui b ");
        int.TryParse(Console.ReadLine(), out int b);

        int x = -b / a;
        Console.Write("solutia x = " + x);
    }
}