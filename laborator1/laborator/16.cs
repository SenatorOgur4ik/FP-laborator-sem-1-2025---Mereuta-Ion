//program ................
using System;

class Program
{
    static void Main()
    {
        Console.Write("a = ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("b = ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("c = ");
        int c = int.Parse(Console.ReadLine());

        Console.Write("d = ");
        int d = int.Parse(Console.ReadLine());

        Console.Write("e = ");
        int e = int.Parse(Console.ReadLine());

        int min = a;
        if (b < min) min = b;
        if (c < min) min = c;
        if (d < min) min = d;
        if (e < min) min = e;

        int max = a;
        if (b > max) max = b;
        if (c > max) max = c;
        if (d > max) max = d;
        if (e > max) max = e;

        int x = 0, y = 0, z = 0;

        if (a != min && a != max)
        {
            if (x == 0) x = a;
            else if (y == 0) y = a;
            else z = a;
        }
        if (b != min && b != max)
        {
            if (x == 0) x = b;
            else if (y == 0) y = b;
            else z = b;
        }
        if (c != min && c != max)
        {
            if (x == 0) x = c;
            else if (y == 0) y = c;
            else z = c;
        }
        if (d != min && d != max)
        {
            if (x == 0) x = d;
            else if (y == 0) y = d;
            else z = d;
        }
        if (e != min && e != max)
        {
            if (x == 0) x = e;
            else if (y == 0) y = e;
            else z = e;
        }

        int m1 = x, m2 = y, m3 = z;

        if (m1 > m2) { int t = m1; m1 = m2; m2 = t; }
        if (m2 > m3) { int t = m2; m2 = m3; m3 = t; }
        if (m1 > m2) { int t = m1; m1 = m2; m2 = t; }

        Console.WriteLine($"{min} {m1} {m2} {m3} {max}");
    }
}
