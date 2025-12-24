// program 5 
using System;

class Program
{
    static void Main()
    {
        Console.Write("introdu numarul ");
        int n = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("introde pozitia cifrei ");
        int k = int.Parse(Console.ReadLine() ?? "0");

        for (int  i=1; i<k; i++)
            n = n / 10;
        int cifra = n % 10;
        Console.Write("cifra de pe pozitia k este " + cifra);
    }
}