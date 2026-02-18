using System;
using System.IO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Senai.Transacoes.Mvc.Web.Models;

namespace Senai.Transacoes.Mvc.Web.Controllers {
    public class TransacoesController : Controller {
        /// <summary>
        /// Abre a tela para efetuar a transação
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult EfetuarTransacao () {
            return View ();
        }

        [HttpPost]
        public ActionResult EfetuarTransacao (IFormCollection form) {
            TransacoesModel transacoesModel = new TransacoesModel ();

            transacoesModel.Tipo = form["tipo"];
            transacoesModel.Descricao = form["descricao"];
            transacoesModel.Valor = float.Parse (form["valor"]);
            transacoesModel.DataTransacao = DateTime.Parse (form["dataTransacao"]);

            using (StreamWriter sw = new StreamWriter ("transacoes.csv", true)) {
                sw.WriteLine ($"{transacoesModel.Tipo};{transacoesModel.Descricao};{transacoesModel.Valor};{transacoesModel.DataTransacao}");
            }

            ViewBag.Mensagem = "Transação Efetuada!";

            return View ();
        }
    }
}