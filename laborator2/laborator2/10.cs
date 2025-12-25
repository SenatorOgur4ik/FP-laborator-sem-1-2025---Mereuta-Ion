using System;

class Program
{
    static void Main()
    {
        Console.Write("introdu numerele ");
        string n = Console.ReadLine();

        int nr = 0;
        int nr2 = 0;
        int dif = 0;
        bool innr = false;
        int poz = 0;
        int strike = 1;
        int maxstrike = 1;
        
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
                        strike = 2;
                        nr2 = nr;
                    }
                    else
                    {
                        if (nr - nr2 == dif)
                        {
                            strike++;
                        }
                        else
                        {
                            if (strike > maxstrike) maxstrike = strike;
                            strike = 2;
                            dif = nr - nr2;
                        }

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
                strike = 2;
            }
            else
            {
                if (nr - nr2 == dif)
                {
                    strike++;
                }
                else
                {
                    if (strike > maxstrike) maxstrike = strike;
                    strike = 2;
                    dif = nr - nr2;
                }
            }
        }

        if (strike > maxstrike) maxstrike = strike;

        Console.WriteLine("maximul de numere consecutive cu aceeasi diferenta este: " + maxstrike);
    }
}
