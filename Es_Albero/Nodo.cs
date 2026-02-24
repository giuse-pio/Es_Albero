using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Es_Albero
{
    public class Nodo
    {
        public int Valore { get; set; }
        public Nodo Destra { get; set; }

        public Nodo Sinistra { get; set; }

        public Nodo (int valore)
        {
            Valore = valore;
            Destra = Sinistra = null;
        }
    }
}
