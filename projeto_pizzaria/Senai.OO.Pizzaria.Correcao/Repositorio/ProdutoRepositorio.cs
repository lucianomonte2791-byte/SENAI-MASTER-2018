using System;
using System.Collections.Generic;
using Senai.OO.Pizzaria.Correcao.ViewModels;

namespace Senai.OO.Pizzaria.Correcao.Repositorio
{

    /// <summary>
    /// Classe responsável pela gravação e leitura dos dados do produto
    /// </summary>
    public class ProdutoRepositorio
    {
        //Cria um objeto do tipo List<ProdutoViewModel>
        static List<ProdutoViewModel> lsProdutos = new List<ProdutoViewModel>();

        /// <summary>
        /// Insere um novo produto
        /// </summary>
        /// <param name="produto">Dados do Produto</param>
        /// <returns>Retorna o produto atualizado</returns>
        public ProdutoViewModel Inserir(ProdutoViewModel produto){
            //Atribui ao Id a quantidade de itens da lista + 1
            produto.Id = lsProdutos.Count + 1;
            //Atribui a Data de Criação ao objeto
            produto.DataCriacao = DateTime.Now;
            //Adiciona o produto na lista
            lsProdutos.Add(produto);
            //Retorna o produto atualizado  
            return produto;
        }

        public List<ProdutoViewModel> Listar(){
            return lsProdutos;
        }

        /// <summary>
        /// Retorna um produto pelo seu Id
        /// </summary>
        /// <param name="id">Id do produto</param>
        /// <returns>Retorna um produto</returns>
        public ProdutoViewModel BuscarPorId(int id){
            foreach (ProdutoViewModel item in lsProdutos)
            {
                if(item.Id == id){
                    return item;
                }
            }

            return null;
        }
    }
}