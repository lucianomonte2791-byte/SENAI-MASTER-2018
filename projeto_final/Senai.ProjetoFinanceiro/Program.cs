using System;
using Senai.ProjetoFinanceiro.Classes;

namespace Senai.ProjetoFinanceiro {
    class Program {
        static Usuario[] usuarios = new Usuario[0];
        static void Main (string[] args) {

            do {
                //CRIANDO MENU 
                System.Console.WriteLine (@"
                    =============== MENU ===============
                    1 - Cadastrar Funcionário
                    2 - Folha de Pagamento
                    3 - Exibir total de custos brutos
                    4 - Aumento de salário
                    5 - Exibir total de custos líquido da folha");
                int opcao = int.Parse (Console.ReadLine ());

                switch (opcao) {
                    case 1:
                        {
                            //RECEBENDO A QUANT. DE CADASTROS
                            System.Console.WriteLine ("Insira a quantidade de cadastros que deseja realizar: ");
                            int quantidade = int.Parse (Console.ReadLine ());
                            Usuario[] usuarios = new Usuario[quantidade];

                            for (int i = 0; i < usuarios.Length; i++) {
                                //INSTANCIANDO O USUÁRIO
                                usuarios[i] = new Usuario ();

                                //RECEBENDO O NOME 
                                System.Console.WriteLine ("Insira o nome do funcionário: ");
                                usuarios[i].Nome = Console.ReadLine ();

                                //RECEBENDO O SALÁRIO
                                System.Console.WriteLine ("Insira o salário do funcionário: ");
                                usuarios[i].salario = float.Parse (Console.ReadLine ());

                                //EXIBINDO CADASTRO
                                System.Console.WriteLine ($@"
                            ------------Cadastro realizado com sucesso!------------ 
                            NOME: {usuarios[i].Nome}, SALÁRIO: {usuarios[i].salario}, ÍNDICE DO FUNCIONÁRIO: {i}");
                            }
                            break;
                        }

                    case 2:
                        {
                            int indice = 0;
                            System.Console.WriteLine("Insira o índice do funcionário: ");
                            indice = int.Parse(Console.ReadLine());

                            break;
                        }

                    default:
                        {
                            System.Console.WriteLine ("Opção Inválida!");
                            break;
                        }
                }
            }
            while (true);

        }
    }
}