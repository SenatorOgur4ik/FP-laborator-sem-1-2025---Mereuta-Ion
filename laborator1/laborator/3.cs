// program 3 , n / k
using System;

class Program
{
    static void Main()
    {
        Console.Write("introdu valoarea lui n ");
        int n = int.Parse(Console.ReadLine());

        Console.Write("introdu valoarea lui k ");
        int k = int.Parse(Console.ReadLine());

        if (k == 0)
            Console.WriteLine("n / 0 = 0");
        else if (n % k == 0)
            Console.WriteLine(" n se divide cu k");
        else 
            Console.WriteLine("n nu se divide cu k");
    }
}