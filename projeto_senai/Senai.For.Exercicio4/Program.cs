using System;

namespace Senai.For.Exercicio4
{
    class Program
    {
        static void Main(string[] args)
        {
            int soma = 0;
            Console.WriteLine("Informe a quantidade de números");
            int quantNumeros = int.Parse(Console.ReadLine());

            for (int i = 1; i <= quantNumeros; i++)
            {
                System.Console.WriteLine("Informe o número " + i);
                soma += int.Parse(Console.ReadLine());

            }

            System.Console.WriteLine("A soma é: " + soma);
            System.Console.WriteLine("A média é: " + soma / quantNumeros);
        }
    }
}
