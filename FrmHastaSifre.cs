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
    public partial class FrmHastaSifre : Form
    {
        public string tcno; 
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS2
;Initial Catalog=HastaKayitSistemiDB;Integrated Security=True");
        public FrmHastaSifre()
        {
            InitializeComponent();
        }
        private void btnGiris_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("SELECT * FROM Hastalar WHERE HastaTC=@p1 AND Sifre=@p2", baglanti);
                komut.Parameters.AddWithValue("@p1", tcno); // Login formundan gelen TC
                komut.Parameters.AddWithValue("@p2", txtSifre.Text); 
                SqlDataReader dr = komut.ExecuteReader();

                if (dr.Read())
                {
               
                    MessageBox.Show("Giriş Başarılı! Detay sayfasına gidiliyor...");

                    FrmHastaDetay fr = new FrmHastaDetay();
                    
                    fr.tc = tcno;
                    fr.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Hatalı Şifre veya TC! Lütfen kontrol edin.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }
         private void btnGiris_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                SqlCommand komut = new SqlCommand("SELECT * FROM Hastalar WHERE HastaTC=@p1 AND Sifre=@p2", baglanti);
                komut.Parameters.AddWithValue("@p1", tcno);
                komut.Parameters.AddWithValue("@p2", txtSifre.Text);

                SqlDataReader dr = komut.ExecuteReader();

                if (dr.Read())
                {
                    MessageBox.Show("Giriş Başarılı! Detay sayfasına gidiliyor...");
                    FrmHastaDetay fr = new FrmHastaDetay();
                    fr.tc = tcno;
                    fr.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Hatalı Şifre veya TC!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }
    }
    }
