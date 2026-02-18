using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using CheckPoint.Sistema.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace CheckPoint.Sistema.Controllers {
    public class EmailController : Controller {
        #region SendGrid
        // private static void Main () {
        // Execute ().Wait ();
        // }

        static async Task Execute (EmailModel email) {
            var apiKey = Environment.GetEnvironmentVariable ("Mn22Key");
            var client = new SendGridClient ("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");
            var from = new EmailAddress (email.Origem, "CheckPoint");
            var subject = email.Assunto;
            var to = new EmailAddress (email.Destino, "Ariel Paixão");
            var plainTextContent = email.Mensagem;
            var htmlContent = "<strong>and easy to do anywhere, even with C#</strong>";
            var msg = MailHelper.CreateSingleEmail (from, to, subject, plainTextContent, htmlContent);
            var response = await client.SendEmailAsync (msg);
        }
        #endregion

        [HttpPost]
        public IActionResult Enviar (IFormCollection form) {
            EmailModel email = new EmailModel ();

            email.UsuarioNome = form["usuarioNome"];
            email.Origem = "checkpoint.arielmn22@gmail.com";
            email.Destino = "arielpaixao10@gmail.com";
            email.Assunto = $"Contato - E-mail '{form["userEmail"]}'";
            email.Mensagem = $"{form["usuarioMensagem"]}";
            email.UsuarioConta = "CheckPointMn22";
            email.Senha = "CHECKPOINT123";

            Execute (email).Wait ();

            return RedirectToAction("Contact", "Pages");
        }
        // [HttpPost]
        // public void Enviar (IFormCollection form) {

        //     #region Moncatelli
        //     // try
        //     // {
        //     /* Cria a mensagem de email
        //      * ===================================================*/
        //     EmailModel email = new EmailModel();

        //     email.Origem = "checkpoint.arielmn22@gmail.com";
        //     email.Destino = "arielpaixao10@gmail.com";
        //     email.Assunto = $"Contato - Username {form["userEmail"]}";
        //     email.Mensagem = $"{form["emailMensagem"]}";
        //     email.Usuario = "CheckPointMn22";
        //     email.Senha = "CHECKPOINT123";

        //     var minhaMensagemEmail = new SendGridMessage();
        //     minhaMensagemEmail.AddTo(email.Destino);
        //     minhaMensagemEmail.SetFrom(email.Origem, form["userName"]);
        //     minhaMensagemEmail.Subject = email.Assunto;
        //     minhaMensagemEmail.PlainTextContent = email.Mensagem;
        //     /* Envia a menssasgem
        //      * ===================================================*/
        //     var credentials = new NetworkCredential(email.Usuario, email.Senha);
        //     // Cria um transporte web para enviar email
        //     var transporteWeb = new Web(credentials);
        //     // Enviar email
        //     transporteWeb.DeliverAsync(minhaMensagemEmail);
        //     // }
        //     // catch (Exception)
        //     // {
        //     //     throw;
        //     // }
        // #endregion
    }
}