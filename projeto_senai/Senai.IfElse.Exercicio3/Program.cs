using System;

namespace Senai.IfElse.Exercicio3
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("Insira a sua senha: ");
            int senha = int.Parse(Console.ReadLine());

            

            if (senha == 1234)
            {
                System.Console.WriteLine("ACESSO PERMITIDO");
            }
            else
            {
                System.Console.WriteLine("ACESSO NEGADO");
            }

        }
    }
}
