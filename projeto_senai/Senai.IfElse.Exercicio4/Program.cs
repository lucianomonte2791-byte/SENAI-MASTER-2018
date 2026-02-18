using System;

namespace Senai.IfElse.Exercicio4
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("Insira a quantidade de maçãs compradas: ");
            int maca = int.Parse(Console.ReadLine());

            double valor = 0;

            if (maca >= 12)
            {
                valor = 0.25;
            }
            else 
            {
                valor = 0.30;
            }

            double valorFinal = (double) (valor * maca);

            System.Console.WriteLine($"O total da compra em reais é: R$ {valorFinal}");

        }
    }
}
