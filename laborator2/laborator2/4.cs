//program 4
using System;

class Program
{
    static void Main()
    {
        Console.Write("introdu numerele");
        string n = Console.ReadLine();
        Console.Write("introdu a");
        int a = int.Parse(Console.ReadLine());

        int nr = 0;
        int poz = -1;
        int index = 0;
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
                    if (nr == a && poz == -1) 
                    poz = index; 
                    index++; 
                    nr = 0; 
                    innr = false;
                }
            }

        }

        if (innr)
        {
            if (nr == a && poz == -1) 
            poz = index;
        }
        Console.WriteLine("pozitia " + poz);
        
    }
}