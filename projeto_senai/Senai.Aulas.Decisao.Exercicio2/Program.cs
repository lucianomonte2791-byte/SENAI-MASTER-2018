using System;

namespace Senai.Aulas.Decisao.Exercicio2
{
    class Program
    {
        static void Main(string[] args)
        {
            //Recebendo os números
            System.Console.WriteLine("Insira o valor a: ");
            int a = int.Parse(Console.ReadLine());

            System.Console.WriteLine("Insira o valor b: ");
            int b = int.Parse(Console.ReadLine());

            System.Console.WriteLine("Insira o valor c: ");
            int c = int.Parse(Console.ReadLine());

            int maior = 0;

            if (a > b)
            {
                if (a > c)
                {
                    maior = a;
                }
                else
                {
                    maior = c;
                }
            }
            
            //Resolvendo através de conectores lógicos
            if (a > b && a > c)
            {
                maior = a;
            }
            else if (b > c)
            {
                maior = b;
            }
            else
            {
                maior = c;
            }

            System.Console.WriteLine($"O maior valor é: {maior}");


        }
    }
}
