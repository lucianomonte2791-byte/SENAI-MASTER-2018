namespace Senai.Metodos.Exemplo1.Classes
{
    public class Carro
    {
        #region Atributos
        public float KilometragemPorLitro;
        public int CapacidadeTanque;
        public float NivelTanque { get; private set; }
        public bool Ligado;
        public float Odometro {get; private set;}
        #endregion

        #region Metódos
        /// <summary>
        /// Ligar o carro
        /// </summary>
        public void Ligar()
        {
            System.Console.WriteLine("Carro Ligado");
            Ligado = true;
        }


        public void Abastecer(float quantidade)
        {
            if (NivelTanque + quantidade <= CapacidadeTanque)
            {
                NivelTanque += quantidade;
            }
            else{
                System.Console.WriteLine("Tanque cheio!");
            }
        }

        public void Andar(float kilometragem)
        {
            if (Ligado)
            {
                float consumo = kilometragem / KilometragemPorLitro;
                System.Console.WriteLine($"O Carro vai consumir {consumo} litros");

                //Verifica se o tanque possui combustivel suf. p/ consumo
                if (NivelTanque >= consumo)
                {
                    Odometro += kilometragem; //Sobe o odometro conforme o KM rodado
                    NivelTanque -= consumo;
                }
                else
                {
                    System.Console.WriteLine("O Carro não possui combustível");
                }
            }
            else
            {
                System.Console.WriteLine("Ligue o carro");
            }
        }

        public float PorcentagemNivelTanque(){
            float porcentagem = NivelTanque / CapacidadeTanque;
            return porcentagem;    
        }
        #endregion
    }
}