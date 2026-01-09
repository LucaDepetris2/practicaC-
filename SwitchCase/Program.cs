using System;

namespace SwitchCase;

class Program
{
    static void Main(string[] args)
    {
        int op = 5;

        switch(op)
        {
            case 1:
                Console.WriteLine("Op1");
                break;

            case > 4 and < 10:
                Console.WriteLine("Case condicional");
                break;

            default:
                Console.WriteLine("Default");
                break;
        }
    }
}