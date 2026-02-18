using System;

namespace Senai.Matriz.Exemplo3
{
    class Program
    {
        static void Main(string[] args)
        {
            int[,] matriz = new int[5,5];
            Random random = new Random();
            bool encontrou = false;

            for (int i = 0; i < 5; i++)
            {
                for (int c = 0; c < 5; c++)
                {
                    //Gera um número aleatório de 0 a 50
                    matriz[i,c] = random.Next(51);
                }
            }

            System.Console.WriteLine("Informe um número");
            int numero = int.Parse(Console.ReadLine());

            for (int i = 0; i < 5; i++)
            {
                for (int c = 0; c < 5; c++)
                {
                    if(numero == matriz[i,c]){
                        System.Console.WriteLine($"O número foi encontrado na linha {i} e coluna {c}");
                        encontrou = true;
                    }
                }
            }
            if(!encontrou){
                System.Console.WriteLine("O número não foi encontrado!");
            }
        }
    }
}
