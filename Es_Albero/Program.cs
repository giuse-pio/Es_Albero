namespace Es_Albero
{
    internal class Program
    {
        //Stampare i nodi dell'albero a strati 
        static void Main(string[] args)
        {
            Albero albero = new Albero();
           /* esempio:
                 1
               /   \
              2     3
             / \     \
            4   5     6
           /     \   / \
          7       8 9   10

           */

            albero.Radice = new Nodo(1);

            albero.Radice.Sinistra = new Nodo(2);
            albero.Radice.Destra = new Nodo(3);

            albero.Radice.Sinistra.Sinistra=new Nodo(4);
            albero.Radice.Sinistra.Destra = new Nodo(5);
            albero.Radice.Destra.Destra=new Nodo(6);

            albero.Radice.Sinistra.Sinistra.Sinistra = new Nodo(7);
            albero.Radice.Sinistra.Destra.Destra = new Nodo(8);
            albero.Radice.Destra.Destra.Sinistra = new Nodo(9);
            albero.Radice.Destra.Destra.Destra = new Nodo(10);




            Console.WriteLine("stampa dell'albero:");
            albero.StampaStrati();


        }
    }
}
