using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex009
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Produto 1: ");
            string prod1 = Console.ReadLine();
            Console.Write("Preço 1: ");
            int.TryParse(Console.ReadLine(), out int preco1);

            Console.Write("Produto 2: ");
            string prod2 = Console.ReadLine();
            Console.Write("Preço 2: ");
            int.TryParse(Console.ReadLine(), out int preco2);

            Console.SetCursorPosition(0, 10);
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"{"PRODUTO", -20} {"PREÇO",20}");
            Console.ResetColor();

            Console.SetCursorPosition(0, 11);
            Console.BackgroundColor = ConsoleColor.Gray;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine($"{prod1, -20} {preco1,20:C}");
            Console.WriteLine($"{prod2,-20} {preco2,20:C}");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
