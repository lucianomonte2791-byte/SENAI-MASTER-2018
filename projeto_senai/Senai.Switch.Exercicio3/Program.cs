using System;

namespace Senai.Switch.Exercicio3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Insira o seu nome: ");
            string Nome = Console.ReadLine();

            System.Console.WriteLine("Informe o seu salário: ");
            double salario = double.Parse(Console.ReadLine());

            System.Console.WriteLine("Informe o seu código: ");
            int codigo = int.Parse(Console.ReadLine());

            switch (codigo)
            {
                case 1:{
                    double percentual = 50.0 / 100.0;
                    double salarioFinal = salario + (percentual * salario);

                    System.Console.WriteLine($@"
                    Nome: {Nome}
                    Salário: {salario}
                    Cargo: Escrituário
                    Código: 1
                    Percentual de aumento: 50%
                    Salário Final com aumento: R${salarioFinal} ");
                    break;
                }
                case 2:{
                    double percentual = 35.0 / 100.0;
                    double salarioFinal = salario + (percentual * salario);

                    System.Console.WriteLine($@"
                    Nome: {Nome}
                    Salário: {salario}
                    Cargo: Secretário
                    Código: 2
                    Percentual de aumento: 35%
                    Salário Final com aumento: R${salarioFinal} ");
                    break;
                }


                default:
                {
                    System.Console.WriteLine("Opção Inválida");
                    break;
                }
            }
        }
    }
}
