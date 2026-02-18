using System;

namespace Senai.IfElse.Exercicio6
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("Digite o 1º número: ");
            int pri = int.Parse(Console.ReadLine());

            System.Console.WriteLine("Digite o 2º número: ");
            int seg = int.Parse(Console.ReadLine());

            System.Console.WriteLine("Digite o 3º número: ");
            int ter = int.Parse(Console.ReadLine());

            System.Console.WriteLine("Digite o 4º número: ");
            int qua = int.Parse(Console.ReadLine());
        
            
            #region 1º
            if (pri % 2 == 0)
            {
                System.Console.WriteLine("O 1º numero É divisivel");
            }
            else
            {
                System.Console.WriteLine("O 1º número NÃO é divisivel");
            }
            #endregion
            #region 2º
            if (seg % 2 == 0)
            {
                System.Console.WriteLine("O 2º numero É divisivel");
            }
            else
            {
                System.Console.WriteLine("O 2º número NÃO é divisivel");
            }
            #endregion
            #region 3º
            if (ter % 2 == 0)
            {
                System.Console.WriteLine("O 3º numero É divisivel");
            }
            else
            {
                System.Console.WriteLine("O 3º número NÃO é divisivel");
            }
            #endregion  
            #region 4º
            if (qua % 2 == 0)
            {
                System.Console.WriteLine("O 4º numero É divisivel");
            }
            else
            {
                System.Console.WriteLine("O 4º número NÃO é divisivel");
            }
            #endregion
        
        }
    }
}
