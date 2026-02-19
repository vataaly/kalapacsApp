using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kalapacsApp
{
    public class Sportolo
    { 
        public int helyezes { get; set; }
        public double eredmeny { get; set; }
        public string sportoloNev { get; set; }
        public string orszagKod { get; set; }
        public string helyszin { get; set; }

        public  DateTime datum { get; set; }

        public Sportolo(int helyezes, double eredmeny, string sportoloNev, string orszagKod, string helyszin, DateTime datum)
        {
            this.helyezes = helyezes;
            this.eredmeny = eredmeny;
            this.sportoloNev = sportoloNev;
            this.orszagKod = orszagKod;
            this.helyszin = helyszin;
            this.datum = datum;
        }

        

    }
    


}
