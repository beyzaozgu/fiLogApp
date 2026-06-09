using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using static System.Windows.Forms.DataFormats;

namespace fiLogApp
{
    public partial class kayitForm : Form
    {
        private kutuphaneForm kutuphaneFormu;

        public kayitForm(kutuphaneForm gelenKutupForm)
        {
            InitializeComponent();
            kutuphaneFormu = gelenKutupForm;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {

            string ad = txtAd.Text;
            string tur = cmbTur.Text;
            bool izlendi = chkIzlendi.Checked;
            string platform = txtPlatform.Text;
            int puan = (int)nmrPuan.Value;
            string yorum = txtYorum.Text;

            txtAd.BackColor = Color.White;
            cmbTur.BackColor = Color.White;
            txtPlatform.BackColor = Color.White;

            if (ad == "" || tur == "" || platform == "")
            {
                if (ad == "")
                {
                    txtAd.BackColor = Color.Salmon;
                }

                if (tur == "")
                {
                    cmbTur.BackColor = Color.Salmon;
                }

                if (platform == "")
                {
                    txtPlatform.BackColor = Color.Salmon;
                }

                MessageBox.Show("Ad, Tür ve Platform boş geçilemez.",
                                "Eksik Bilgi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                return;
            }
            kutuphaneFormu.KayitEkle(ad, tur, izlendi, platform, puan, yorum);

            MessageBox.Show("Kayıt başarıyla eklendi.");
            this.Close();

        }

        private void kayitForm_Load(object sender, EventArgs e)
        {
            cmbTur.Items.Add("Aksiyon");
            cmbTur.Items.Add("Komedi");
            cmbTur.Items.Add("Romantik");
            cmbTur.Items.Add("Dram");
            cmbTur.Items.Add("Korku");
            cmbTur.Items.Add("Gerilim");
            cmbTur.Items.Add("Bilim Kurgu");
            cmbTur.Items.Add("Fantastik");
            cmbTur.Items.Add("Animasyon");
            cmbTur.Items.Add("Belgesel");
        }
    }
}
