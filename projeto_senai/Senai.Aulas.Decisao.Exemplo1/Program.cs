using System;

namespace Senai.Aulas.Decisao.Exemplo1
{
    class Program
    {
        static void Main(string[] args)
        {
            //Recebendo um número
            System.Console.WriteLine("Insira um número");
            int numero = int.Parse(Console.ReadLine());

            //Estrutura de decisão if (se), else (senao)
            if (numero >=0)
            {
                System.Console.WriteLine("Positivo");
            }
            else 
            {
                System.Console.WriteLine("Negativo");
            }

            
        }
    }
}
