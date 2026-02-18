using System;

namespace Senai.IfElse.Exercicio1
{
    class Program
    {
        static void Main(string[] args)
        {
            //Recebendo os números
            System.Console.WriteLine("Insira o valor a: ");
            int a = int.Parse(Console.ReadLine());

            System.Console.WriteLine("Insira o valor b: ");
            int b = int.Parse(Console.ReadLine());

            int maior = 0;

            if (a > b)
            {
                maior = a;
            }
            else 
            {
                maior = b;
            }

            System.Console.WriteLine($"O maior valor é: {maior}");
        }
    }
}
