using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace fiLogApp
{
    public partial class anaForm : Form
    {
        kutuphaneForm kutup;
        public anaForm()
        {
            InitializeComponent();
        }
        private void btnKutup_Click(object sender, EventArgs e)
        {
            if (kutup == null || kutup.IsDisposed)
            {
                kutup = new kutuphaneForm();
            }

            kutup.Show();
            kutup.BringToFront();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Hesabınızdan çıkış yapmak istediğinize emin misiniz?",
                                                "Çıkış Yap",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                girisForm giris = new girisForm();
                giris.Show();

                this.Hide();
            }
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            if (kutup == null || kutup.IsDisposed)
            {
                kutup = new kutuphaneForm();
            }

            kayitForm kayit = new kayitForm(kutup);
            kayit.ShowDialog();
        }
        private void AnaForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
