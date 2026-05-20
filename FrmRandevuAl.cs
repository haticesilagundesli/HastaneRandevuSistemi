using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace HastaKayitSistemi
{
    public partial class FrmRandevuAl : Form
    {
        string connectionString = @"Data Source=.\SQLEXPRESS2;Initial Catalog=HastaKayitSistemiDB;Integrated Security=True";

        public string tc; 

        public FrmRandevuAl()
        {
            InitializeComponent();
        }

        private void FrmRandevuAl_Load(object sender, EventArgs e)
        {
            try
            {
                cmbPoliklinik.Items.Clear();
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand("SELECT DISTINCT Poliklinik FROM Doktorlar", baglanti);
                    SqlDataReader dr = komut.ExecuteReader();
                    while (dr.Read())
                    {
                        cmbPoliklinik.Items.Add(dr["Poliklinik"].ToString());
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Poliklinik yükleme hatası: " + ex.Message); }
        }

        private void cmbPoliklinik_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                cmbDoktor.Items.Clear();
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand("SELECT DoktorAdSoyad FROM Doktorlar WHERE Poliklinik=@p1", baglanti);
                    komut.Parameters.AddWithValue("@p1", cmbPoliklinik.Text);
                    SqlDataReader dr = komut.ExecuteReader();
                    while (dr.Read())
                    {
                        cmbDoktor.Items.Add(dr["DoktorAdSoyad"].ToString());
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Doktor listeleme hatası: " + ex.Message); }
        }

        private void SaatleriGuncelle()
        {
            cmbRandevuSaat.Items.Clear();
            string[] saatler = { "09.00", "10.00", "11.00", "12.00", "13.00", "14.00", "15.00", "16.00" };
            cmbRandevuSaat.Items.AddRange(saatler);

            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand("SELECT RandevuSaat FROM Randevular WHERE Doktor=@p1 AND CAST(RandevuTarihi AS DATE)=@p2", baglanti);
                    komut.Parameters.AddWithValue("@p1", cmbDoktor.Text);
                    komut.Parameters.AddWithValue("@p2", dtbTarih.Value.ToString("yyyy-MM-dd"));

                    SqlDataReader dr = komut.ExecuteReader();
                    while (dr.Read())
                    {
                        string doluSaat = dr[0].ToString().Trim();
                        if (cmbRandevuSaat.Items.Contains(doluSaat))
                        {
                            cmbRandevuSaat.Items.Remove(doluSaat);
                        }
                    }
                }
            }
            catch (Exception) { }
        }

        private void cmbDoktor_SelectedIndexChanged(object sender, EventArgs e)
        {
            SaatleriGuncelle();
        }

        private void dtbTarih_ValueChanged(object sender, EventArgs e)
        {
            SaatleriGuncelle();
        }

        
        private void btnRandevuKayıt_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(cmbPoliklinik.Text) || string.IsNullOrEmpty(cmbDoktor.Text) || string.IsNullOrEmpty(cmbRandevuSaat.Text))
                {
                    MessageBox.Show("Lütfen tüm alanları seçiniz!", "Uyarı");
                    return;
                }

                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    baglanti.Open();
                    string sorgu = "INSERT INTO Randevular (RandevuTarihi, RandevuSaat, Poliklinik, Doktor, HastaTC, Aktiflik) VALUES (@p1,@p2,@p3,@p4,@p5,@p6)";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@p1", dtbTarih.Value.Date);
                        komut.Parameters.AddWithValue("@p2", cmbRandevuSaat.Text);
                        komut.Parameters.AddWithValue("@p3", cmbPoliklinik.Text);
                        komut.Parameters.AddWithValue("@p4", cmbDoktor.Text);
                        komut.Parameters.AddWithValue("@p5", string.IsNullOrEmpty(tc) ? "00000000000" : tc);
                        komut.Parameters.AddWithValue("@p6", true);

                        komut.ExecuteNonQuery();

                        MessageBox.Show("Randevunuz başarıyla kaydedildi. Detay ekranına yönlendiriliyorsunuz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        
                        FrmHastaDetay frmDetay = new FrmHastaDetay();
                        // FrmRandevuAl formundaki 'tc' bilgisini FrmHastaDetay'daki 'hastaTC'ye aktarıyoruz
                        frmDetay.tc = this.tc;
                        frmDetay.Show(); 

                        this.Close(); 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt Hatası: " + ex.Message, "Hata");
            }
        }
    }
}