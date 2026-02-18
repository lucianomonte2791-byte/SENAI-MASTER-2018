using System;

namespace Senai.IfElse.Exercicio5
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("Valor a: ");
            int a = int.Parse(Console.ReadLine());

            System.Console.WriteLine("Valor b: ");
            int b = int.Parse(Console.ReadLine());

            System.Console.WriteLine("Valor c: ");
            int c = int.Parse(Console.ReadLine());



            int primeiro = 0, segundo = 0, terceiro = 0;

            #region Primeiro
            if (a < b && a < c)
            {
                primeiro = a;
            }
            else if (b < a && b < c)
            {
                primeiro = b;
            }
            else
            {
                primeiro = c;
            }
            #endregion

            #region Segundo
            if (a > primeiro)
            {
                segundo = a;
            }
            else if (b > primeiro)
            {
                segundo = b;
            }
            else
            {
                segundo = c;
            }
            #endregion
        
            #region Terceiro
            if (a > primeiro && a > segundo)
            {
                terceiro = a;
            }
            else if (b > primeiro && b > segundo)
            {
                terceiro = b;
            }
            else
            {
                terceiro = c;
            }
            #endregion

            System.Console.WriteLine($@"
            --------------------VALORES EM ORDEM CRESCENTE--------------------
                                             {primeiro}
                                             {segundo}
                                             {terceiro}");
        
        
        }
    }
}
