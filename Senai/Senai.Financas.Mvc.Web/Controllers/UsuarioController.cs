using System;
using System.IO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Senai.Financas.Mvc.Web.Models;

namespace Senai.Financas.Mvc.Web.Controllers {
    public class UsuarioController : Controller {
        [HttpGet]
        /// <summary>
        /// Abre a tela de cadastro 
        /// </summary>
        public ActionResult Cadastro () {
            return View ();
        }

        [HttpPost]
        public ActionResult Cadastro (IFormCollection form) {
            UsuarioModel usuarioModel = new UsuarioModel ();

            usuarioModel.Nome = form["nome"];
            usuarioModel.Email = form["email"];
            usuarioModel.DataNascimento = DateTime.Parse (form["dataNascimento"]);

            using (StreamWriter sw = new StreamWriter ("usuarios.csv", true)) {
                sw.WriteLine ($@"{usuarioModel.Nome};{usuarioModel.Email};{usuarioModel.Senha}
                ;{usuarioModel.DataNascimento}");
            }

            ViewBag.Mensagem = "Usuario Cadastrado";

            return View ();
        }
    }
}