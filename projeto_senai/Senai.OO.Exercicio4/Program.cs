using System;
using Senai.OO.Exercicio4.Classes;

namespace Senai.OO.Exercicio4
{
    class Program
    {
        static void Main(string[] args)
        {
            CartaoDeCredito cartao = new CartaoDeCredito();

            //Recebendo nome
            Console.WriteLine("Insira o nome: ");
            cartao.Nome = Console.ReadLine();

            //Recebendo o numero do cartao
            System.Console.WriteLine("Insira o número do cartão: ");
            cartao.NumeroDeCartao = Console.ReadLine();

            //Recebendo a data de validade
            System.Console.WriteLine("Insira a data de validade: ");
            cartao.Data = DateTime.Parse(Console.ReadLine());

            System.Console.WriteLine($@"
            -------------------CARTÃO 1-------------------
            Nome: {cartao.Nome}
            Numero do cartão: {cartao.NumeroDeCartao}
            Data de validade: {cartao.Data.ToShortDateString()}");




            CartaoDeCredito cartao2 = new CartaoDeCredito();
            //Recebendo nome
            Console.WriteLine("Insira o nome: ");
            cartao2.Nome = Console.ReadLine();

            //Recebendo o numero do cartao
            System.Console.WriteLine("Insira o número do cartão: ");
            cartao2.NumeroDeCartao = Console.ReadLine();

            //Recebendo a data de validade
            System.Console.WriteLine("Insira a data de validade: ");
            cartao2.Data = DateTime.Parse(Console.ReadLine());

            System.Console.WriteLine($@"
            -------------------CARTÃO 2-------------------
            Nome: {cartao2.Nome}
            Numero do cartão: {cartao2.NumeroDeCartao}
            Data de validade: {cartao2.Data.ToShortDateString()}");
        }
    }
}
