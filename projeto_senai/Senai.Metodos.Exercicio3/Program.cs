using System;
using Senai.Metodos.Exercicio3.Classes;

namespace Senai.Metodos.Exercicio3
{
    class Program
    {
        static void Main(string[] args)
        {
            Porta porta = new Porta();

            
            int opcao = int.Parse(Console.ReadLine());
            while(opcao >= 1){
            Console.WriteLine("A porta se encontra fechada");
            System.Console.WriteLine(@"
            Pressione -1- para Abrir!
            Pressione -2- para Fechar!");
            }
            
            switch (opcao)
            {
                case 1:{
                    porta.Abrir();
                    break;
                }
                case 2:{
                    porta.Fechar();
                    break;
                }
                default:{
                    System.Console.WriteLine("Opção Inválida!");
                    break;
                }
            }
            
            
        }
    }
}
