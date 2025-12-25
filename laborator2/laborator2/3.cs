//program trei
using System;

class Program
{
    static void Main()
    {
        Console.Write("introdu n ");
        int n = int.Parse(Console.ReadLine());

        long produs = 1;
        long suma = 0;

        for (int i = 1; i <= n; i++)
        {
            suma += i;
            produs *= i;
        }
        
        Console.WriteLine("suma = " + suma);
        Console.WriteLine("produsul = " + produs);
        
    }
}