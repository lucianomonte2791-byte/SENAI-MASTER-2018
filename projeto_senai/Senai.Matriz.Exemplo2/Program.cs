using System;

namespace Senai.Matriz.Exemplo2
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("Informe a quantidade de cadastros");
            int quantCadastros = int.Parse(Console.ReadLine());

            string[,] usuarios = new string[quantCadastros,3];

            for (int i = 0; i < quantCadastros; i++)
            {
                System.Console.WriteLine("Informe o seu nome");
                usuarios[i,0] = Console.ReadLine();

                System.Console.WriteLine("Informe o CPF");
                usuarios[i,1] = Console.ReadLine();

                System.Console.WriteLine("Informe o telefone");
                usuarios[i,2] = Console.ReadLine();
            }

            for (int i = 0; i < quantCadastros; i++)
            {
                System.Console.WriteLine($@"
                Nome: {usuarios[i,0]}
                CPF: {usuarios[i,1]}
                TEL: {usuarios[i,2]}");
            }
        }
    }
}
