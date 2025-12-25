//program doi
using System;
using System.Formats.Asn1;

class Program
{
    static void Main()
    {
        Console.Write("introdu numerele");
        string n = Console.ReadLine();

        int npoz = 0, nneg = 0, nzero = 0;
        int nr = 0;
        bool innr = false;
        bool ifneg = false;
        
        for (int i = 0; i < n.Length; i++)
        {
            char c = n[i];

            if (c == '-')
            {
                ifneg = true;
                innr = true;
            }

            else if (c >= '0' && c <= '9')
            {
                nr = nr * 10 + (c - '0');
                innr = true;
            }
            else
            {
                if (innr)
                {
                    if (ifneg) {nr = -nr;}

                    if (nr < 0) {nneg++;}
                    else if (nr == 0) {nzero++;}
                    else {npoz++;}
                    nr = 0;
                    ifneg = false;
                    innr = false;
                }
            }

        }

        if (innr)
        {
            if (ifneg) {nr = -nr;}

            if (nr < 0) {nneg++;}
            else if (nr == 0) {nzero++;}
            else {npoz++;}
        }
        Console.WriteLine("negative " + nneg);
        Console.WriteLine("pozitive " + npoz);
        Console.WriteLine("zero " + nzero);
        
    }
}