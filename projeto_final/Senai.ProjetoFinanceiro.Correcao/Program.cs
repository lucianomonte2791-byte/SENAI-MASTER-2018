using System;
using Senai.ProjetoFinanceiro.Correcao.Classes;

namespace Senai.ProjetoFinanceiro.Correcao
{
    class Program
    {
        static void Main(string[] args)
        {
            //CRIANDO VETOR
            Funcionario[] funcionarios = new Funcionario[1000];
            string comando = null;
        
            do
            {
                System.Console.WriteLine("[1]. Cadastrar Funcionário");
                System.Console.WriteLine("[2]. Folha de Pagamento");
                System.Console.WriteLine("[3]. Total de custo bruto da folha");
                System.Console.WriteLine("[4]. Aumento de Salário ");
                System.Console.WriteLine("[5]. Exibir total de Custos Líquido da Folha");
                System.Console.WriteLine("[0]. Sair");
                comando = Console.ReadLine();
            } while (comando != "0");
        }

    }
}
