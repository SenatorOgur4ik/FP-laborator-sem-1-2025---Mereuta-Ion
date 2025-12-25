//program ьуь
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

        bool aCrescut = false;
        bool aScazut = false;
        bool valid = true;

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
                        if (nr > nr2)
                        {
                            if (aScazut) valid = false;
                            aCrescut = true;
                        }
                        else if (nr < nr2)
                        {
                            aScazut = true;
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

            if (poz == 0)
            {
                nr2 = nr;
            }
            else
            {
                if (nr > nr2)
                {
                    if (aScazut) valid = false;
                    aCrescut = true;
                }
                else if (nr < nr2)
                {
                    aScazut = true;
                }
            }
        }

        if (valid) Console.WriteLine("posibil");
        else Console.WriteLine("нет");
    }
}
