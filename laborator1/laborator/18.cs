//program 18+
using System;

class Program
{
    static void Main()
    {
        Console.Write("n =  ");
        long n = long.Parse(Console.ReadLine()); 

        long a = n;
        long d = 2;
        bool first = true;
        Console.Write(a + " = ");

        while (n > 1)
        {
            int p = 0;

            while (n % d == 0)
            {
                n = n / d;
                p++;
            }
            if (p > 0)
            {
                if (!first)
                    Console.Write(" x ");
                
                Console.Write(d + "^" + p);
                first = false;

            }
            
            d++;
            
        }
         

        
    }
}