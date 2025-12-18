using System;
namespace Uppgift_4._4
{
    class program
    { 
        static void Main(string[] args)
        {
            Console.WriteLine("Välj ett av följande alternativ (1,2 eller 3)");
            Console.WriteLine("1. Subrahera ett tal med ett annat");
            Console.WriteLine("2. Dividera ett tal med ett annat");
            Console.WriteLine("3. Avsluta programet");
            string val = Console.ReadLine();
            switch (val)
            {
                case "1":
                    Console.WriteLine("Skriv ett tal");
                    int tal = int.Parse(Console.ReadLine());
                    Console.WriteLine("Skriv ett annat tal");
                    int tal2 = int.Parse(Console.ReadLine());
                    int skillnad = tal - tal2;
                    Console.WriteLine("Svaret är: " + skillnad);
                    break;
                case "2":
                    Console.WriteLine("Skriv ett tal");
                    int tal3 = int.Parse(Console.ReadLine());
                    Console.WriteLine("Skriv ett annat tal");
                    int tal4 = int.Parse(Console.ReadLine());
                    int kvot = tal3 / tal4;
                    Console.WriteLine("Svaret är: " + kvot);
                    break;
                    case "3":
                    Console.WriteLine("Avslutar programet");
                    break;
            }
        }
    }
}