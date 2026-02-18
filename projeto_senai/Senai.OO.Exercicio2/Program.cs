using System;
using Senai.OO.Exercicio2.Classes;

namespace Senai.OO.Exercicio2
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Produto 1
            Calculo calculo = new Calculo();
            Console.WriteLine("Informe o nome do produto 1: ");
            calculo.Nome = Console.ReadLine();

            Console.WriteLine("Informe o preço do produto 1: ");
            calculo.preco = float.Parse(Console.ReadLine());

            Console.WriteLine("Informe a quantidade 1: ");
            calculo.quant = float.Parse(Console.ReadLine());
            #endregion

            #region Produto 2 
            Calculo calculo2 = new Calculo();
            Console.WriteLine("Informe o nome do produto 2: ");
            calculo2.Nome2 = Console.ReadLine();

            Console.WriteLine("Informe o preço do produto 2: ");
            calculo2.preco2 = float.Parse(Console.ReadLine());

            Console.WriteLine("Informe a quantidade 2: ");
            calculo2.quant2 = float.Parse(Console.ReadLine());
            #endregion

            #region Produto 3 
            Calculo calculo3 = new Calculo();
            Console.WriteLine("Informe o nome do produto 3: ");
            calculo3.Nome3 = Console.ReadLine();

            Console.WriteLine("Informe o preço do produto 3: ");
            calculo3.preco3 = float.Parse(Console.ReadLine());

            Console.WriteLine("Informe a quantidade 3: ");
            calculo3.quant3 = float.Parse(Console.ReadLine());


            #endregion

            #region Dados
            Console.WriteLine($"Produto1 - Nome: { calculo.Nome } - Preço: { calculo.preco } - Quantidade: { calculo.quant }");

            Console.WriteLine($"Produto2 - Nome: { calculo2.Nome2 } - Preço: { calculo2.preco2 } - Quantidade: { calculo2.quant2 }");

            Console.WriteLine($"Produto3 - Nome: { calculo3.Nome3 } - Preço: { calculo3.preco3 } - Quantidade: { calculo3.quant3 }");
            #endregion

            #region Média
            float media = (float) ((calculo.preco + calculo2.preco2 + calculo3.preco3) / (calculo.quant + calculo2.quant2 + calculo3.quant3));

            Console.WriteLine($"A média é: { media }");
            #endregion
        
        
        }
    }
}
