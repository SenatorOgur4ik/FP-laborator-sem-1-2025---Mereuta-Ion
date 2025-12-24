//program 10 test de primalitate
using System;
class Program
{
    static void Main()
    {
        Console.Write("n = ");
        int n = int.Parse(Console.ReadLine());

        bool Prim = true;
        
        if (n < 2)
            Prim = false;
        else
        {
            for (int i = 2; i * i <= n; i++)
            {
                if (n % i == 0)
                {
                    Prim = false;
                    break;
                }
            }
        }
        if (Prim)
            Console.WriteLine("n este prim");
        else
            Console.WriteLine("n nu e prim");
    }
}