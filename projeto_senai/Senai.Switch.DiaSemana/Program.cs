using System;

namespace Senai.Switch.DiaSemana
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Informe o dia da semana entre 1 e 7");
            int diaSemana = int.Parse(Console.ReadLine());

            switch (diaSemana)
            {
                case 1:{
                    System.Console.WriteLine("Domingo");
                    break;
                }
                case 2:{
                    System.Console.WriteLine("Segunda-Feira");
                    break;

                }
                case 3:{
                    System.Console.WriteLine("Terça-Feira");
                    break;
                }
                case 4:{
                    System.Console.WriteLine("Quarta-Feira");
                    break;
                }
                case 5:{
                    System.Console.WriteLine("Quinta-Feira");
                    break;
                }
                case 6:{
                    System.Console.WriteLine("Sexta-Feira");
                    break;
                }
                case 7:{
                    System.Console.WriteLine("Sábado");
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
