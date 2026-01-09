using System;

namespace Ejercicio2;

class Program
{
    static void Main(string[] args)
    {
        int[] campeones = new int[5];

        bool baron;

        string respuestaBaron;

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine("Ingresa el daño del campeón " + (i+1) + ": ");
            campeones[i] = int.Parse(Console.ReadLine());
        }

        Console.Write("Tienen baron?: ");
        respuestaBaron = Console.ReadLine();

        if (respuestaBaron.ToUpper() == "Y")
        {
            baron = true;
        }
        else
        {
            baron = false;
        }

        CalcularDañoTotal(campeones, baron);



    }

    static void CalcularDañoTotal(int[] campeones, bool baron)
    {
        int dañoTotal = 0;

        for (int i = 0; i < campeones.Length; i++)
        {
            dañoTotal += campeones[i];
        }

        if (baron == true)
        {
            Console.WriteLine("Daño multiplicado: " + dañoTotal * 1.50);
        }
        else
        {
            Console.WriteLine("Daño normal " + dañoTotal);
        }
    }
}