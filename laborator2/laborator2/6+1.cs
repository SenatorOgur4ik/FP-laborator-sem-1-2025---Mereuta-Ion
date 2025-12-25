//program 67
using System;

class Program
{
    static void Main()
    {
        Console.Write("introdu numerele");
        string n = Console.ReadLine();

        double nmax = 0, nmin = 0;
        double nr = 0;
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
                    if(nmin == 0 && nmax == 0) {nmax = nr; nmin = nr;}
                    if (nr < nmin) {nmin = nr;}
                    if (nr > nmax) {nmax = nr;}
                    nr = 0;
                    innr = false;
                }
            }

        }

        if (innr)
        {
            if(nmin == 0 && nmax == 0) {nmax = nr; nmin = nr;}
            if (nr < nmin) {nmin = nr;}
            if (nr > nmax) {nmax = nr;}
        }
        Console.WriteLine("cel mai mare nr = " + nmax + " cel mai mic nr = " + nmin);
        
    }
}