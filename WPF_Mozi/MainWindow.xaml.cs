using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MySqlConnector;
using System.Data;

namespace WPF_Mozi
{
    public partial class MainWindow : Window
    {
        string connString = "server=localhost;user=root;password =;database=mozi;";
        public MainWindow()
        {
            InitializeComponent();
            Betoltes();
        }

        private void Betoltes()
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT * FROM filmek";
                    
                    MySqlDataAdapter da = new MySqlDataAdapter(sql,conn); 
                    DataTable dt = new DataTable(); 
                    da.Fill(dt); 
                    dgFilmek.ItemsSource = dt.DefaultView;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hiba az adatbetöltés során!");
                }
            }

        }

        private void Hozzaad_Button_Click(object sender, RoutedEventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string sql = "INSERT INTO filmek (cim, hossz, korhatar, mufaj) VALUES (@c, @h, @k, @m)";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@c", txtCim.Text);
                cmd.Parameters.AddWithValue("@h", txtHossz.Text);
                cmd.Parameters.AddWithValue("@k", txtKorhatar.Text);
                cmd.Parameters.AddWithValue("@m", txtMufaj.Text);
                cmd.ExecuteNonQuery();
            }
            Betoltes();
        }

        private void Modosit_Button_Click(object sender, RoutedEventArgs e)
        {
            if (dgFilmek.SelectedItem == null) return;
            DataRowView drv = (DataRowView)dgFilmek.SelectedItem;


            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string sql = "UPDATE filmek SET cim=@c, hossz=@h, korhatar=@k, mufaj=@m WHERE id=@id";


                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@c", txtCim.Text);
                cmd.Parameters.AddWithValue("@h", txtHossz.Text);
                cmd.Parameters.AddWithValue("@k", txtKorhatar.Text);
                cmd.Parameters.AddWithValue("@m", txtMufaj.Text);
                cmd.Parameters.AddWithValue("@id", drv["id"]);
                cmd.ExecuteNonQuery();
            }
            Betoltes();
        }

        private void dgFilmek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgFilmek.SelectedItem == null) return;
            DataRowView drv = (DataRowView)dgFilmek.SelectedItem;
            txtCim.Text = drv["cim"].ToString();
            txtHossz.Text = drv["hossz"].ToString();
            txtKorhatar.Text = drv["korhatar"].ToString();
            txtMufaj.Text = drv["mufaj"].ToString();
        }

        private void Torles_Button_Click(object sender, RoutedEventArgs e)
        {
            if (dgFilmek.SelectedItem == null) return;
            DataRowView drv = (DataRowView)dgFilmek.SelectedItem;


            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string sql = "DELETE FROM filmek WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", drv["id"]);
                cmd.ExecuteNonQuery();
            }
            Betoltes();
        }

        private void Frissites_Button_Click(object sender, RoutedEventArgs e)
        {
            txtCim.Clear();
            txtHossz.Clear();
            txtKorhatar.Clear();
            txtMufaj.Clear();
            Betoltes();
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton rb = sender as RadioButton;

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                
                string rb_valasztas = rb.Content.ToString();
                string sql = $"SELECT * FROM filmek WHERE korhatar='{rb_valasztas}'";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgFilmek.ItemsSource = dt.DefaultView;
            }
            
        }
       
    }
}
