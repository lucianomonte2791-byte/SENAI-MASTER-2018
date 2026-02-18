using System;
using Senai.Vetor.Exercicio1.Classes;

namespace Senai.Vetor.Exercicio1
{
    class Program
    {
        static void Main(string[] args)
        {
            //Recebendo o número de registros
            System.Console.WriteLine("Insira o número de cadastros: ");
            int quantidade = int.Parse(Console.ReadLine());

            //CRIANDO VETOR
            Usuario[] usuarios = new Usuario[quantidade];

            //POPULANDO O VETOR USANDO 'FOR'
            for (int i = 0; i < usuarios.Length; i++)
            {
                //INSTANCIANDO O USUÁRIO
                usuarios[i] = new Usuario();

                //RECEBENDO O NOME 
                System.Console.WriteLine("Insira o nome do usuário: ");
                usuarios[i].Nome = Console.ReadLine();

                //RECEBENDO IDADE
                System.Console.WriteLine("Insira a idade do usuário: ");
                usuarios[i].Idade = int.Parse(Console.ReadLine());

                //RECEBENDO O ENDEREÇO
                System.Console.WriteLine("Insira o endereço do usuário: ");
                usuarios[i].Endereco = Console.ReadLine();
            }

            //EXIBINDO DE FORMA INVERSA
            for (int i = usuarios.Length - 1; i >= 0; i--)
            {
                System.Console.WriteLine($" {i + 1}º {usuarios[i].Nome}, {usuarios[i].Idade}, {usuarios[i].Endereco}");

            }

        }
    }
}
