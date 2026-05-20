namespace HastaKayitSistemi
{
    partial class FrmRandevuAl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblPoliklinik = new System.Windows.Forms.Label();
            this.cmbPoliklinik = new System.Windows.Forms.ComboBox();
            this.lblDoktor = new System.Windows.Forms.Label();
            this.cmbDoktor = new System.Windows.Forms.ComboBox();
            this.lblRandevuTarihi = new System.Windows.Forms.Label();
            this.dtbTarih = new System.Windows.Forms.DateTimePicker();
            this.lblRandevuSaati = new System.Windows.Forms.Label();
            this.btnRandevuKayıt = new System.Windows.Forms.Button();
            this.cmbRandevuSaat = new System.Windows.Forms.ComboBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPoliklinik
            // 
            this.lblPoliklinik.AutoSize = true;
            this.lblPoliklinik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(205)))));
            this.lblPoliklinik.Location = new System.Drawing.Point(107, 65);
            this.lblPoliklinik.Name = "lblPoliklinik";
            this.lblPoliklinik.Size = new System.Drawing.Size(63, 16);
            this.lblPoliklinik.TabIndex = 0;
            this.lblPoliklinik.Text = "Poliklinik:";
            // 
            // cmbPoliklinik
            // 
            this.cmbPoliklinik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(205)))));
            this.cmbPoliklinik.FormattingEnabled = true;
            this.cmbPoliklinik.Location = new System.Drawing.Point(203, 62);
            this.cmbPoliklinik.Name = "cmbPoliklinik";
            this.cmbPoliklinik.Size = new System.Drawing.Size(121, 24);
            this.cmbPoliklinik.TabIndex = 1;
            this.cmbPoliklinik.SelectedIndexChanged += new System.EventHandler(this.cmbPoliklinik_SelectedIndexChanged);
            // 
            // lblDoktor
            // 
            this.lblDoktor.AutoSize = true;
            this.lblDoktor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(205)))));
            this.lblDoktor.Location = new System.Drawing.Point(107, 140);
            this.lblDoktor.Name = "lblDoktor";
            this.lblDoktor.Size = new System.Drawing.Size(50, 16);
            this.lblDoktor.TabIndex = 2;
            this.lblDoktor.Text = "Doktor:";
            // 
            // cmbDoktor
            // 
            this.cmbDoktor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(205)))));
            this.cmbDoktor.FormattingEnabled = true;
            this.cmbDoktor.Location = new System.Drawing.Point(203, 132);
            this.cmbDoktor.Name = "cmbDoktor";
            this.cmbDoktor.Size = new System.Drawing.Size(121, 24);
            this.cmbDoktor.TabIndex = 3;
            this.cmbDoktor.SelectedIndexChanged += new System.EventHandler(this.cmbDoktor_SelectedIndexChanged);
            // 
            // lblRandevuTarihi
            // 
            this.lblRandevuTarihi.AutoSize = true;
            this.lblRandevuTarihi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(205)))));
            this.lblRandevuTarihi.Location = new System.Drawing.Point(107, 213);
            this.lblRandevuTarihi.Name = "lblRandevuTarihi";
            this.lblRandevuTarihi.Size = new System.Drawing.Size(102, 16);
            this.lblRandevuTarihi.TabIndex = 4;
            this.lblRandevuTarihi.Text = "Randevu Tarihi:";
            // 
            // dtbTarih
            // 
            this.dtbTarih.Location = new System.Drawing.Point(249, 207);
            this.dtbTarih.Name = "dtbTarih";
            this.dtbTarih.Size = new System.Drawing.Size(200, 22);
            this.dtbTarih.TabIndex = 5;
            this.dtbTarih.ValueChanged += new System.EventHandler(this.dtbTarih_ValueChanged);
            // 
            // lblRandevuSaati
            // 
            this.lblRandevuSaati.AutoSize = true;
            this.lblRandevuSaati.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(205)))));
            this.lblRandevuSaati.Location = new System.Drawing.Point(107, 279);
            this.lblRandevuSaati.Name = "lblRandevuSaati";
            this.lblRandevuSaati.Size = new System.Drawing.Size(99, 16);
            this.lblRandevuSaati.TabIndex = 6;
            this.lblRandevuSaati.Text = "Randevu Saati:";
            // 
            // btnRandevuKayıt
            // 
            this.btnRandevuKayıt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(205)))));
            this.btnRandevuKayıt.Location = new System.Drawing.Point(273, 359);
            this.btnRandevuKayıt.Name = "btnRandevuKayıt";
            this.btnRandevuKayıt.Size = new System.Drawing.Size(259, 87);
            this.btnRandevuKayıt.TabIndex = 8;
            this.btnRandevuKayıt.Text = "Randevuyu Kaydet ve Görüntüle";
            this.btnRandevuKayıt.UseVisualStyleBackColor = false;
            this.btnRandevuKayıt.Click += new System.EventHandler(this.btnRandevuKayıt_Click);
            // 
            // cmbRandevuSaat
            // 
            this.cmbRandevuSaat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(205)))));
            this.cmbRandevuSaat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRandevuSaat.FormattingEnabled = true;
            this.cmbRandevuSaat.Items.AddRange(new object[] {
            "09:00",
            "10:00",
            "11:00",
            "12:00",
            "13:00",
            "14:00",
            "15:00",
            "16:00"});
            this.cmbRandevuSaat.Location = new System.Drawing.Point(249, 271);
            this.cmbRandevuSaat.Name = "cmbRandevuSaat";
            this.cmbRandevuSaat.Size = new System.Drawing.Size(121, 24);
            this.cmbRandevuSaat.TabIndex = 9;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::HastaKayitSistemi.Properties.Resources.sağ_taraf5;
            this.pictureBox2.Location = new System.Drawing.Point(771, 107);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(95, 88);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 11;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::HastaKayitSistemi.Properties.Resources.sol_taraf4;
            this.pictureBox1.Location = new System.Drawing.Point(771, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(95, 89);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // FrmRandevuAl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(248)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(903, 539);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.cmbRandevuSaat);
            this.Controls.Add(this.btnRandevuKayıt);
            this.Controls.Add(this.lblRandevuSaati);
            this.Controls.Add(this.dtbTarih);
            this.Controls.Add(this.lblRandevuTarihi);
            this.Controls.Add(this.cmbDoktor);
            this.Controls.Add(this.lblDoktor);
            this.Controls.Add(this.cmbPoliklinik);
            this.Controls.Add(this.lblPoliklinik);
            this.Name = "FrmRandevuAl";
            this.Text = "FrmRandevuAl";
            this.Load += new System.EventHandler(this.FrmRandevuAl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPoliklinik;
        private System.Windows.Forms.ComboBox cmbPoliklinik;
        private System.Windows.Forms.Label lblDoktor;
        private System.Windows.Forms.ComboBox cmbDoktor;
        private System.Windows.Forms.Label lblRandevuTarihi;
        private System.Windows.Forms.DateTimePicker dtbTarih;
        private System.Windows.Forms.Label lblRandevuSaati;
        private System.Windows.Forms.Button btnRandevuKayıt;
        private System.Windows.Forms.ComboBox cmbRandevuSaat;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}