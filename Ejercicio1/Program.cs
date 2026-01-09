using System;

namespace Ejercicio1;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Por favor ingresa el daño base de tu habilidad (numero entero): ");
        int ataque = Convert.ToInt32(Console.ReadLine());

        Console.Write("Por favor ingresa tu rol M, G, T: ");
        string rol = Console.ReadLine();

        int HabilidadFinal = 0;

        switch(rol.ToUpper())
        {
            case "M":
                HabilidadFinal = Mago(ataque);
                break;

            case "G":
                HabilidadFinal = Guerrero(ataque);
                break;

            case "T":
                HabilidadFinal = Tanque(ataque);
                break;

            default:
                HabilidadFinal = ataque;
                break;

        }

        if (HabilidadFinal > 500)
        {
            Console.WriteLine("Critico!");
        }
        else
        {
            Console.WriteLine("Golpe Normal!");
        }
    }

    static int Mago(int habilidad)
    {
        int ataque = habilidad * 2;
        return ataque;
    }

    static int Guerrero(int habilidad)
    {
        int ataque = habilidad + 50;
        return ataque;
    }

    static int Tanque(int habilidad)
    {
        int ataque = habilidad / 2;
        return ataque;
    }
}