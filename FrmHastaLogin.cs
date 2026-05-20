using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace HastaKayitSistemi
{
    public partial class FrmHastaLogin : Form
    {   // bağlantı kuruyoruz
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS2;Initial Catalog=HastaKayitSistemiDB;Integrated Security=True");
        public FrmHastaLogin()
        {
            InitializeComponent();
        }

        private void FrmHastaLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnSorgula_Click(object sender, EventArgs e)
        {
            
            baglanti.Open();

            //  Hastalar tablosunda bu TC olup olmdığını kontrol ediyoruz
            SqlCommand komut = new SqlCommand("SELECT * FROM Hastalar WHERE HastaTC = @p1", baglanti);
            komut.Parameters.AddWithValue("@p1", txtTC.Text);

            SqlDataReader dr = komut.ExecuteReader();

            if (dr.Read()) // sistemde TC nin olduğu durum
            {
                MessageBox.Show("Sistemde kayıtlısınız, şifre ekranına yönlendiriliyorsunuz.");
                FrmHastaSifre fr = new FrmHastaSifre();
                
                fr.tcno = txtTC.Text;
                fr.Show();
                this.Hide();
            }
            else // sistemde TC nin olmadığı durum
            {
                MessageBox.Show("Kaydınız bulunamadı. Lütfen kayıt olunuz.");
                FrmHastaKayit fr = new FrmHastaKayit();
                fr.Show();
                this.Hide();
            }

            baglanti.Close();
        }
    }
}
