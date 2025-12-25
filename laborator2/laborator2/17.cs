//program ce inseamna ...incuibare
using System;

class Program
{
    static void Main()
    {
        string n = Console.ReadLine();

        int nr = 0;
        bool innr = false;
        int nivel = 0;
        int maxnivel = 0;
        bool corecta = true;

        for (int i = 0; i < n.Length; i++)
        {
            char c = n[i];

            if (c >= '0' && c <= '1')
            {
                nr = c - '0';
                innr = true;
            }
            else
            {
                if (innr)
                {
                    if (nr == 0)
                    {
                        nivel++;
                        if (nivel > maxnivel) maxnivel = nivel;
                    }
                    else
                    {
                        nivel--;
                        if (nivel < 0) corecta = false;
                    }

                    innr = false;
                }
            }
        }

        if (innr)
        {
            if (nr == 0)
            {
                nivel++;
                if (nivel > maxnivel) maxnivel = nivel;
            }
            else
            {
                nivel--;
                if (nivel < 0) corecta = false;
            }
        }

        if (nivel != 0) corecta = false;

        if (corecta) Console.WriteLine("yes " + maxnivel);
        else Console.WriteLine("nu uh");
    }
}
