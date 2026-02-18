using System;
using Senai.ForEach.Exercicio3.Classes;

namespace Senai.ForEach.Exercicio3
{
    class Program
    {

        static Usuario[] arrayUsuarios;
        static void Main(string[] args)
        {
            System.Console.WriteLine("Informe a quantidade de usuários");
            int quantUsuarios = int.Parse(Console.ReadLine());

            string[] arrayUsuarios = new string[quantUsuarios];



            System.Console.WriteLine(@"
            =======MENU DE OPÇÕES=======
            1 - Cadastrar um novo produto
            2 - Listar produtos
            3 - Aumentar valor
            4 - Quantidade de produtos e total");


        }

    }
}
