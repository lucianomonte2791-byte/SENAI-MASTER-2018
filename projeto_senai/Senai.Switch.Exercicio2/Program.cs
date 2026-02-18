using System;

namespace Senai.Switch.Exercicio2
{
    class Program
    {
        static void Main(string[] args)
        {
            //Recebendo a escolha do usuário
            System.Console.WriteLine("Escolha uma das opções abaixo: ");
            System.Console.WriteLine("1 - Quadrado");
            System.Console.WriteLine("2 - Triângulo");
            System.Console.WriteLine("3 - Círculo");
            int numero = int.Parse(Console.ReadLine());

            switch (numero)
            {
                case 1:{
                    System.Console.WriteLine("Informe as medidas do Quadrado: ");
                    float medidaQuadrado = float.Parse(Console.ReadLine());

                    //Calculando a área
                    float areaQuadrado = (float) (medidaQuadrado * medidaQuadrado);
                    System.Console.WriteLine($"A área do Quadrado é: {areaQuadrado}");
                    break;
                }
                case 2:{
                    System.Console.WriteLine("Informe a base do Triângulo: ");
                    float baseTriangulo = float.Parse(Console.ReadLine());

                    System.Console.WriteLine("Informe a altura do Triângulo: ");
                    float alturaTriangulo = float.Parse(Console.ReadLine());

                    //Calculando a área
                    float areaTriangulo = (float) (baseTriangulo * alturaTriangulo) / 2;
                    System.Console.WriteLine($"A área do Triângulo é: {areaTriangulo}");
                    break;
                }
                case 3:{
                    System.Console.WriteLine("Informe o raio do Círculo: ");
                    float raioCirculo = float.Parse(Console.ReadLine());

                    //Calculando a área
                    float areaCirculo = (float) (Math.PI * raioCirculo * raioCirculo);
                    System.Console.WriteLine($"A área do Círculo é: {areaCirculo}");
                    break;
                }
                
            }

            
        }
    }
}
