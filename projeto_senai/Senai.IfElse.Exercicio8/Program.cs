using System;

namespace Senai.IfElse.Exercicio8
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("Insira o número: ");
            int numero = int.Parse(Console.ReadLine());

            if (numero % 2 == 0)
            {
                System.Console.WriteLine($"O número {numero} é PAR!");
            }
            else 
            {
                System.Console.WriteLine($"O número {numero} é ÍMPAR!");
            }
        }
    }
}
