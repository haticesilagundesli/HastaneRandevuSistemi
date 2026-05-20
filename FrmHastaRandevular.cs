using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace HastaKayitSistemi
{
    public partial class FrmHastaRandevular : Form
    {
        string connectionString = @"Data Source=.\SQLEXPRESS2;Initial Catalog=HastaKayitSistemiDB;Integrated Security=True";

        public FrmHastaRandevular()
        {
            InitializeComponent();
        }

       
        private void FrmHastaRandevular_Load(object sender, EventArgs e)
        {
            RandevuListesiniGetir();
        }

       
        public void RandevuListesiniGetir()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    baglanti.Open();
                    string sorgu = "SELECT RandevuID, RandevuTarihi, RandevuSaat, Poliklinik, Doktor, HastaTC FROM Randevular WHERE Aktiflik=1 ORDER BY RandevuTarihi DESC, RandevuSaat DESC";

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvRandevular.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Randevular yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult secenek = MessageBox.Show("Sistemden çıkış yapmak istediğinize emin misiniz?", "Çıkış Uyarısı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (secenek == DialogResult.Yes)
            {
                FrmAnaGiris frmAna = new FrmAnaGiris();
                frmAna.Show();
                this.Close(); 
            }
        }
        private void dgvRandevular_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

    }
   
    }