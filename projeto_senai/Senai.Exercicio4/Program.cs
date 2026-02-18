using System;

namespace Senai.Exercicio4
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Temperatura Celsius
            Console.WriteLine("Informe a temperatura em graus Celsius: ");
            float tempCelsius = float.Parse(Console.ReadLine());
            #endregion

            #region Resultado Fahrenheit
            float tempFahrenheit = (float) ((9 * tempCelsius + 160) / 5);

            Console.WriteLine($"A temperatura em Fahrenheit é: { tempFahrenheit }");
            #endregion
        
        }
    }
}
