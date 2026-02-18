namespace Senai.OO.Pizzaria.Correcao.ViewModels {
    /// <summary>
    /// Classe responsável pelas informações do Usuário
    /// Herda a Classe BaseViewModel
    /// </summary>
    public class UsuarioViewModel : BaseViewModel {
        /// <summary>
        /// Email do Usuário
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Senha do Usuário
        /// </summary>
        public string Senha { get; set; }
    }
}