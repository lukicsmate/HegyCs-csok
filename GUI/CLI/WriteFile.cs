using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;
using MySql.Data.MySqlClient;

namespace CLI
{
    public class WriteFile
    {
        public static void eredmenyWrite()
        {
            using (StreamWriter sw = new StreamWriter("03_eredmeny.csv"))
            {

                using (var conn = new MySqlConnection())
                {
                    conn.ConnectionString = "port=3307;user=root;database=magas_hegyek;password=;host=localhost";
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand())
                    {
                        cmd.Connection = conn;
                        cmd.CommandText = "SELECT * FROM hegycsucsok JOIN meresek ON hegycsucsok.id = meresek.hegycsucs_id WHERE meresek.homerseklet<-10 AND meresek.szelsebesseg > 50";
                        var reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            int id = reader.GetInt32("id");
                            string nev = reader.GetString("nev");
                            int hegycsucsId = reader.GetInt32("hegycsucs_id");
                            DateTime datum = DateTime.Parse(reader.GetMySqlDateTime("meres_datum").ToString(),CultureInfo.InvariantCulture);
                            decimal homerseklet = reader.GetDecimal("homerseklet");
                            decimal szelsebesseg = reader.GetDecimal("szelsebesseg");
                            var hovastagsag = reader.GetInt32("hovastagsag");
                            string meres = $"{id};{nev};{hegycsucsId};{datum};{homerseklet};{szelsebesseg};{hovastagsag}";
                            sw.WriteLine(meres);
                        }
                        

                    }
                }
            }
        }
    }
}
