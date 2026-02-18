namespace Senai.Metodos.Exercicio3.Classes
{
    public class Porta
    {
        bool aberta = false;
        

        #region Metódos
            public void Abrir(){
                if(aberta == false){
                    System.Console.WriteLine("A porta abriu!");
                }
                else{
                    System.Console.WriteLine("Não precisa se esforçar pra nada!");
                }
            }
            public void Fechar(){
                if(aberta == true){
                    System.Console.WriteLine("A porta fechou!");
                }
                else{
                    System.Console.WriteLine("A porta já está fechada!");
                }
            }
        #endregion
    }
}