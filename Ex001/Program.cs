using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ex001
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string[] texto = {" MEU ", " BRASIL ", " BRASILEIRO " };

            Thread.Sleep(1000);

            // Posiciona o cursor no centro da tela
            Console.SetCursorPosition(10, 5);

            // Exibe o texto com cores diferentes
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(texto[0]);
            Console.ResetColor();
            Thread.Sleep(1000);

            // Exibe o texto com cores diferentes
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(texto[1]);
            Console.ResetColor();
            Thread.Sleep(1000);

            // Exibe o texto com cores diferentes
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(texto[2]);
            Console.ResetColor();
            Thread.Sleep(1000);

            Console.ReadKey();
        }
    }
}
