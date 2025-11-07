using System;

namespace nivå_2_uppgift_4
{
    class Program
    {
        static void Main(string[] args)
        {

            int i = 0;

            while (i != 3)
            {
                Console.WriteLine("välj från menyn");
                Console.WriteLine("1. subtrahera");
                Console.WriteLine("2. dividera");
                Console.WriteLine("3. avsluta");
                int svar = int.Parse(Console.ReadLine());
                if (svar == 1)
                {
                    Console.WriteLine("skriv in två tal");
                    int tal1 = int.Parse(Console.ReadLine());
                    int tal2 = int.Parse(Console.ReadLine());
                    int subtrahera = tal1 - tal2;
                    Console.WriteLine("resultat: " + subtrahera);
                }
                else if (svar == 2)
                {
                    Console.WriteLine("skriv in två tal");
                    int tal1 = int.Parse(Console.ReadLine());
                    int tal2 = int.Parse(Console.ReadLine());
                    int dividera = tal1 / tal2;
                    {
                        Console.WriteLine("resultat: " + dividera);
                    }
                }
                else if (svar == 3)
                {
                    i = 3;
                }
                else
                {
                    Console.WriteLine("ogiltigt val, försök igen");

                    int menyval1 = int.Parse(Console.ReadLine());
                }

            }
        }
    }
}

        

    


           
            
