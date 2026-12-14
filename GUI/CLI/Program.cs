using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace CLI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DbFeltoltes();
            lekérdezések();
            WriteFile.eredmenyWrite();
        }
        public static void DbFeltoltes()
        {
            var listHegycsucsok = Reader.ReadHegycsucsok();
            var listMeresek = Reader.ReadMeresek();
            string connString = "port=3307;user=root;database=magas_hegyek;password=;host=localhost";
            using (var conn = new MySqlConnection(connString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand())
                {
                    cmd.Connection = conn;
                    foreach (var item in listHegycsucsok)
                    {
                        cmd.CommandText = "INSERT IGNORE INTO hegycsucsok (nev, hegyseg, magassag, orszag, tipus) VALUES (@nev, @hegyseg, @magassag, @orszag, @tipus)";
                        cmd.Parameters.AddWithValue("@nev", item.Nev);
                        cmd.Parameters.AddWithValue("@hegyseg", item.Hegyseg);
                        cmd.Parameters.AddWithValue("@magassag", item.Magassag);
                        cmd.Parameters.AddWithValue("@orszag", item.Orszag);
                        cmd.Parameters.AddWithValue("@tipus", item.Tipus);
                        cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();
                    }
                    foreach (var item in listMeresek)
                    {
                        cmd.CommandText = "INSERT IGNORE INTO meresek(hegycsucs_id,meres_datum,homerseklet,szelsebesseg,hovastagsag) VALUES(@hegycsucs_id,@meres_datum,@homerseklet,@szelsebesseg,@hovastagsag)";
                        cmd.Parameters.AddWithValue("@hegycsucs_id", item.HegycsucsId);
                        cmd.Parameters.AddWithValue("@meres_datum", item.Datum);
                        cmd.Parameters.AddWithValue("@homerseklet", item.Homerseklet);
                        cmd.Parameters.AddWithValue("@szelsebesseg", item.SzelSebesseg);
                        cmd.Parameters.AddWithValue("@hovastagsag", item.HoVastagsag);
                        cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();
                    }

                }
            }
        }
        public static void lekérdezések()
        {
            string connString = "port=3307;user=root;database=magas_hegyek;password=;host=localhost";
            using (var conn = new MySqlConnection(connString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "SELECT COUNT(*) FROM hegycsucsok";
                    var resoult = cmd.ExecuteScalar();
                    Console.WriteLine($"Hegycsucsok száma: {resoult}");

                    cmd.CommandText = "SELECT COUNT(*) FROM hegycsucsok WHERE tipus = 'vulkáni'";
                    resoult = cmd.ExecuteScalar();
                    Console.WriteLine($"Vulkáni hegycsucsok száma: {resoult}");
                    cmd.CommandText = "SELECT COUNT(*) FROM hegycsucsok WHERE tipus = 'gyűrthegység'";
                    resoult = cmd.ExecuteScalar();
                    Console.WriteLine($"Gyűrthegység hegycsucsok száma: {resoult}");
                    cmd.CommandText = "SELECT AVG(homerseklet) FROM meresek";
                    decimal Intresoult = decimal.Parse(cmd.ExecuteScalar().ToString());
                    Console.WriteLine($"Átlagos hőmérséklet: {Math.Round(Intresoult)}");
                    cmd.CommandText = "SELECT nev,magassag FROM hegycsucsok ORDER BY magassag DESC LIMIT 1";
                    var newResoult = cmd.ExecuteReader();
                    newResoult.Read();
                    var nevResult = newResoult.GetString(0);
                    var magassagResult = newResoult.GetInt32(1);
                    Console.WriteLine("A legmagasabb hegycsúcs: " + nevResult + " " + magassagResult + " m");
                    cmd.CommandText = "SELECT nev,hegyseg FROM hegycsucsok WHERE magassag > 5000";

                }
            }
        }
        
    }
}
