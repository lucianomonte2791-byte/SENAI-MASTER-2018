using System;

namespace Senai.Switch.RodizioCarro {
    class Program {
        static void Main (string[] args) {
            Console.WriteLine ("Informe o último digito da placa do seu carro");
            int digitoPlaca = int.Parse (Console.ReadLine ());

            switch (digitoPlaca) {
                case 1:
                case 2:
                    {
                        System.Console.WriteLine ("Segunda-Feira");

                        break;
                    }

                case 3:
                case 4:
                    {
                        System.Console.WriteLine ("Terça-Feira");

                        break;
                    }
                case 5:
                case 6:
                    {
                        System.Console.WriteLine ("Quarta-Feira");

                        break;
                    }
                case 7:
                case 8:
                    {
                        System.Console.WriteLine ("Quinta-Feira");

                        break;
                    }
                case 9:
                case 0:
                    {
                        System.Console.WriteLine ("Sexta-Feira");

                        break;
                    }
                default:
                    {
                        System.Console.WriteLine ("Opção Inválida");
                        break;
                    }
            }

        }
    }
}