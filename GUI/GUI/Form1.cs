using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace GUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_Hozzaad_Click(object sender, EventArgs e)
        {
            Insert(textBox_Nev.Text, textBox_Hegyseg.Text, Convert.ToInt32(textBox_Magassag.Text), textBox_Orszag.Text, textBox_Tipus.Text);
        }
        public static void Insert(string nev,string hegyseg,int magassag,string orszag, string tipus)
        {
            using (MySqlConnection conn = new MySqlConnection("port=3307;user=root;database=magas_hegyek;password=;host=localhost"))
            {
                conn.Open();
                using (var cmd = new MySqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "INSERT INTO hegycsucsok (nev, hegyseg, magassag, orszag, tipus) VALUES (@nev, @hegyseg, @magassag, @orszag, @tipus)";
                    cmd.Parameters.AddWithValue("@nev", nev);
                    cmd.Parameters.AddWithValue("@hegyseg", hegyseg);
                    cmd.Parameters.AddWithValue("@magassag", magassag);
                    cmd.Parameters.AddWithValue("@orszag", orszag);
                    cmd.Parameters.AddWithValue("@tipus", tipus);

                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
