//program 9 divizorii lui n
using System;
class Program
{
    static void Main()
    {
        Console.Write("n = ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 1; i <= n; i++)
            if (n % i == 0)
                Console.Write(i + " ");
    }
}