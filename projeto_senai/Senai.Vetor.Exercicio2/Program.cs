using System;
using Senai.Vetor.Exercicio2.Classes;

namespace Senai.Vetor.Exercicio2
{
    class Program
    {
        static void Main(string[] args)
        {
            //CRIANDO VETOR
            Usuario[] usuarios = new Usuario[10];
            int cont = 0;
            int contExibir = 0;

            System.Console.WriteLine(@"
            ============MENU============
            1 - CADASTRAR NOVO USUÁRIO
            2 - LISTAR TODOS OS USUÁRIOS
            3 - ACESSAR SISTEMA");
            
            int opcao = int.Parse(Console.ReadLine());
            switch (opcao)
            {
                case 1:{
                    for (int i = 0; i < usuarios.Length; i++){
                    //INSTANCIANDO O USUÁRIO
                    usuarios[i] = new Usuario();

                    //RECEBENDO DADOS DO USUÁRIO
                    System.Console.WriteLine("Insira o nome do usuário: ");
                    usuarios[i].Nome = Console.ReadLine();

                    System.Console.WriteLine("Insira o e-mail do usuário: ");
                    usuarios[i].Email = Console.ReadLine();

                    System.Console.WriteLine("Insira a senha: ");
                    usuarios[i].Senha = int.Parse(Console.ReadLine());

                    
                    }
                    break;
                } 
                
                case 2:{
                    //EXIBINDO CADASTROS
                    for (int i = usuarios.Length; i < 0; i++)
                    {
                        System.Console.WriteLine($" {i + 1}º {usuarios[i].Nome}, {usuarios[i].Email}");

                    }
                    break;
                }
                default: break;
            }

        }
    }
}
