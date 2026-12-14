using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLI
{
    public class Reader
    {
        public static List<Models.Hegycsucsok> ReadHegycsucsok()
        {
            List<Models.Hegycsucsok> hegycsucsok = new List<Models.Hegycsucsok>();
            using (StreamReader sr = new StreamReader("03_hegycsucsok.csv"))
            {
                sr.ReadLine();
                while (!sr.EndOfStream)
                {
                    var line = sr.ReadLine();
                    string[] parts = line.Split(';');
                    int id = int.Parse(parts[0]);
                    string nev = parts[1];
                    string hegyseg = parts[2];
                    int magassag = int.Parse(parts[4]);
                    string orszag = parts[3];
                    string tipus = parts[5];
                    Models.Hegycsucsok hegycsucs = new Models.Hegycsucsok(id, nev, hegyseg, magassag, orszag, tipus);
                    hegycsucsok.Add(hegycsucs);
                }
                
            }


            
            return hegycsucsok;
        }
        public static List<Models.Meresek> ReadMeresek()
        {
            List<Models.Meresek> meresek = new List<Models.Meresek>();
            using (var sr = new StreamReader("03_meresek.csv"))
            {
                sr.ReadLine();
                while (!sr.EndOfStream)
                {
                    var line = sr.ReadLine();
                    string[] parts = line.Split(';');
                    int id = int.Parse(parts[0]);
                    int hegycsucsId = int.Parse(parts[1]);
                    DateTime datum = DateTime.Parse(parts[2]);
                    int homerseklet = int.Parse(parts[3]);
                    int szelSebesseg = int.Parse(parts[4]);
                    int hoVastagsag = int.Parse(parts[5]);
                    Models.Meresek meres = new Models.Meresek(id, hegycsucsId, datum, homerseklet, szelSebesseg, hoVastagsag);
                    meresek.Add(meres);
                }
            }

            
            return meresek;
        }
    }
}
