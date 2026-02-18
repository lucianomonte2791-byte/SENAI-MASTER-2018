using System;

namespace Senai.Aulas.Decisao.Exemplo2
{
    class Program
    {
        static void Main(string[] args)
        {
            //Insira o genero
            System.Console.WriteLine("Insira o genêro [M/F]: ");
            char genero = char.Parse(Console.ReadLine());

            

            if (genero == 'M')
            {

                //Insira sua idade
            System.Console.WriteLine("Insira sua idade: ");
            int idade = int.Parse(Console.ReadLine());
                if (idade >= 18)
                {
                    System.Console.WriteLine("Apto a retirada de reservista");
                }
                else
                {
                    System.Console.WriteLine("Não apto. Você é menor de idade");
                }
            }
            else
            {
                System.Console.WriteLine("Não apto. Gênero não compatível");
            }
            
            
        }
    }
}
