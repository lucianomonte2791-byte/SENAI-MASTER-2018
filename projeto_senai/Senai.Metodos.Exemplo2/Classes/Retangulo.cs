namespace Senai.Metodos.Exercicio1.Classes {
    public class Retangulo {
        public float LadoA;
        public float LadoB;

        #region Metodos
        public float CalcularArea () {
            float area = (float) (LadoA * LadoB);
            return area;
        }

        public float CalcularPerimetro () {
            float perimetro = (float) (LadoA + LadoB + LadoA + LadoB);
            return perimetro;
        }

        #endregion
    }

}