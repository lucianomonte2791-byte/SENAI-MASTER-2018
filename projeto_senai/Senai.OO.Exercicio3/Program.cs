using System;
using Senai.OO.Exercicio3.Classes;

namespace Senai.OO.Exercicio._3
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Cliente 1
            Conta conta = new Conta();
            Console.WriteLine("Cliente1: ");
            conta.Nome = Console.ReadLine();

            Console.WriteLine("Insira o número da conta: ");
            conta.nmrConta = int.Parse(Console.ReadLine());

            Console.WriteLine("Saldo: R$1750,00");
            conta.saldo = float.Parse(Console.ReadLine());
            #endregion

            #region Cliente 2
            Conta conta2 = new Conta();
            Console.WriteLine("Cliente2: ");
            conta2.Nome2 = Console.ReadLine();

            Console.WriteLine("Insira o número da conta: ");
            conta2.nmrConta2 = int.Parse(Console.ReadLine());

            Console.WriteLine("Saldo: R$2500,00");
            conta2.saldo2 = float.Parse(Console.ReadLine());
            #endregion

            #region Cliente 3
            Conta conta3 = new Conta();
            Console.WriteLine("Cliente3: ");
            conta3.Nome3 = Console.ReadLine();

            Console.WriteLine("Insira o número da conta: ");
            conta3.nmrConta3 = int.Parse(Console.ReadLine());

            Console.WriteLine("Saldo: R$3000,00");
            conta3.saldo3 = float.Parse(Console.ReadLine());
            #endregion

            #region Dados Finais
            Console.Write($"Cliente1 - Nome: { conta.Nome } - Número da Conta: { conta.nmrConta } - Saldo: { conta.saldo }");

            Console.Write($"Cliente2 - Nome: { conta2.Nome2 } - Número da Conta: { conta2.nmrConta2 } - Saldo: { conta2.saldo2 }");

            Console.Write($"Cliente3 - Nome: { conta3.Nome3 } - Número da Conta: { conta3.nmrConta3 } - Saldo: { conta3.saldo3 }");
            
            
            #endregion
        
        
        
        }
    }
}
