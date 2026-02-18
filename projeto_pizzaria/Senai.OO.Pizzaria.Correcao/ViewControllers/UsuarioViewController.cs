using System;
using System.Collections.Generic;
using Senai.OO.Pizzaria.Correcao.Repositorio;
using Senai.OO.Pizzaria.Correcao.Util;
using Senai.OO.Pizzaria.Correcao.ViewModels;

namespace Senai.OO.Pizzaria.Correcao.ViewControllers
{
    public class UsuarioViewController
    {
        public static void CadastrarUsuario()
        {
            string email, nome, senha;

            do
            {
                System.Console.WriteLine("Informe seu nome");
                nome = Console.ReadLine();

                if (string.IsNullOrEmpty(nome))
                {
                    System.Console.WriteLine("Nome inválido");
                }

            } while (string.IsNullOrEmpty(nome));

            do
            {
                System.Console.WriteLine("informe seu email");
                email = Console.ReadLine();

                if (!ValidacaoUtil.ValidarEmail(email))
                {
                    System.Console.WriteLine("Email inválido");
                }
            } while (!ValidacaoUtil.ValidarEmail(email));

            do
            {
                System.Console.WriteLine("Informe a senha");
                senha = Console.ReadLine();

                if (!ValidacaoUtil.ValidarSenha(senha))
                {
                    System.Console.WriteLine("Senha inválida");
                }

            } while (!ValidacaoUtil.ValidarSenha(senha));

            #region Controller
            //Cria um objeto do Tipo UsuarioViewModel
            UsuarioViewModel usuarioViewModel = new UsuarioViewModel();
            //Atribui os valores as propriedades
            usuarioViewModel.Nome = nome;
            usuarioViewModel.Email = email;
            usuarioViewModel.Senha = senha;

            //Criar um objeto do tipo UsuarioRepositorio
            UsuarioRepositorio usuarioRepositorio = new UsuarioRepositorio();
            //Insere um novo usuário
            usuarioRepositorio.Inserir(usuarioViewModel);

            //Mostra a mensagem ao usuário
            System.Console.WriteLine("Usuário cadastrado!");
            #endregion
        }

        public static void Listar()
        {
            //Crio um objeto do tipo UsuarioRepositorio
            UsuarioRepositorio usuarioRepositorio = new UsuarioRepositorio();

            //Retorna a lista de usuários cadastrados
            List<UsuarioViewModel> lsUsuarios = usuarioRepositorio.Listar();

            //Percorre a lista de usuários retorna
            foreach (UsuarioViewModel item in lsUsuarios)
            {
                //Mostra na tela os dados do usuário
                System.Console.WriteLine($"{item.Id} - {item.Nome} - {item.Email}");
            }
        }

        public static UsuarioViewModel Logar()
        {
            string email, senha;

            #region View
            do
            {
                System.Console.WriteLine("informe seu email");
                email = Console.ReadLine();

                if (!ValidacaoUtil.ValidarEmail(email))
                {
                    System.Console.WriteLine("Email inválido");
                }
            } while (!ValidacaoUtil.ValidarEmail(email));

            do
            {
                System.Console.WriteLine("Informe a senha");
                senha = Console.ReadLine();

                if (!ValidacaoUtil.ValidarSenha(senha))
                {
                    System.Console.WriteLine("Senha inválida");
                }

            } while (!ValidacaoUtil.ValidarSenha(senha));
            #endregion

            #region Controller
            //Cria o objeto do tipo UsuarioRepositorio
            UsuarioRepositorio usuarioRepositorio = new UsuarioRepositorio();
            //Valida o email e senha do Usuário
            UsuarioViewModel usuario = usuarioRepositorio.Login(email, senha);

            //Verifica se o e-mail ou senha estão corretos
            if(usuario != null){
                //Retorna o usuario
                return usuario;
            }else{
                //Se não existir mostra a mensagem e retorna null
                System.Console.WriteLine("E-mail ou senha inválidos!");
                return null;
            }

            #endregion
        
        
        }

    }
}