using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace consoleVendas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int x = 0;

            while (x == 0)
            {
                Console.WriteLine("Selecione algo ai:");
                Console.WriteLine("1 - Sai teu nome");
                Console.WriteLine("2 - Sai um salve");
                var digitado = Console.ReadLine();

                switch (digitado)
                {
                    case "1":
                        Console.WriteLine("Henrique gay");
                        x = 1;
                        break;
                    case "2":
                        Console.WriteLine("Só salvinho zé povinho");
                        x = 1;
                        break;
                    default:
                        Console.WriteLine("Você digitou nada com nada do solicitado FDP...");
                        break;
                }
            }
        }
    }
}
