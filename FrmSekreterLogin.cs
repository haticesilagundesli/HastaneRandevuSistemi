using System;
using System.Windows.Forms;

namespace HastaKayitSistemi
{
    public partial class FrmSekreterLogin : Form
    {
        public FrmSekreterLogin()
        {
            InitializeComponent();
        }

        
        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            
            if (txtKullaniciAdi.Text == "admin" && txtSifre.Text == "12345")
            {
                MessageBox.Show("Giriş Başarılı! Randevu listesine yönlendiriliyorsunuz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                FrmHastaRandevular frmListe = new FrmHastaRandevular();
                frmListe.Show();

               
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void FrmSekreterLogin_Load(object sender, EventArgs e)
        {

        }
    }
}