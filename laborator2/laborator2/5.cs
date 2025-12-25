//program chchchch
using System;

class Program
{
    static void Main()
    {
        Console.Write("introdu numerele");
        string n = Console.ReadLine();

        int poz = 0;
        int nr = 0;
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
                    if (nr == poz) 
                    index++;
                    poz++;
                    nr = 0;
                    innr = false;
                }
            }

        }

        if (innr)
        {
            if (nr == poz) 
            index++;
            poz++;
        }
        Console.WriteLine(index + " numere au valoarea = cu pozitia");
        
    }
}