using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex003
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.Write("Digite um número real: ");
            float.TryParse(Console.ReadLine(), out float numero);
            Console.WriteLine("----------------------------");

            Console.WriteLine($"Você digitou o número {numero:N}");
            Console.WriteLine($"A parte inteira do número é {(int)numero}");
            Console.WriteLine($"Arredondando, temos o número {Math.Round(numero)}");
            Console.ReadKey();
        }
    }
}
