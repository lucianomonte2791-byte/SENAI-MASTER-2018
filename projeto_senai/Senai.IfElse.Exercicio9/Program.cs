using System;

namespace Senai.IfElse.Exercicio9
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("Dia:");
            int dia = int.Parse(Console.ReadLine());

            System.Console.WriteLine("Mês:");
            int mes = int.Parse(Console.ReadLine());

            System.Console.WriteLine("Ano:");
            int ano = int.Parse(Console.ReadLine());

            if (dia <= 31)
            {
                System.Console.WriteLine("OK");
            }
        }
    }
}
