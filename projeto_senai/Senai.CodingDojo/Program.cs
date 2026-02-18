using System;
using Senai.CodingDojo.Classes;

namespace Senai.CodingDojo
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Produto
            Produto produto = new Produto();
            Console.WriteLine("Informe o produto: ");
            produto.Nome = Console.ReadLine();

            Console.WriteLine("Informe o preço real do produto: ");
            produto.preco = float.Parse(Console.ReadLine());

            Console.WriteLine("Informe o número de prestações: ");
            produto.prest = float.Parse(Console.ReadLine());
            #endregion

            #region Cálculo
            Console.WriteLine($"Nome do produto: { produto.Nome }");
            Console.WriteLine($"Valor real: { produto.preco }");
            Console.WriteLine($"Número de prestações: { produto.prest }");

            float calculo = (float) (produto.preco / produto.prest);
 
            Console.WriteLine ($"Valor da prestação: {calculo}");

            float acrescimo = (float) (calculo * (0.05 * (produto.prest - 1)));
            Console.WriteLine ($"Valor do acrescimo: {acrescimo}");

            float valorPrestacao = (float) (calculo + acrescimo);
            Console.WriteLine ($"Valor prestação com acrescimo: {valorPrestacao}");
            
            float valorTotal = (float) (valorPrestacao * produto.prest);
            Console.WriteLine ($"Valor total: {valorTotal}");
            #endregion
        }
    }
}
