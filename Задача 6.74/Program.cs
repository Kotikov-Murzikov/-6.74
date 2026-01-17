
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());

        bool i = true;
        int c = n;
        while (c > 1)
        {
            if (c % 3 != 0)
            {
                i = false;
                break;
            }
            c /= 3;
        }
        Console.WriteLine($"{i}");
    }
}