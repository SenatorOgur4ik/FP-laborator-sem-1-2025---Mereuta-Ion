using System;

class Program
{
    static void Main()
    {
        Console.Write("introdu numerele in ordine crescatoare sau descrescatoare: ");
        string n = Console.ReadLine();

        int nr = 0;
        int nr2 = 0;
        int dif = 0;
        bool innr = false;
        int poz = 0;
        bool cresc = false;
        bool descr = false;
        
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
                    if (poz == 0)
                    {
                        nr2 = nr;
                    }
                    else if (poz == 1)
                    {
                        dif = nr - nr2; 
                        if (dif > 0) cresc = true;
                        if (dif < 0) descr = true;
                        nr2 = nr;
                    }
                    else
                    {
                        if (nr - nr2 != dif) return;

                        if (nr > nr2) cresc = true;
                        if (nr < nr2) descr = true;

                        nr2 = nr;
                    }

                    poz++;
                    nr = 0;
                    innr = false;
                }
            }
        }

        if (innr)
        {
            if (poz == 0)
            {
                nr2 = nr;
            }
            else if (poz == 1)
            {
                dif = nr - nr2;
                if (dif > 0) cresc = true;
                if (dif < 0) descr = true;
            }
            else
            {
                if (nr - nr2 != dif) return;

                if (nr > nr2) cresc = true;
                if (nr < nr2) descr = true;
            }
        }

        if (cresc) Console.WriteLine("sirul e monoton crescator");
        else if (descr) Console.WriteLine("sirul e monoton descrescator");
        else Console.WriteLine("sirul nu este monoton crescatoare sau descrescatoare");
    }
}
