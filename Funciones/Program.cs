using System;

namespace Funciones;

class Program
{
    static void Main(String[] args)
    {
        int number1 = 1;
        int number2 = 2;

        sum(number1, number2);
        Console.WriteLine(Mul(1,2));
    }

    static void sum(int number1, int number2)
    {
        int res = number1 + number2;
        Console.WriteLine(res);
    }
    static void Show()
    {
        Console.WriteLine();
    }

    static int Mul(int num1, int num2)
    {
        return num1 + num2;
    }
}