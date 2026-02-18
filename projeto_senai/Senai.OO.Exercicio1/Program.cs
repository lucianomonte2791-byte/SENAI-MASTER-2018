using System;
using Senai.OO.Exercicio1.Classes;

namespace Senai.OO.Exercicio1 {
    class Program {
        static void Main (string[] args) {
            Pessoa pessoa = new Pessoa ();
            Console.WriteLine ("Informe o nome da pessoa 1");
            pessoa.Nome = Console.ReadLine ();

            Console.WriteLine ("Informe a altura da pessoa 1");
            pessoa.altura = float.Parse (Console.ReadLine ());

            Console.WriteLine ("Informe o peso da pessoa 1");
            pessoa.peso = float.Parse (Console.ReadLine ());

            Console.WriteLine ($"O nome da pessoa é { pessoa.Nome }, seu peso é { pessoa.peso } e sua altura { pessoa.altura }, imc = { pessoa.peso / Math.Pow(pessoa.altura, 2) } ");
        }
    }
}