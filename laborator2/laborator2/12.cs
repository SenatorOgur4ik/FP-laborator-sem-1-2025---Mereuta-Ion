using System;

class Program
{
    static void Main()
    {
        string n = Console.ReadLine();

        int nr = 0;
        int nr2 = 0;
        int dif = 0;
        bool innr = false;
        bool neg = false;
        int lung = 0;
        int grupuri = 0;
        bool inGrup = false;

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

                    if (nr == 0)
                    {
                        if (inGrup && lung >= 3) grupuri++;
                        inGrup = false;
                        lung = 0;
                    }
                    else
                    {
                        if (!inGrup)
                        {
                            inGrup = true;
                            lung = 1;
                        }
                        else
                        {
                            if (lung == 1)
                            {
                                dif = nr - nr2;
                                lung = 2;
                            }
                            else
                            {
                                if (nr - nr2 == dif) lung++;
                                else
                                {
                                    if (lung >= 3) grupuri++;
                                    lung = 2;
                                    dif = nr - nr2;
                                }
                            }
                        }
                    }

                    nr2 = nr;
                    nr = 0;
                    innr = false;
                    neg = false;
                }
            }
        }

        if (innr)
        {
            if (neg) nr = -nr;

            if (nr == 0)
            {
                if (inGrup && lung >= 3) grupuri++;
            }
            else
            {
                if (!inGrup)
                {
                    lung = 1;
                }
                else
                {
                    if (lung == 1)
                    {
                        dif = nr - nr2;
                        lung = 2;
                    }
                    else
                    {
                        if (nr - nr2 == dif) lung++;
                        else
                        {
                            if (lung >= 3) grupuri++;
                            lung = 2;
                            dif = nr - nr2;
                        }
                    }
                }

                if (lung >= 3) grupuri++;
            }
        }

        Console.WriteLine(grupuri);
    }
}
