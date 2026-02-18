using System;

namespace Senai.Aulas.While.Exemplo1
{
    class Program
    {
        static void Main(string[] args)
        {
            //Recebendo o fator da tabuada
            System.Console.WriteLine("Insira o fator: ");
            int fator = int.Parse(Console.ReadLine());

            //Inicia o contador como 0
            int contador = 0;

            //Laço do contador da tabuada
            while (contador <= 10)
            {
                //Realiza o calculo da tabuada
                int valor = fator * contador;

                //Impressão da tabuada
                System.Console.WriteLine($"{fator} x {contador} = {valor}");

                //Incremento do contador
                contador++;
            }

        }
    }
}
