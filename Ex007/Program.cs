using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex007
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SORTEADOR DE NUMEROS");

            Console.WriteLine("--------------------------");

            Console.Write("DIGITE O INICIO: ");
            int.TryParse(Console.ReadLine(), out int inicio);

            Console.Write("DIGITE O FIM: ");
            int.TryParse(Console.ReadLine(), out int fim);

            Console.WriteLine("--------------------------");

            Random gerador = new Random();

            int numero = gerador.Next(inicio, fim);
            Console.Write("Sorteando...");
            System.Threading.Thread.Sleep(2000);

            Console.SetCursorPosition(0, 5);
            Console.Write($"O número sorteado foi: {numero}");

        }
    }
}
