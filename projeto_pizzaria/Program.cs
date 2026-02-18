using System;
using projeto_pizzaria.Classes;

namespace projeto_pizzaria {
    class Program {
        static void Main (string[] args) {

            string comando = null;
            do {
                #region Menu Principal
                //TELA INICIAL DO PROGRAMA - ESCOLHA ENTRE MENU CLIENTE E MENU PRODUTOS
                Console.Clear ();
                Console.WriteLine ("==== MENU PRINCIPAL ====");
                Console.WriteLine ("[1]. Login e Cadastro");
                Console.WriteLine ("[2]. Menu Pizzaria");
                Console.WriteLine ("[9]. Sair");
                comando = Console.ReadLine ();
                #endregion

                switch (comando) {
                    case "1":
                        //ENTRA NO MENU DE LOGIN CLIENTE
                        {
                            MenuLogin ();
                            break;
                        }
                    case "2":
                        //ENTRA NO MENU DOS PRODUTOS
                        {
                            MenuPizzaria ();
                            break;
                        }
                    default:
                        {
                            if (comando != "9") {
                                System.Console.WriteLine ("Opção Inválida!");
                            }
                            break;
                        }
                }
            } while (comando != "9");
        }

        static void MenuLogin () {
            Cliente[] clientes = new Cliente[1000];
            int quantidadeDeCadastros = 0;
            string comando2 = null;

            do {
                //MENU DO CADASTRO DOS CLIENTES
                #region MenuLogin
                Console.WriteLine ("==== MENU CLIENTE ====");
                Console.WriteLine ("[1]. Cadastrar cliente");
                Console.WriteLine ("[2]. Efetuar Login");
                Console.WriteLine ("[3]. Listar usuários");
                Console.WriteLine ("[9]. Sair");
                comando2 = Console.ReadLine ();
                #endregion

                switch (comando2) {
                    case "1":
                        {
                            Console.Clear ();
                            #region Cadastro De Clientes
                            string email = null;
                            string senha = null;
                            bool emailValido = false;
                            bool senhaValido = false;

                            if (quantidadeDeCadastros < clientes.Length) {
                                //INSTANCIANDO O CLIENTE
                                clientes[quantidadeDeCadastros] = new Cliente ();

                                //RECEBDENDO O NOME
                                System.Console.WriteLine ("Informe o seu Nome: ");
                                clientes[quantidadeDeCadastros].Nome = Console.ReadLine ();

                                //RECEBENDO O ID
                                System.Console.WriteLine ("Informe o ID: ");
                                clientes[quantidadeDeCadastros].Id = int.Parse (Console.ReadLine ());

                                //RECEBENDO A DATA DA CRIAÇÃO
                                System.Console.WriteLine ("Informe a data de criação: ");
                                clientes[quantidadeDeCadastros].DataCriacao = DateTime.Parse (Console.ReadLine ());

                                #region Recebendo e Validando EMAIL
                                //RECEBENDO O EMAIL
                                do {
                                    Console.WriteLine ("Informe o Email: ");
                                    email = Console.ReadLine ();
                                    if (email.Contains ("@") && email.Contains (".")) {
                                        emailValido = true;
                                        clientes[quantidadeDeCadastros].Email = email;
                                        break;
                                    } else {
                                        System.Console.WriteLine ("Opção Inválida!");
                                    }
                                } while (!emailValido);
                                #endregion

                                #region Recebendo e Validando SENHA
                                do {
                                    //RECEBENDO SENHA
                                    Console.WriteLine ("Informe a senha: ");
                                    senha = Console.ReadLine ();

                                    if (senha.Length >= 6) {
                                        clientes[quantidadeDeCadastros].Senha = senha;
                                        System.Console.WriteLine ("---Cliente Cadastrado!---");
                                        break;
                                    } else {
                                        System.Console.WriteLine ("Senha Inválida!");
                                    }
                                } while (!senhaValido);
                                #endregion

                            } else {
                                System.Console.WriteLine ("Erro. Quantidade máxima de usuários cadastrados!");
                            }
                            //INCREMENTA A QUANTIDADE
                            quantidadeDeCadastros++;
                            #endregion
                            break;
                        }

                    case "2":
                        {
                            bool encontrado = false;
                            Console.Clear ();
                            //EFETUANDO LOGIN
                            #region Efetuando Login
                            do {
                                System.Console.WriteLine ("Insira o e-mail: ");
                                string emailAcesso = Console.ReadLine ();

                                System.Console.WriteLine ("Insira a senha: ");
                                string senhaAcesso = Console.ReadLine ();

                                foreach (Cliente item in clientes) {
                                    if (item != null) {
                                        if (item.Email == emailAcesso && item.Senha == senhaAcesso) {
                                            System.Console.WriteLine ("Acesso Liberado");
                                            encontrado = true;
                                            MenuPizzaria ();
                                            break;
                                        } else {
                                            System.Console.WriteLine ("Acesso Negado");
                                        }
                                    }
                                }
                            } while (encontrado == false);
                            #endregion
                            break;
                        }

                    case "3":
                        Console.Clear ();
                        #region Listando Usuários
                        //FAZ A LISTA DOS USUARIOS CADASTRADOS
                        foreach (Cliente item in clientes) {

                            if (item != null) {
                                System.Console.WriteLine ($"{item.Id} - {item.Nome} - {item.Email}");
                            }
                        }
                        #endregion
                        break;

                    default:
                        {
                            if (comando2 != "9") {
                                System.Console.WriteLine ("Opção Inválida!");
                            }
                            break;
                        }
                }
            } while (comando2 != "9");

        }

