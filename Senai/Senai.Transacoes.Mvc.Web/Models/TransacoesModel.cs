using System;

namespace Senai.Transacoes.Mvc.Web.Models
{
    public class TransacoesModel
    {
        public string Tipo { get; set; }
        public string Descricao { get; set; }
        public float Valor { get; set; }
        public DateTime DataTransacao { get; set; }

    }
}