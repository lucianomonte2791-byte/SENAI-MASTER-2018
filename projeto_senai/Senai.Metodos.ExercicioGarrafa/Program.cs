using System;
using Senai.Metodos.ExercicioGarrafa.Classes;

namespace Senai.Metodos.ExercicioGarrafa
{
    class Program
    {
        static void Main(string[] args)
        {
            Garrafa garrafa = new Garrafa();
            Console.WriteLine("Você tem uma garrafa de conteúdo = 1000");
            System.Console.WriteLine("O que você deseja fazer?");
            System.Console.WriteLine(@"
            =========MENU DE OPÇÕES=========
            1 - Encher
            2 - Esvaziar
            3 - Exibir a quantia");

            int opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:{
                    garrafa.Encher(200);
                    break;
                }
                case 2:{
                    garrafa.Esvaziar(200);
                    break;
                }
                case 3:{
                    garrafa.ExibirQuantia(qtd:);
                    break;
                }
                default:{
                    break;
                }
            }
        }
    }
}