        static void MenuPizzaria () {
            Produto[] produtos = new Produto[10000];
            int quantidadeDeCadastros = 0;
            string comando3 = null;

            do {
                //MENU ADMINISTRA PRODUTOS DA PIZZARIA    
                #region MenuProduto
                Console.WriteLine ("==== MENU PRODUTO ====");
                Console.WriteLine ("[1]. Cadastrar produto");
                Console.WriteLine ("[2]. Listar produtos");
                Console.WriteLine ("[3]. Exibir total");
                Console.WriteLine ("[4]. Alterar preço");
                Console.WriteLine ("[5]. Exibir o maior e o menor preço");
                Console.WriteLine ("[9]. Sair");
                comando3 = Console.ReadLine ();
                #endregion

                switch (comando3) {
                    case "1":
                        {
                            Console.Clear ();
                            #region Cadastro de Produtos
                            //INSTANCIANDO O PRODUTO
                            produtos[quantidadeDeCadastros] = new Produto ();

                            //RECEBDENDO ID
                            System.Console.WriteLine ("Informe o ID do produto: ");
                            produtos[quantidadeDeCadastros].Id = int.Parse (Console.ReadLine ());

                            //RECEBDENDO NOME
                            System.Console.WriteLine ("Informe o nome do produto: ");
                            produtos[quantidadeDeCadastros].Nome = Console.ReadLine ();

                            //RECEBDENDO DESCRIÇÃO
                            System.Console.WriteLine ("Informe a descrição do produto: ");
                            produtos[quantidadeDeCadastros].Descricao = Console.ReadLine ();

                            //RECEBDENDO PRECO
                            System.Console.WriteLine ("Informe o preço do produto: ");
                            produtos[quantidadeDeCadastros].Preco = double.Parse (Console.ReadLine ());

                            //RECEBDENDO PRECO
                            System.Console.WriteLine ("Informe a categoria - Bebida ou Pizza: ");
                            produtos[quantidadeDeCadastros].Categoria = Console.ReadLine ();

                            //RECEBENDO A DATA DA CRIAÇÃO
                            System.Console.WriteLine ("Informe a data de criação: ");
                            produtos[quantidadeDeCadastros].DataCriacao = DateTime.Parse (Console.ReadLine ());
                            #endregion
                            //INCREMENTA A QUANTIDADE
                            quantidadeDeCadastros++;
                            break;
                        }

                    case "2":
                        {
                            //PROCURA OS PRODUTOS LISTADOS NO BANCO DE DADOS
                            bool encontrado = false;
                            #region Listar Produtos
                            Console.Clear ();

                            do {
                                System.Console.WriteLine ("Insira ID do produto: ");
                                int IDAcesso = int.Parse (Console.ReadLine ());

                                foreach (Produto item in produtos) {
                                    if (item != null) {
                                        if (item.Id == IDAcesso) {
                                            encontrado = true;
                                            System.Console.WriteLine ($@"
                                            Id: {item.Id} 
                                            Produto: {item.Nome} 
                                            Descrição: {item.Descricao} 
                                            Categoria: {item.Categoria} 
                                            Data: {item.DataCriacao}");
                                            break;
                                        } else {
                                            System.Console.WriteLine ("Produto não encontrado");
                                        }
                                    }
                                }
                                #endregion
                            } while (encontrado == false);
                            break;
                        }
                    case "3":
                        {
                            //MOSTRA O VALOR TOTAL EM REAIS DO ESTOQUE DA PIZZARIA
                            #region ExibirTotal
                            double totalEstoque = 0;
                            foreach (Produto item in produtos) {
                                if (item == null) {
                                    break;
                                }
                                totalEstoque = totalEstoque + item.Preco;
                            }
                            System.Console.WriteLine ($"Total dos valores em estoque é {totalEstoque}");
                            #endregion
                            break;
                        }

                    case "4":
                        {
                            //PERMITE A ALTERAÇÃO DOS PREÇOS DOS PRODUTOS
                            #region AlterarPreço
                            bool encontrado = false;
                            Console.Clear ();

                            do {
                                System.Console.WriteLine ("Insira ID do produto a ser reajustado: ");
                                int IDAcesso = int.Parse (Console.ReadLine ());

                                foreach (Produto item in produtos) {
                                    if (item != null) {
                                        if (item.Id == IDAcesso) {
                                            encontrado = true;
                                            System.Console.WriteLine ($@"
                                            Id: {item.Id} 
                                            Produto: {item.Nome} 
                                            Descrição: {item.Descricao} 
                                            Categoria: {item.Categoria} 
                                            Data: {item.DataCriacao}
                                            Preço: {item.Preco}");

                                            System.Console.WriteLine ("Novo valor do produto: ");
                                            item.Preco = double.Parse (Console.ReadLine ());

                                            System.Console.WriteLine ("---Valor alterado!---");

                                            break;
                                        } else {
                                            System.Console.WriteLine ("Produto não encontrado");
                                        }
                                    }
                                }
                                #endregion
                            } while (encontrado == false);
                            break;
                        }

                    case "5":
                        {
                            //PERMITE ACHAR O PRODUTO DE MAIOR E MENOR VALOR
                            #region MaiorMenor
                            double maior = 0;
                            int Idmaior = 0;
                            double menor = 9999;
                            int Idmenor = 0;

                            foreach (Produto item in produtos) {

                                if (item == null) {
                                
                                System.Console.WriteLine ($@"
                                            Produto de maior valor é
                                            Id: {produtos[Idmaior].Id} 
                                            Produto: {produtos[Idmaior].Nome} 
                                            Descrição: {produtos[Idmaior].Descricao} 
                                            Categoria: {produtos[Idmaior].Categoria} 
                                            Data: {produtos[Idmaior].DataCriacao}
                                            Preço: {produtos[Idmaior].Preco}");

                                System.Console.WriteLine ($@"
                                            Produto de menor valor é
                                            Id: {produtos[Idmenor].Id} 
                                            Produto: {produtos[Idmenor].Nome} 
                                            Descrição: {produtos[Idmenor].Descricao} 
                                            Categoria: {produtos[Idmenor].Categoria} 
                                            Data: {produtos[Idmenor].DataCriacao}
                                            Preço: {produtos[Idmenor].Preco}");
                                            break;
                                }
                                else{
                                    if (maior <= item.Preco) {
                                        maior = item.Preco;
                                        Idmaior = item.Id;
                                    }
                                    if (menor >= item.Preco) {
                                        menor = item.Preco;
                                        Idmenor = item.Id;
                                    }
                                }
                            }
                            #endregion
                        break;
                        }
                    default:
                        {
                            if (comando3 != "9") {
                             System.Console.WriteLine ("Opção Inválida!");
                            }
                            break;
                        }
                }
            } while (comando3 != "9");
        }
    }
}