using System;
using Senai.Metodos.ExercicioCalculadora.Classes;

namespace Senai.Metodos.ExercicioCalculadora
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculadora calc = new Calculadora();
            Console.WriteLine("Informe o valor 1: ");
            double valor1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Informe o valor 2: ");
            double valor2 = double.Parse(Console.ReadLine());


            System.Console.WriteLine(@"
            ==========MENU DE OPÇÕES==========
            1 = Somar
            2 = Subtrair
            3 = Multiplicar
            4 = Dividir");

            int opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:{
                    double resultado = calc.Somar(valor1, valor2);
                    System.Console.WriteLine($"{valor1} + {valor2} = {resultado}");
                    break;
                }

                case 2:{
                    double resultado = calc.Subtrair(valor1, valor2);
                    System.Console.WriteLine($"{valor1} - {valor2} = {resultado}");
                    break;
                }

                case 3:{
                    double resultado = calc.Multiplicar(valor1, valor2);
                    System.Console.WriteLine($"{valor1} x {valor2} = {resultado}");
                    break;
                }

                case 4:{
                    double resultado = calc.Dividir(valor1, valor2);
                    System.Console.WriteLine($"{valor1} / {valor2} = {resultado}");
                    break;
                }
                default:{
                    System.Console.WriteLine("Opção Inválida");
                    break;
                }
                
            }
        }
    }
}
