using System;

namespace Senai.IfElse.Exercicio2
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("Insira o ano do seu nascimento: ");
            int data = int.Parse(Console.ReadLine());

            if (data <= 2002)
            {
                System.Console.WriteLine("Você está apto a votar!");
            }
            else
            {
                System.Console.WriteLine("Você NÃO está apto a votar!");
            }
        }
    }
}
