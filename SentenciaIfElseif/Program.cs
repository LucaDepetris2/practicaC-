using System;

namespace SentenciaifElseif;

class Program
{
    static void Main(string[] args)
    {
        bool areuhungry = true;
        bool money = true;

        if (areuhungry && money && isOpenRestaurant("Lonches pepe", 9))
        {
            Console.WriteLine("Come!");
        }
        else
        {
            Console.WriteLine("No comas!");
        }
    }

    static bool isOpenRestaurant(string name, int hour = 0)
    {
        if (name == "Lonches pepe" && hour > 8 && hour < 23)
        {
            return true;
        } else if(name == "Restaurant 24 horas" )
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}