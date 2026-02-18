using System;
using Senai.Metodos.Exemplo1.Classes;

namespace Senai.Metodos.Exemplo1
{
    class Program
    {
        static void Main(string[] args)
        {
            Carro carro1 = new Carro();
            carro1.CapacidadeTanque = 45;
            carro1.KilometragemPorLitro = 14;
            carro1.Abastecer(30);
            carro1.Abastecer(30);
            carro1.Abastecer(30);
            carro1.Ligar();
            System.Console.WriteLine(carro1.Ligado);
            carro1.Andar(120);
            carro1.Andar(260);
            carro1.Andar(80);
            carro1.Andar(1);
            carro1.Andar(400);
            System.Console.WriteLine(carro1.NivelTanque);
            System.Console.WriteLine($"Odometro: {carro1.Odometro} KM");
            float resultado = carro1.PorcentagemNivelTanque();
            System.Console.WriteLine($"Nível de combustível: {resultado.ToString("p")}");
        }
    }
}
