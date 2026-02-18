using System;
using System.Collections.Generic;
using Senai.OO.Pizzaria.Correcao.Repositorio;
using Senai.OO.Pizzaria.Correcao.Util;
using Senai.OO.Pizzaria.Correcao.ViewControllers;
using Senai.OO.Pizzaria.Correcao.ViewModels;

namespace Senai.OO.Pizzaria.Correcao
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcaoDeslogado = 0, opcaoLogado = 0;

            do
            {
                MenuUtil.MenuDeslogado();

                opcaoDeslogado = int.Parse(Console.ReadLine());

                switch (opcaoDeslogado)
                {
                    case 1:{
                        UsuarioViewController.CadastrarUsuario();
                        break;
                    }
                    case 2:{
                        //Vai para a tela de login e retorna o usuário caso válido
                        UsuarioViewModel usuarioViewModel = UsuarioViewController.Logar();

                        if(usuarioViewModel != null){
                            //Mostra mensagem de boas vindas
                            System.Console.WriteLine("Seja Bem Vindo!" + usuarioViewModel.Nome);

                            do
                            {
                                //Mostra menu de usuário logado
                                MenuUtil.MenuLogado();
                                //Aguarda opção do usuário
                                opcaoLogado = int.Parse(Console.ReadLine());
                                
                                //Escolhe a opção do usuário
                                switch (opcaoLogado)
                                {
                                    case 0:{
                                        System.Console.WriteLine("Tchau");
                                        break;
                                    }
                                    case 1:{
                                        ProdutoViewController.CadastarProduto();
                                        break;
                                    }
                                    case 2:{
                                        ProdutoViewController.ListarProdutos();
                                        break;
                                    }
                                    default:{
                                        System.Console.WriteLine("Opção Inválida!");
                                        break;
                                    }
                                }
                            
                            //Fica no laço enquanto opcao for diferente de 0
                            } while (opcaoLogado != 0);
                        }

                        break;
                    }
                    case 3:{
                        UsuarioViewController.Listar();
                        break;
                    }
                    case 0:{
                        System.Console.WriteLine("Tchau");
                        break;
                    }
                    default:{
                        System.Console.WriteLine("Opção inválida!");
                        break;
                    }
                }
            } while (opcaoDeslogado != 0);





            UsuarioViewController.CadastrarUsuario();
            UsuarioViewController.Listar();
        }
    }
}
