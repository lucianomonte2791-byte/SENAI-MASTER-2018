using System;

namespace Senai.Aulas.Decisao.Exercicio1
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("Insira o valor do seu salário: ");
            float salario = float.Parse(Console.ReadLine());

            float acrescimo = (float) (salario / 0.25);

            if (salario >= 1000)
            {
                salario = acrescimo;
            }
        }
    }
}
