using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; // SQL kütüphanesi ekledik

namespace HastaKayitSistemi
{
    public partial class FrmHastaDetay : Form
    {
        public string tc; // Giriş formundan aktarılan TC numarası

        // SQL Bağlantı Adresini kurduk 
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS2;Initial Catalog=HastaKayitSistemiDB;Integrated Security=True");

        public FrmHastaDetay()
        {
            InitializeComponent();
        }

        private void FrmHastaDetay_Load(object sender, EventArgs e)
        {
            lblTC.Text = tc; // TC bilgisini etikete yazdırıyoruz

            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                //Hasta bilgileri kısmı
                SqlCommand komut = new SqlCommand("SELECT Ad, Soyad, Cinsiyet, DogumTarihi FROM Hastalar WHERE HastaTC=@p1", baglanti);
                komut.Parameters.AddWithValue("@p1", tc);
                SqlDataReader dr = komut.ExecuteReader();

                while (dr.Read())
                {
                    lblAd.Text = dr[0].ToString();
                    lblSoyad.Text = dr[1].ToString();
                    lblCinsiyet.Text = dr[2].ToString();
                    lblDogumTarihi.Text = Convert.ToDateTime(dr[3]).ToString("dd.MM.yyyy");
                }
                dr.Close(); // Okuyucuyu kapatıyoruz

                // randevu bilgileri ksımı
                DataTable dt = new DataTable();
                
                SqlDataAdapter da = new SqlDataAdapter("SELECT RandevuTarihi, RandevuSaat, Poliklinik, Doktor FROM Randevular WHERE HastaTC='" + tc + "'", baglanti);

                da.Fill(dt); // Verileri sanal tabloya dolduruyoruz
                dataGridView1.DataSource = dt; // Sanal tabloyu formdaki DataGridView'e bağlaıyoruz

                // randevu yoksa
                if (dt.Rows.Count == 0) // Eğer tabloda hiç satır yoksa randevu yoktur
                {
                    MessageBox.Show("Aktif randevunuz bulunamadı. Randevu alma ekranına yönlendiriliyorsunuz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    FrmRandevuAl fr = new FrmRandevuAl();
                    fr.tc = tc; 
                     this.Hide(); 
                    fr.ShowDialog(); // Randevu alma formunu açıyoruz
                    this.Close(); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();// eğer sql bağlantısı açıksa kapatıyoruz
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult secenek = MessageBox.Show("Sistemden çıkış yapmak istediğinize emin misiniz?", "Çıkış Uyarısı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (secenek == DialogResult.Yes)
            {
                // Ana giriş formunu açıyoruz
                FrmAnaGiris frmAna = new FrmAnaGiris();
                frmAna.Show();

                this.Close(); 
            }
        }
    }
}