using System;

namespace Senai.Exercicio3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("base (b): ");
            float baseB = float.Parse(Console.ReadLine());

            Console.WriteLine(" altura (a): ");
            float alturaA = float.Parse(Console.ReadLine());

            float area = baseB * alturaA;

            Console.WriteLine($"A base (b) é { baseB } e a altura (a) é { alturaA } e a area é { area }");
        }
    }
}
