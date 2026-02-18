using System;

namespace Senai.Matriz.Exercicio3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Informe a quantidade de linhas");
            int nmrLinhas = int.Parse(Console.ReadLine());

            string[,] matriz = new string[nmrLinhas,5];

            //CRIANDO UMA MATRIZ
            for (int i = 0; i < nmrLinhas; i++)
            {
                System.Console.WriteLine("Informe o 1º número");
                matriz[i,0] = Console.ReadLine();

                System.Console.WriteLine("Informe o 2º número");
                matriz[i,1] = Console.ReadLine();

                System.Console.WriteLine("Informe o 3º número");
                matriz[i,2] = Console.ReadLine();

                System.Console.WriteLine("Informe o 4º número");
                matriz[i,3] = Console.ReadLine();

                System.Console.WriteLine("Informe o 5º número");
                matriz[i,4] = Console.ReadLine();
            }
            for (int i = 0; i < nmrLinhas; i++)
            {
                System.Console.WriteLine($"{matriz[i,0]} - {matriz[i,1]} - {matriz[i,2]} - {matriz[i,3]} - {matriz[i,4]}");
            }

            System.Console.WriteLine("Informe um número para verificar a existência dele na matriz");
            int nmrExist = int.Parse(Console.ReadLine());

            
        }
    }
}
