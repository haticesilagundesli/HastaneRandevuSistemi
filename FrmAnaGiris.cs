using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HastaKayitSistemi
{
    public partial class FrmAnaGiris : Form
    {
        public FrmAnaGiris()
        {
            InitializeComponent();
        }

        private void FrmAnaGiris_Load(object sender, EventArgs e)
        {

        }

        private void btnHastaGirisi_Click(object sender, EventArgs e)
        {
            FrmHastaLogin fr = new FrmHastaLogin();
            fr.Show();
            this.Hide();
        }

        private void btnSekreterGirisi_Click(object sender, EventArgs e)
        {
            FrmSekreterLogin fr = new FrmSekreterLogin();
            fr.Show();
            this.Hide();
        }
    }
}
