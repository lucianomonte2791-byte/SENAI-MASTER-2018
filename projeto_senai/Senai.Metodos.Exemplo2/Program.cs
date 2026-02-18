using System;
using Senai.Metodos.Exercicio1.Classes;

namespace Senai.Metodos.Exercicio1
{
    class Program
    {
        static void Main(string[] args)
        {
            Retangulo retangulo = new Retangulo();
            //Recebendo o lado A
            System.Console.WriteLine("Insira o LadoA: ");
            retangulo.LadoA = float.Parse(Console.ReadLine());

            //Recebendo o lado B
            System.Console.WriteLine("Insira o LadoB: ");
            retangulo.LadoB = float.Parse(Console.ReadLine());
            
            //Mostrando os Resultados 
            System.Console.WriteLine($"Área: {retangulo.CalcularArea()}");
            System.Console.WriteLine($"Perímetro: {retangulo.CalcularPerimetro()}");

        }
    }
}
