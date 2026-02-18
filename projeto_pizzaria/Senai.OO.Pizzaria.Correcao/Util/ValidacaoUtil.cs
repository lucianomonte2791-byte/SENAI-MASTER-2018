namespace Senai.OO.Pizzaria.Correcao.Util
{
    /// <summary>
    /// Classe responsável pelas validações do sistema
    /// </summary>
    public static class ValidacaoUtil
    {
        /// <summary>
        /// Metódo responsável por validar o e-mail
        /// </summary>
        /// <param name="Email">Email a ser validado</param>
        /// <returns>Retorna true para e-mail válido e false para e-mail inválido</returns>
        public static bool ValidarEmail(string email){
            if(email.Contains("@") && email.Contains(".")){
                return true;
            }
            return false;
        }

        /// <summary>
        /// Valida senha informada
        /// </summary>
        /// <param name="senha">Senha passada</param>
        /// <returns>Retorna true se a senha for válida e false se for inválida</returns>
        public static bool ValidarSenha(string senha){
            //Verifica se a senha passada é maior ou igual a 6 caracteres
            if(senha.Length >= 6){
                return true;
            }
            return false;
        }

        /// <summary>
        /// Valida a categoria informada
        /// </summary>
        /// <param name="categoria">Categoria deve ser pizza ou bebida</param>
        /// <returns>Retorna true caso a categoria seja Pizza/Bebida e false caso não seja</returns>
        public static bool ValidarCategoria(string categoria){
            if(categoria.ToLower() == "pizza" || categoria.ToLower() == "bebida"){
                return true;
            }
            return false;
        }
    }
}