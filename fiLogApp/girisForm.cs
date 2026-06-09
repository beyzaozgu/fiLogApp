namespace fiLogApp
{
    public partial class girisForm : Form
    {
        public girisForm()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre alanlarını boş bırakmayınız!",
                                "Giriş Hatası",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            string dogruKullaniciAdi = "admin";
            string dogruSifre = "1234";
            if (txtAd.Text == dogruKullaniciAdi && txtSifre.Text == dogruSifre)
            {
                anaForm anaForm = new anaForm(); 
                anaForm.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı. Lütfen tekrar deneyiniz.",
                                "Giriş Başarısız",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                txtSifre.Clear();
                txtSifre.Focus();
            }
        }
        private void GirisFormu_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
