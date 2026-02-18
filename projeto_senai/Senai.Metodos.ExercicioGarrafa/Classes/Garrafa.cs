namespace Senai.Metodos.ExercicioGarrafa.Classes
{
    public class Garrafa
    {
        private float conteudo = 1000;

        #region Metódos
            public void Encher(float qtd)
            {
                if (qtd + conteudo >= conteudo){
                    qtd += conteudo;
                    System.Console.WriteLine($"A garrafa agora possui conteúdo = {qtd}");
                }
                else{
                    System.Console.WriteLine("Inválido!");
                }
            }

            public void Esvaziar(float qtd)
            {
                if(qtd - conteudo <= conteudo)
                {
                    qtd -= conteudo;
                    System.Console.WriteLine($"A garrafa agora possui conteúdo = {qtd}");
                }
                else{
                    System.Console.WriteLine("Inválido!");
                }
            }

            public float ExibirQuantia(float qtd)
            {
                
                 if (qtd + conteudo >= conteudo){
                    System.Console.WriteLine($"A quantia da garrafa é {qtd}");
                }
                else if(qtd - conteudo <= conteudo){
                    System.Console.WriteLine($"A quantia da garrafa é {qtd}");
                }
                else{
                    System.Console.WriteLine("Quantia inválida!");
                }
                return qtd;
            }  

        #endregion
    }
}