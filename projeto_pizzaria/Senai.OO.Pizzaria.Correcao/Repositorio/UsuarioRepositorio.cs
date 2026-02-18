using System;
using System.Collections.Generic;
using Senai.OO.Pizzaria.Correcao.ViewModels;

namespace Senai.OO.Pizzaria.Correcao.Repositorio {
    /// <summary>
    /// Classes responsável pela leitura e gravação dos dados
    /// referentes ao usuário
    /// </summary>
    public class UsuarioRepositorio {
        //Criação do objeto List<UsuarioViewModel> que faz parte do
        //namespace System.Collection.Generic
        static List<UsuarioViewModel> lsUsuarios = new List<UsuarioViewModel> ();

        /// <summary>
        /// Metódo para inserir um novo usuário
        /// </summary>
        /// <param name="usuario">Objeto UsuarioViewModel(nome, email, senha)</param>
        /// <returns>Retorna um UsuarioViewModel atualizado</returns>
        public UsuarioViewModel Inserir (UsuarioViewModel usuario) {
            //Atribui um valor ao Id, verifica a quantidade de itens na 
            //lista e soma 1
            usuario.Id = lsUsuarios.Count + 1;
            //Atribui a Data e Hora Atual do sistema
            usuario.DataCriacao = DateTime.Now;
            //Adiciona o usuário a List
            lsUsuarios.Add (usuario);
            //Retorna o usuário
            return usuario;
        }

        /// <summary>
        /// Lista todos os usuários
        /// </summary>
        /// <returns>Retorna um List<UsuarioViewModel></returns>
        public List<UsuarioViewModel> Listar () {
            return lsUsuarios;
        }

        public UsuarioViewModel Login (string email, string senha) {
            foreach (UsuarioViewModel item in lsUsuarios) {
                if (item.Email == email && item.Senha == senha) {
                    return item;
                }
            }
            return null;
        }
    }
}