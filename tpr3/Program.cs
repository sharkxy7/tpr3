using System;
using System.Runtime.InteropServices;

namespace tpr3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Valkomen tillbaka för att logga in.");
            string losenord = "hemligt";
            do
            {
                Console.WriteLine("skriv ditt losen ");
                
                string losentest= Console.ReadLine();
                if ( losentest == losenord )
                {
                    Console.WriteLine("Välkommen in!");
                }
                else
                {
                    Console.WriteLine("Fel losenord, försök igen.");
                }

            }
            while (losenord != "hemligt");


        }
    }
}