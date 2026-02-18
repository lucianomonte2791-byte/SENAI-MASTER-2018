using CheckPoint.Sistema.Enums;
using CheckPoint.Sistema.Models;
using CheckPoint.Sistema.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CheckPoint.Sistema.Controllers {
    public class PagesController : Controller {
        [HttpGet]
        public IActionResult Home () {
            string id = HttpContext.Session.GetString ("IdUsuario");

            if (id != null) {
                int idInt = int.Parse (id);

                UsuarioRepositorio usuarioRep = new UsuarioRepositorio ();

                UsuarioModel usuario = usuarioRep.BuscarPorId (idInt);


                string[] nomes = usuario.Nome.Split (" ");

                ViewBag.UsuarioLogado = nomes[0];
                ViewBag.UsuarioId = usuario.Id;
                ViewBag.AdminBool = usuario.Administrador;
            } else {
                ViewBag.UsuarioLogado = null;
                ViewBag.UsuarioId = null;
            }
            
            ComentarioRepositorio comentario = new ComentarioRepositorio();
            
            ViewData["ComentariosAceitos"] = comentario.ListarComentariosEspecifico(TiposComentario.Aceito.ToString());

            return View ();
        }

        [HttpGet]
        public IActionResult About () {
            string id = HttpContext.Session.GetString ("IdUsuario");

            if (id != null) {
                int idInt = int.Parse (id);

                UsuarioRepositorio usuarioRep = new UsuarioRepositorio ();

                UsuarioModel usuario = usuarioRep.BuscarPorId (idInt);

                string[] nomes = usuario.Nome.Split (" ");

                ViewBag.UsuarioLogado = nomes[0];
                ViewBag.AdminBool = usuario.Administrador;
            } else {
                ViewBag.UsuarioLogado = null;
            }
            return View ();
        }

        [HttpGet]
        public IActionResult Faq () {
            string id = HttpContext.Session.GetString ("IdUsuario");

            if (id != null) {
                int idInt = int.Parse (id);

                UsuarioRepositorio usuarioRep = new UsuarioRepositorio ();

                UsuarioModel usuario = usuarioRep.BuscarPorId (idInt);

                string[] nomes = usuario.Nome.Split (" ");

                ViewBag.UsuarioLogado = nomes[0];
                ViewBag.AdminBool = usuario.Administrador;
            } else {
                ViewBag.UsuarioLogado = null;
            }
            return View ();
        }

        [HttpGet]
        public IActionResult Contact () {
            string id = HttpContext.Session.GetString ("IdUsuario");

            if (id != null) {
                int idInt = int.Parse (id);

                UsuarioRepositorio usuarioRep = new UsuarioRepositorio ();

                UsuarioModel usuario = usuarioRep.BuscarPorId (idInt);

                string[] nomes = usuario.Nome.Split (" ");

                ViewBag.UsuarioLogado = nomes[0];
                ViewBag.AdminBool = usuario.Administrador;
            } else {
                ViewBag.UsuarioLogado = null;
            }
            return View ();
        }
    }
}