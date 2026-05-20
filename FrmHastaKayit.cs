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
    public partial class FrmHastaKayit : Form
    {
        public FrmHastaKayit()
        {
            InitializeComponent();
        }

        
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS2;Initial Catalog=HastaKayitSistemiDB;Integrated Security=True");

        private void btnKayitYap_Click(object sender, EventArgs e)
        {
            try
            {
                // boş bırakılan bilgi var mı kontrolü
                if (string.IsNullOrEmpty(txtAd.Text) || string.IsNullOrEmpty(mskTc.Text) || string.IsNullOrEmpty(txtSifre.Text))
                {
                    MessageBox.Show("Lütfen Ad, TC ve Şifre alanlarını boş bırakmayın!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                baglanti.Open();

               
                string sorgu = "INSERT INTO Hastalar (HastaTC, Ad, Soyad, DogumTarihi, Cinsiyet, Telefon, Sifre) VALUES (@p1,@p2,@p3,@p4,@p5,@p6,@p7)";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", mskTc.Text);         
                komut.Parameters.AddWithValue("@p2", txtAd.Text);          
                komut.Parameters.AddWithValue("@p3", txtSoyad.Text);       
                komut.Parameters.AddWithValue("@p4", dtpDogumTarihi.Value); 
                komut.Parameters.AddWithValue("@p5", cmbCinsiyet.Text);    
                komut.Parameters.AddWithValue("@p6", mskTelefon.Text);     
                komut.Parameters.AddWithValue("@p7", txtSifre.Text);     

                
                komut.ExecuteNonQuery();

                
                baglanti.Close();

                MessageBox.Show("Kaydınız başarıyla tamamlandı. Şimdi giriş yapabilirsiniz!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                // Kayıt bittikten sonra Giriş ekranını açıyoruz
                FrmHastaLogin frLogin = new FrmHastaLogin();
                frLogin.Show();

                
                this.Close();
            }
            catch (Exception ex)
            {
               
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
                MessageBox.Show("Hata oluştu: " + ex.Message, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}