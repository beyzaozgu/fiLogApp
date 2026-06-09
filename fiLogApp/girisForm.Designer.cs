namespace fiLogApp
{
    partial class girisForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(girisForm));
            pictureBox1 = new PictureBox();
            txtAd = new TextBox();
            txtSifre = new TextBox();
            lblAd = new Label();
            lblSifre = new Label();
            btnGiris = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(250, 64);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1179, 510);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // txtAd
            // 
            txtAd.Font = new Font("Cambria", 16F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtAd.Location = new Point(895, 653);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(288, 45);
            txtAd.TabIndex = 1;
            // 
            // txtSifre
            // 
            txtSifre.Font = new Font("Cambria", 16F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtSifre.Location = new Point(895, 738);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(288, 45);
            txtSifre.TabIndex = 2;
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Font = new Font("Cambria", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            lblAd.Location = new Point(470, 652);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(244, 42);
            lblAd.TabIndex = 3;
            lblAd.Text = "Kullanıcı Adı :";
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Cambria", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            lblSifre.Location = new Point(470, 741);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(111, 42);
            lblSifre.TabIndex = 4;
            lblSifre.Text = "Şifre :";
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.SeaShell;
            btnGiris.Font = new Font("Cambria", 11F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGiris.ForeColor = Color.Maroon;
            btnGiris.Location = new Point(1329, 865);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(168, 53);
            btnGiris.TabIndex = 5;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += btnGiris_Click;
            // 
            // girisForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(1898, 1024);
            Controls.Add(btnGiris);
            Controls.Add(lblSifre);
            Controls.Add(lblAd);
            Controls.Add(txtSifre);
            Controls.Add(txtAd);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "girisForm";
            Text = "FiLog - Giriş";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private TextBox txtAd;
        private TextBox txtSifre;
        private Label lblAd;
        private Label lblSifre;
        private Button btnGiris;
    }
}
