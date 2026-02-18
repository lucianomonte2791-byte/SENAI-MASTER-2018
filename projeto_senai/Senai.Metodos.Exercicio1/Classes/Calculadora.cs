namespace Senai.Metodos.ExercicioCalculadora.Classes {
    public class Calculadora {
        #region Metódos
        /// <summary>
        /// Efetua a soma de dois valores
        /// </summary>
        /// <param name="valor1"></param>
        /// <param name="valor2"></param>
        /// <returns>Retorna a soma de dois valores</returns>
        public double Somar (double valor1, double valor2) {
            return valor1 + valor2;
        }

        public double Subtrair (double valor1, double valor2){
            return valor1 - valor2;
        }

        public double Multiplicar (double valor1, double valor2){
            return valor1 * valor2;
        }

        public double Dividir (double valor1, double valor2){
            return valor1 / valor2;
        }
        #endregion
    }
}