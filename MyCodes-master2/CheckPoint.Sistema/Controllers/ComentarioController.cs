using System;
using CheckPoint.Sistema.Enums;
using CheckPoint.Sistema.Interfaces;
using CheckPoint.Sistema.Models;
using CheckPoint.Sistema.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CheckPoint.Sistema.Controllers {
    public class ComentarioController : Controller {
        private IComentario ComentarioRepositorio { get; set; }
        public ComentarioController () {
            ComentarioRepositorio = new ComentarioRepositorio ();
        }

        [HttpPost]
        public IActionResult Cadastrar (IFormCollection form) {
            UsuarioRepositorio usuarioRep = new UsuarioRepositorio();

            UsuarioModel usuario = usuarioRep.BuscarPorId(int.Parse(form["id"]));

            ComentarioModel comentarioModel = new ComentarioModel (
                //obter e armazenar o usuario da session
                usuario: usuario,
                msg: form["comentario"],
                data: DateTime.Now,
                status: TiposComentario.EmEspera.ToString(),
                nota: int.Parse(form["avaliacao"])
            );

            ComentarioRepositorio.Cadastrar (comentarioModel);

            TempData["Mensagem"] = "Comentário efetuado com sucesso!";

            // return RedirectToAction("Home#commentMessage", "Pages");
            return RedirectToAction ("Home", "Pages");
        }

        [HttpGet]
        public IActionResult Gerenciar () {
            UsuarioRepositorio usuarioRep = new UsuarioRepositorio ();

            if (HttpContext.Session.GetString ("IdUsuario") != null) {
                int id = int.Parse (HttpContext.Session.GetString ("IdUsuario"));

                UsuarioModel usuario = usuarioRep.BuscarPorId (id);

                if (usuario.Administrador) {

                    ComentarioRepositorio comentarioRep = new ComentarioRepositorio();

                    /// <summary>
                    /// Retorna somente os comentários com status igual ao passado pelo parâmetro.
                    /// </summary>
                    /// <returns></returns>
                    ViewData["ComentariosEmEspera"] = comentarioRep.ListarComentariosEspecifico(TiposComentario.EmEspera.ToString());

                    return View ();
                } else {
                    return RedirectToAction ("Home", "Pages");
                }
            } else {
                return RedirectToAction ("Login", "Usuario");
            }

        }

        [HttpPost]
        public IActionResult Gerenciar (IFormCollection form) {
            int CommentId = int.Parse (form["commentId"]);

            ComentarioRepositorio comentarioRep = new ComentarioRepositorio ();

            ComentarioModel comentarioModel = comentarioRep.BuscarPorId (CommentId);

            if (form["choice"] == "aceito") {
                comentarioRep.Editar (TiposComentario.Aceito.ToString (), comentarioModel);
            } else {
                if (form["choice"] == "recusado") {
                    comentarioRep.Editar (TiposComentario.Recusado.ToString (), comentarioModel);
                } else {
                    ViewBag.Mensagem = "Opção inválida!";
                    return View ();
                }
            }

            ViewBag.Mensagem = $"Status do comentário de Id '{comentarioModel.Id}' foi alterado com sucesso!";

            return RedirectToAction("Gerenciar");
        }
    }
}