namespace fiLogApp
{
    partial class kayitForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(kayitForm));
            lblAd = new Label();
            lblTur = new Label();
            lblPlatform = new Label();
            chkIzlendi = new CheckBox();
            lblPuan = new Label();
            lblYorum = new Label();
            btnKaydet = new Button();
            txtAd = new TextBox();
            txtPlatform = new TextBox();
            txtYorum = new TextBox();
            cmbTur = new ComboBox();
            nmrPuan = new NumericUpDown();
            ptrLogo = new PictureBox();
            ptrIcon = new PictureBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)nmrPuan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptrLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptrIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Font = new Font("Cambria", 14F, FontStyle.Bold);
            lblAd.Location = new Point(142, 414);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(214, 33);
            lblAd.TabIndex = 0;
            lblAd.Text = "Film / Dizi Adı :";
            // 
            // lblTur
            // 
            lblTur.AutoSize = true;
            lblTur.Font = new Font("Cambria", 14F, FontStyle.Bold);
            lblTur.Location = new Point(142, 487);
            lblTur.Name = "lblTur";
            lblTur.Size = new Size(76, 33);
            lblTur.TabIndex = 1;
            lblTur.Text = "Tür :";
            // 
            // lblPlatform
            // 
            lblPlatform.AutoSize = true;
            lblPlatform.Font = new Font("Cambria", 14F, FontStyle.Bold);
            lblPlatform.Location = new Point(142, 642);
            lblPlatform.Name = "lblPlatform";
            lblPlatform.Size = new Size(143, 33);
            lblPlatform.TabIndex = 2;
            lblPlatform.Text = "Platform :";
            // 
            // chkIzlendi
            // 
            chkIzlendi.AutoSize = true;
            chkIzlendi.Font = new Font("Cambria", 14F, FontStyle.Bold);
            chkIzlendi.Location = new Point(142, 565);
            chkIzlendi.Name = "chkIzlendi";
            chkIzlendi.Size = new Size(131, 37);
            chkIzlendi.TabIndex = 3;
            chkIzlendi.Text = "İzlendi";
            chkIzlendi.UseVisualStyleBackColor = true;
            // 
            // lblPuan
            // 
            lblPuan.AutoSize = true;
            lblPuan.Font = new Font("Cambria", 14F, FontStyle.Bold);
            lblPuan.Location = new Point(142, 742);
            lblPuan.Name = "lblPuan";
            lblPuan.Size = new Size(95, 33);
            lblPuan.TabIndex = 4;
            lblPuan.Text = "Puan :";
            // 
            // lblYorum
            // 
            lblYorum.AutoSize = true;
            lblYorum.Font = new Font("Cambria", 14F, FontStyle.Bold);
            lblYorum.Location = new Point(142, 822);
            lblYorum.Name = "lblYorum";
            lblYorum.Size = new Size(115, 33);
            lblYorum.TabIndex = 5;
            lblYorum.Text = "Yorum :";
            // 
            // btnKaydet
            // 
            btnKaydet.Font = new Font("Cambria", 14F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKaydet.ForeColor = Color.Maroon;
            btnKaydet.Location = new Point(1392, 834);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(223, 89);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // txtAd
            // 
            txtAd.Font = new Font("Cambria", 14F, FontStyle.Bold);
            txtAd.Location = new Point(461, 414);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(272, 40);
            txtAd.TabIndex = 7;
            // 
            // txtPlatform
            // 
            txtPlatform.Font = new Font("Cambria", 14F, FontStyle.Bold);
            txtPlatform.Location = new Point(461, 635);
            txtPlatform.Name = "txtPlatform";
            txtPlatform.Size = new Size(272, 40);
            txtPlatform.TabIndex = 8;
            // 
            // txtYorum
            // 
            txtYorum.Font = new Font("Cambria", 14F, FontStyle.Bold);
            txtYorum.Location = new Point(461, 822);
            txtYorum.Name = "txtYorum";
            txtYorum.Size = new Size(474, 40);
            txtYorum.TabIndex = 9;
            // 
            // cmbTur
            // 
            cmbTur.Font = new Font("Cambria", 14F, FontStyle.Bold);
            cmbTur.FormattingEnabled = true;
            cmbTur.Location = new Point(461, 487);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(272, 41);
            cmbTur.TabIndex = 10;
            // 
            // nmrPuan
            // 
            nmrPuan.Font = new Font("Cambria", 14F, FontStyle.Bold);
            nmrPuan.Location = new Point(461, 740);
            nmrPuan.Name = "nmrPuan";
            nmrPuan.Size = new Size(180, 40);
            nmrPuan.TabIndex = 11;
            // 
            // ptrLogo
            // 
            ptrLogo.Image = (Image)resources.GetObject("ptrLogo.Image");
            ptrLogo.Location = new Point(23, 23);
            ptrLogo.Name = "ptrLogo";
            ptrLogo.Size = new Size(731, 323);
            ptrLogo.SizeMode = PictureBoxSizeMode.Zoom;
            ptrLogo.TabIndex = 12;
            ptrLogo.TabStop = false;
            // 
            // ptrIcon
            // 
            ptrIcon.Image = (Image)resources.GetObject("ptrIcon.Image");
            ptrIcon.Location = new Point(567, -118);
            ptrIcon.Name = "ptrIcon";
            ptrIcon.Size = new Size(1200, 884);
            ptrIcon.SizeMode = PictureBoxSizeMode.Zoom;
            ptrIcon.TabIndex = 13;
            ptrIcon.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(1182, 297);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(443, 518);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 14;
            pictureBox1.TabStop = false;
            // 
            // kayitForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaShell;
            ClientSize = new Size(1898, 1024);
            Controls.Add(pictureBox1);
            Controls.Add(ptrLogo);
            Controls.Add(nmrPuan);
            Controls.Add(cmbTur);
            Controls.Add(txtYorum);
            Controls.Add(txtPlatform);
            Controls.Add(txtAd);
            Controls.Add(btnKaydet);
            Controls.Add(lblYorum);
            Controls.Add(lblPuan);
            Controls.Add(chkIzlendi);
            Controls.Add(lblPlatform);
            Controls.Add(lblTur);
            Controls.Add(lblAd);
            Controls.Add(ptrIcon);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "kayitForm";
            Text = "FiLog - Kayıt Sayfası";
            WindowState = FormWindowState.Maximized;
            Load += kayitForm_Load;
            ((System.ComponentModel.ISupportInitialize)nmrPuan).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptrLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptrIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAd;
        private Label lblTur;
        private Label lblPlatform;
        private CheckBox chkIzlendi;
        private Label lblPuan;
        private Label lblYorum;
        private Button btnKaydet;
        private TextBox txtAd;
        private TextBox txtPlatform;
        private TextBox txtYorum;
        private ComboBox cmbTur;
        private NumericUpDown nmrPuan;
        private PictureBox ptrLogo;
        private PictureBox ptrIcon;
        private PictureBox pictureBox1;
    }
}