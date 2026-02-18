using System;

namespace Senai.Exercicio4
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Produto 1
            Console.WriteLine("Produto 1: ");
            string produto1Nome = Console.ReadLine();

            Console.WriteLine("Preço: ");
            float preco1 = float.Parse(Console.ReadLine());
            #endregion
            #region Produto 2
            Console.WriteLine("Produto 2: ");
            string produto2Nome = Console.ReadLine();

            Console.WriteLine("Preço: ");
            float preco2 = float.Parse(Console.ReadLine());
            #endregion
            #region Produto 3
            Console.WriteLine("Produto 3: ");
            string produto3Nome = Console.ReadLine();

            Console.WriteLine("Preço: ");
            float preco3 = float.Parse(Console.ReadLine());
            #endregion
            #region Produto 4
            Console.WriteLine("Produto 4: ");
            string produto4Nome = Console.ReadLine();

            Console.WriteLine("Preço: ");
            float preco4 = float.Parse(Console.ReadLine());
            #endregion
            #region Produto 5
            Console.WriteLine("Produto 5: ");
            string produto5Nome = Console.ReadLine();

            Console.WriteLine("Preço: ");
            float preco5 = float.Parse(Console.ReadLine());
            #endregion
            #region Média
            float media = (float) ((preco1 + preco2 + preco3 + preco4 + preco5) / 5);

            Console.WriteLine($"A média é: { media }");
            #endregion
        }
    }
}
