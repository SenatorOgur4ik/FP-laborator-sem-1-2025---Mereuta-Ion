//program окак
using System;

class Program
{
    static void Main()
    {
        string n = Console.ReadLine();

        int nr = 0;
        int nr2 = 0;
        bool innr = false;
        bool neg = false;
        int poz = 0;

        int sens = 0;
        int schimbari = 0;

        for (int i = 0; i < n.Length; i++)
        {
            char c = n[i];

            if (c == '-') neg = true;
            else if (c >= '0' && c <= '9')
            {
                nr = nr * 10 + (c - '0');
                innr = true;
            }
            else
            {
                if (innr)
                {
                    if (neg) nr = -nr;

                    if (poz == 0)
                    {
                        nr2 = nr;
                    }
                    else
                    {
                        int s = 0;
                        if (nr > nr2) s = 1;
                        else if (nr < nr2) s = -1;

                        if (s != 0)
                        {
                            if (sens == 0) sens = s;
                            else if (s != sens)
                            {
                                schimbari++;
                                sens = s;
                            }
                        }

                        nr2 = nr;
                    }

                    poz++;
                    nr = 0;
                    innr = false;
                    neg = false;
                }
            }
        }

        if (innr)
        {
            if (neg) nr = -nr;

            if (poz > 0)
            {
                int s = 0;
                if (nr > nr2) s = 1;
                else if (nr < nr2) s = -1;

                if (s != 0)
                {
                    if (sens == 0) sens = s;
                    else if (s != sens)
                    {
                        schimbari++;
                        sens = s;
                    }
                }
            }
        }

        if (schimbari <= 2) Console.WriteLine("aprob");
        else Console.WriteLine("negativ");
    }
}
