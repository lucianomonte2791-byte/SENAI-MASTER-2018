using CheckPoint.Sistema.Interfaces;
using CheckPoint.Sistema.Models;
using CheckPoint.Sistema.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CheckPoint.Sistema.Controllers {
    public class UsuarioController : Controller {
        public IUsuario UsuarioRepositorio { get; set; }

        public UsuarioController () {
            UsuarioRepositorio = new UsuarioRepositorio ();
        }

        [HttpGet]
        public IActionResult Cadastrar () {
            string id = HttpContext.Session.GetString ("IdUsuario");

            if (id != null) {
                int idInt = int.Parse (id);

                UsuarioRepositorio usuarioRep = new UsuarioRepositorio ();

                UsuarioModel usuario = usuarioRep.BuscarPorId (idInt);

                // ViewBag.UsuarioId = usuario.Id;
                ViewBag.UsuarioLogado = usuario.Nome;
                ViewBag.AdminBool = usuario.Administrador;
            } else {
                ViewBag.UsuarioLogado = null;
                ViewBag.UsuarioId = null;
            }
            return View ();
        }

        [HttpPost]
        public IActionResult Cadastrar (IFormCollection form) {

            switch (UsuarioRepositorio.ValidaUsuario (form)) {
                case 0:
                    bool admin;

                    if (form["tipo"] == "true")
                    {
                        admin = true;
                    } else {
                        admin = false;
                    }

                    UsuarioModel usuario = new UsuarioModel (
                        nome: form["nome"],
                        email: form["email"],
                        senha: form["senha"],
                        admin: admin
                    );

                    UsuarioRepositorio.Cadastrar (usuario);

                    TempData["Mensagem"] = "Usuario cadastrado com sucesso!";
                    break;

                case 1:
                    TempData["Mensagem"] = "O campo nome não pode estar vazio.";
                    break;

                case 2:
                    TempData["Mensagem"] = "O e-mail informado já foi cadastrado em nosso sistema.";
                    break;

                case 3:
                    TempData["Mensagem"] = "As senhas informadas não coincidem.";
                    break;

                case 4:
                    TempData["Mensagem"] = "A senha informada deve possuir pelo menos 6 caractéres.";
                    break;

                default:
                    TempData["Mensagem"] = "Desculpe, houve um erro, tente novamente mais tarde.";
                    break;
            }

            return RedirectToAction ("Login");
        }

        [HttpGet]
        public IActionResult Login () {
            string id = HttpContext.Session.GetString ("IdUsuario");

            if (id != null) {
                TempData["Mensagem"] = "Saia da sessão atual para realizar outro login.";

                return RedirectToAction("Cadastrar");

            } else {
                ViewBag.UsuarioLogado = null;
                ViewBag.UsuarioId = null;
            }

            return View ();
        }

        [HttpPost]
        public IActionResult Login (IFormCollection form) {
            UsuarioModel usuario = UsuarioRepositorio.Login (form["email"], form["senha"]);

            if (usuario != null) {
                string[] nomes = usuario.Nome.Split (" ");
                //Armazena objeto usuário na session
                HttpContext.Session.SetString ("IdUsuario", usuario.Id.ToString ());

                return RedirectToAction ("Home", "Pages");
            } else {
                ViewBag.Mensagem = "E-mail ou senha incorretos.";
                return View ();
            }
        }

        [HttpGet]
        public IActionResult Deslogar () {
            HttpContext.Session.Clear ();

            return RedirectToAction ("Home", "Pages");
        }

    }
}