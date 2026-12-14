using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Meresek
    {
        public int Id { get; set; }
        public int HegycsucsId { get; set; }
        public DateTime Datum { get; set; }
        public decimal Homerseklet { get; set; }
        public decimal SzelSebesseg { get; set; }
        public int HoVastagsag { get; set; }
        public Meresek(int id, int hegycsucsId, DateTime datum, decimal homerseklet, decimal szelSebesseg, int hoVastagsag)
        {
            Id = id;
            HegycsucsId = hegycsucsId;
            Datum = datum;
            Homerseklet = homerseklet;
            SzelSebesseg = szelSebesseg;
            HoVastagsag = hoVastagsag;
        }
    }
}
