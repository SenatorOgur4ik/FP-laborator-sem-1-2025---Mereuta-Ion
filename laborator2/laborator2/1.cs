//program primul
using System;

class Program
{
    static void Main()
    {
        Console.Write("introdu numerele");
        string n = Console.ReadLine();

        int npare = 0;
        int nr = 0;
        bool innr = false;
        
        for (int i = 0; i < n.Length; i++)
        {
            char c = n[i];

            if (c >= '0' && c <= '9')
            {
                nr = nr * 10 + (c - '0');
                innr = true;
            }
            else
            {
                if (innr)
                {
                    if (nr % 2 == 0)
                    npare++;
                    nr = 0;
                    innr = false;
                }
            }

        }

        if (innr)
        {
            if (nr % 2 == 0)
            npare++;
        }
        Console.WriteLine("ai introdus " + npare + " numere pare");
        
    }
}