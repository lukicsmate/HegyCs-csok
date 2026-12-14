using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Hegycsucsok
    {
        public int Id { get; set; }
        public string Nev { get; set; }
        public string Hegyseg { get; set; }
        public int Magassag { get; set; }
        public string Orszag { get; set; }
        public string Tipus { get; set; }
        public Hegycsucsok(int id,string nev, string hegyseg,int magassag, string orszag,string tipus)
        {
            Id = id;
            Nev = nev;
            Hegyseg = hegyseg;
            Magassag = magassag;
            Orszag = orszag;
            Tipus = tipus;
        }
    }
}
