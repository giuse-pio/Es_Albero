using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Es_Albero
{
    public class Albero
    {
        public Nodo Radice { get; set; }
        public Albero()
        {
            Radice = null;
        }
        public void StampaStrati()
        {
            if (Radice == null)
            {
                return;
            }

            Queue<Nodo> queue = new Queue<Nodo>(); //queue --> coda

            queue.Enqueue(Radice); //enqueue --> mettere in coda

            while (queue.Count > 0)
            {
                int NodiPerStrato = queue.Count; //serve per vedere quanti nodi ci sono nello starto

                while (NodiPerStrato > 0)
                {
                    Nodo corrente = queue.Dequeue(); //dequeue --> togliere dalla coda
                    Console.Write(corrente.Valore + " ");

                    if (corrente.Sinistra != null)
                    {
                        queue.Enqueue(corrente.Sinistra); // se sono presenti i nodi di sinistra/destra li mette in coda e aumenta il count 
                    }
                    if (corrente.Destra != null)
                    {
                        queue.Enqueue(corrente.Destra);
                    }

                    NodiPerStrato--;
                }
                Console.WriteLine();
            }
        }
    }
}
