using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace fiLogApp
{
    public partial class kutuphaneForm : Form
    {
        public kutuphaneForm()
        {
            InitializeComponent();
            dgwKutup.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgwKutup.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgwKutup.MultiSelect = false;
            dgwKutup.AllowUserToAddRows = false;
            dgwKutup.ReadOnly = true;

            cmbDurum.Items.Add("İzlenmedi");
            cmbDurum.Items.Add("İzlendi");

            HazirKayitlariEkle();
        }
        private void HazirKayitlariEkle()
        {
            dgwKutup.Rows.Add("Inception", "Bilim Kurgu", "İzlendi", "Netflix", "9", "Çok iyi film");
            dgwKutup.Rows.Add("Breaking Bad", "Dram", "İzlendi", "Netflix", "10", "Efsane dizi");
            dgwKutup.Rows.Add("Interstellar", "Bilim Kurgu", "İzlendi", "BluTV", "8", "Sonra izlenecek");
            dgwKutup.Rows.Add("Breaking Bad", "Dram", "İzlendi", "Netflix", "10", "Efsane dizi");
            dgwKutup.Rows.Add("Interstellar", "Bilim Kurgu", "İzlenmedi", "BluTV", "0", "Sonra izlenecek");
            dgwKutup.Rows.Add("Dark", "Bilim Kurgu", "İzlenmedi", "Netflix", "0", "Merak ettiğim bir dizi");
            dgwKutup.Rows.Add("The Prestige", "Dram", "İzlendi", "Prime Video", "9", "Sonu çok etkileyiciydi");
            dgwKutup.Rows.Add("Friends", "Komedi", "İzlendi", "Netflix", "8", "Rahat izlenen keyifli dizi");
            dgwKutup.Rows.Add("Shutter Island", "Gerilim", "İzlenmedi", "Netflix", "0", "Daha sonra izlenecek");
            dgwKutup.Rows.Add("La La Land", "Romantik", "İzlendi", "Prime Video", "8", "Müzikleri çok güzeldi");
            dgwKutup.Rows.Add("Black Mirror", "Bilim Kurgu", "İzlenmedi", "Netflix", "0", "Bölüm bölüm izlenecek");
            dgwKutup.Rows.Add("The Office", "Komedi", "İzlendi", "Prime Video", "9", "Çok eğlenceli bir dizi");
            dgwKutup.Rows.Add("Coco", "Animasyon", "İzlendi", "Disney+", "10", "Duygusal ve çok tatlıydı");
            dgwKutup.Rows.Add("Sherlock", "Gerilim", "İzlenmedi", "Netflix", "0", "Başlamak istediğim dizilerden");
            dgwKutup.Rows.Add("Parasite", "Dram", "İzlendi", "MUBI", "9", "Konusu çok çarpıcıydı");
            dgwKutup.Rows.Add("Stranger Things", "Bilim Kurgu", "İzlendi", "Netflix", "8", "Sürükleyici ve eğlenceli");
            dgwKutup.Rows.Add("The Queen's Gambit", "Dram", "İzlenmedi", "Netflix", "0", "Tavsiye edildi");
            dgwKutup.Rows.Add("Avatar", "Fantastik", "İzlendi", "Disney+", "8", "Görsel efektleri çok iyiydi");
        }

        public void KayitEkle(string ad, string tur, bool izlendi, string platform, int puan, string yorum)
        {
            string durum = izlendi ? "İzlendi" : "İzlenmedi";

            dgwKutup.Rows.Add(ad, tur, durum, platform, puan.ToString(), yorum);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgwKutup.Rows[e.RowIndex];

                cmbDurum.Text = satir.Cells[2].Value.ToString();
                txtPuan.Text = satir.Cells[4].Value.ToString();
                txtYorum.Text = satir.Cells[5].Value.ToString();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgwKutup.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek kaydı seçiniz.",
                                "Uyarı",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow satir = dgwKutup.SelectedRows[0];

            satir.Cells[2].Value = cmbDurum.Text;
            satir.Cells[4].Value = txtPuan.Text;
            satir.Cells[5].Value = txtYorum.Text;

            MessageBox.Show("Kayıt başarıyla güncellendi.",
                            "Bilgi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgwKutup.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için bir kayıt seçiniz.",
                                "Uyarı",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show("Seçili kaydı silmek istediğinize emin misiniz?",
                                                 "Silme Onayı",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                dgwKutup.Rows.RemoveAt(dgwKutup.SelectedRows[0].Index);

                cmbDurum.SelectedIndex = -1;
                txtPuan.Clear();
                txtYorum.Clear();

                MessageBox.Show("Kayıt başarıyla silindi.",
                                "Bilgi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
        }
    }
}
