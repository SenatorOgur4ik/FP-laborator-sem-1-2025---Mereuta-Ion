using System;

class Program
{
    static void Main()
    {
        Console.Write("introdu numerele ");
        string n = Console.ReadLine();

        int nr = 0;
        bool ingrup = false;
        int grupe = 0;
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
                    if ( nr != 0)
                    {
                        suma += 1.0 / nr;
                    }
                    nr = 0;
                    innr = false;
                }
            }
        }
        if (innr)
        {
            if ( nr != 0)
                {
                    suma += 1.0 / nr;
                }
        }

        Console.WriteLine("suma = " + suma);
    }
}
