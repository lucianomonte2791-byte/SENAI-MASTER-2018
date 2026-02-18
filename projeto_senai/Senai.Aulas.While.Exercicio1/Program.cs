using System;

namespace Senai.Aulas.While.Exercicio1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Número inicial: ");
            int inicial = int.Parse(Console.ReadLine());

            System.Console.WriteLine("Número final: ");
            int final = int.Parse(Console.ReadLine());

            int cont = inicial;

            while (cont < final - 1)
            {
                cont++;
                System.Console.WriteLine(cont);
            }            
        }
    }
}
