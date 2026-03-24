using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex005
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Em que ano voce nasceu? ");
            int.TryParse(Console.ReadLine(), out int anonascimento);
            Console.WriteLine("---------------------------");

            int anoatual = DateTime.Now.Year;
            int idade = anoatual - anonascimento;
            Console.WriteLine($"Estamos atualmente no ano de {anoatual}");

            Console.WriteLine($"Se você nasceu no ano de {anonascimento}, voce tem {idade}");
        }
    }
}
