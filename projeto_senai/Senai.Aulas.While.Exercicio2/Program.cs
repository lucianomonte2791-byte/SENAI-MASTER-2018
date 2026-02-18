using System;

namespace Senai.Aulas.While.Exercicio2
{
    class Program
    {
        static void Main(string[] args)
        {
            //Receber o nome
            System.Console.WriteLine("Insira seu nome: ");
            string Nome = Console.ReadLine();
            string opcao = "1";

            int x = 0;
            int y = 0;

            while ()
            System.Console.WriteLine("=================CALCULATOR 2000=================");
            System.Console.WriteLine($"*****{Nome}*****");
            System.Console.WriteLine("========================");
            System.Console.WriteLine("1 - Valores X e Y");
            System.Console.WriteLine("2 - Soma");
            System.Console.WriteLine("3 - Subtração");
            System.Console.WriteLine("4 - Multiplicação");
            System.Console.WriteLine("5 - Divisão");
            System.Console.WriteLine("6 - Potência\n\n");
            System.Console.WriteLine("0 - Sair");

            //Recebendo a opção
            System.Console.WriteLine("Digite a opção: ");
            opcao = Console.ReadLine();

            //Escolha de comandos
            switch (opcao)
            {
                case "1":
                System.Console.WriteLine("Insira o valor de X");
                x = int.Parse(Console.ReadLine());

                System.Console.WriteLine("Insira o valor de Y");
                y = int.Parse(Console.ReadLine());
                break;

                case "2":

                break;

                case "3":
                break;

                case "4":
                break;

                case "5":
                break;

                case "6":
                break;

                case "0":
                break;
                default:{
                    System.Console.WriteLine("Opção Inválida");
                    break;

                }
            }
        }
    }
}
