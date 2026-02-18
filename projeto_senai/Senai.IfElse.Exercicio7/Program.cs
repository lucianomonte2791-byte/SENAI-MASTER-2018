using System;

namespace Senai.IfElse.Exercicio7
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("Quantos lados possui o polígono: ");
            int quantLados = int.Parse(Console.ReadLine());

            System.Console.WriteLine("Escreva a medida em 'cm' do lado do polígono: ");
            float medida = float.Parse(Console.ReadLine());

            if (quantLados == 3)
            {
                float area = (float)(Math.Pow(medida,2) * Math.Sqrt(3))/4;
                System.Console.WriteLine($"É um triângulo e sua área é de: {area.ToString("N2")}");
            }else if (quantLados == 4)
            {
                float area = (float) Math.Pow(medida,2);
                System.Console.WriteLine($"É um quadrado e sua área é de: {area.ToString("N2")}");
            }else if (quantLados == 5)
            {
                System.Console.WriteLine("É um pentagono");
            }else
            {
                System.Console.WriteLine("Opção Inválida");
            }
        }
    }
}
