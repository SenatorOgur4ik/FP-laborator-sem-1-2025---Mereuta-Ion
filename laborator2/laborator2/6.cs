//program six
using System;

class Program
{
    static void Main()
    {
        Console.Write("introdu numerele");
        string n = Console.ReadLine();

        int nr = 0;
        int nr2 = 0;
        int poz = 0;
        bool cresc = true;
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
                    if (poz == 0) {poz++; nr2 = nr; nr = 0;} 
                    else
                    {
                        if (nr < nr2)
                        {
                            cresc = false;
                        break;
                        }
                        nr2 = nr;
                    }
                    nr = 0;
                    innr = false;
                }
            }

        }
        if (innr)
        {
            if (poz == 0) { nr2 = nr; } 
            else 
            { 
                if (nr < nr2) { cresc = false; } 
            }
        }

        if (cresc) Console.WriteLine("sirule este in ordine crescatoare");
        else Console.WriteLine("sirul nu este in ordine crescatoare");
    }
}