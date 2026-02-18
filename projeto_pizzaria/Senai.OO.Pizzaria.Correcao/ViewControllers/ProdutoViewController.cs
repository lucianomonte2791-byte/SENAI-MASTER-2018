using System;
using System.Collections.Generic;
using Senai.OO.Pizzaria.Correcao.Repositorio;
using Senai.OO.Pizzaria.Correcao.Util;
using Senai.OO.Pizzaria.Correcao.ViewModels;

namespace Senai.OO.Pizzaria.Correcao.ViewControllers
{
    public class ProdutoViewController
    {
        static ProdutoRepositorio produtoRepositorio = new ProdutoRepositorio();

        public static void CadastarProduto()
        {
            string nome, descricao, preco, categoria;

            #region View
            do
            {
                System.Console.WriteLine("Informe o nome do produto");
                nome = Console.ReadLine();

                if (string.IsNullOrEmpty(nome))
                {
                    System.Console.WriteLine("Nome do produto inválido");
                }
            } while (string.IsNullOrEmpty(nome));

            do
            {
                System.Console.WriteLine("Informe a descrição do produto");
                descricao = Console.ReadLine();

                if (string.IsNullOrEmpty(descricao))
                {
                    System.Console.WriteLine("Descrição Inválida");
                }
            } while (string.IsNullOrEmpty(descricao));

            do
            {
                System.Console.WriteLine("Informe o preço do produto");
                preco = Console.ReadLine();

                if (string.IsNullOrEmpty(preco))
                {
                    System.Console.WriteLine("Preço Inválido");
                }
            } while (string.IsNullOrEmpty(preco));

            do
            {
                System.Console.WriteLine("Informe a categoria do produto");
                categoria = Console.ReadLine();

                if (!ValidacaoUtil.ValidarCategoria(categoria))
                {
                    System.Console.WriteLine("Categoria Inválida");
                }
            } while (!ValidacaoUtil.ValidarCategoria(categoria));
            #endregion

            #region Controller
            //Cria o objeto ProdutoViewModel
            ProdutoViewModel produtoViewModel = new ProdutoViewModel();
            //Atribui os valores ao objeto produtoViewModel
            produtoViewModel.Nome = nome;
            produtoViewModel.Descricao = descricao;
            produtoViewModel.Preco = decimal.Parse(preco);
            produtoViewModel.Categoria = categoria;

            //Insere o produto atráves do Repositorio
            produtoRepositorio.Inserir(produtoViewModel);

            //
            System.Console.WriteLine("Produto Cadastrado!");
            #endregion







        }

        public static void ListarProdutos()
        {
            List<ProdutoViewModel> lsProdutos = produtoRepositorio.Listar();

            foreach (ProdutoViewModel item in lsProdutos)
            {
                System.Console.WriteLine($"{item.Id} - {item.Nome} - R$ {item.Preco.ToString("N2")}");
            }

            //Usuário informa o Id do Produto
            System.Console.WriteLine("Informe o Id do produto para mais informações ou 0 para sair");

            int idProduto = 0;

            do
            {
                idProduto = int.Parse(Console.ReadLine());

                if (idProduto == 0)
                {
                    break;
                }

                //Declara um objeto ProdutoViewModel e busca o objeto pelo Id
                ProdutoViewModel produtoViewModel = produtoRepositorio.BuscarPorId(idProduto);

                //Verifica se o produto existe
                if (produtoViewModel != null)
                {
                    //Caso exista mostra todos os dados do produto
                    System.Console.WriteLine($@"
                    Id: {produtoViewModel.Id} 
                    Nome: {produtoViewModel.Nome} 
                    Descrição: {produtoViewModel.Descricao} 
                    Preço: {produtoViewModel.Preco.ToString("c")} 
                    Categoria: {produtoViewModel.Categoria}");
                }
                //Caso não exista informa ao usuário
                else{
                    System.Console.WriteLine("Produto não encontrado!");
                }

            } while (idProduto != 0);
        }




    }
}