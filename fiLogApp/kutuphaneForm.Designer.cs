namespace fiLogApp
{
    partial class kutuphaneForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(kutuphaneForm));
            dgwKutup = new DataGridView();
            colAd = new DataGridViewTextBoxColumn();
            colTur = new DataGridViewTextBoxColumn();
            colIzlendi = new DataGridViewTextBoxColumn();
            colPlatform = new DataGridViewTextBoxColumn();
            colPuan = new DataGridViewTextBoxColumn();
            colYorum = new DataGridViewTextBoxColumn();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            gboxGuncelle = new GroupBox();
            btnSil = new Button();
            btnGuncelle = new Button();
            txtYorum = new TextBox();
            txtPuan = new TextBox();
            cmbDurum = new ComboBox();
            lblYorum = new Label();
            lblPuan = new Label();
            lblDurum = new Label();
            ((System.ComponentModel.ISupportInitialize)dgwKutup).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            gboxGuncelle.SuspendLayout();
            SuspendLayout();
            // 
            // dgwKutup
            // 
            dgwKutup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgwKutup.BackgroundColor = Color.MistyRose;
            dgwKutup.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgwKutup.Columns.AddRange(new DataGridViewColumn[] { colAd, colTur, colIzlendi, colPlatform, colPuan, colYorum });
            dgwKutup.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgwKutup.GridColor = Color.Maroon;
            dgwKutup.Location = new Point(49, 133);
            dgwKutup.Margin = new Padding(3, 2, 3, 2);
            dgwKutup.Name = "dgwKutup";
            dgwKutup.RowHeadersWidth = 62;
            dgwKutup.Size = new Size(1809, 545);
            dgwKutup.TabIndex = 0;
            dgwKutup.CellClick += dataGridView1_CellClick;
            // 
            // colAd
            // 
            colAd.HeaderText = "Film / Dizi Adı";
            colAd.MinimumWidth = 20;
            colAd.Name = "colAd";
            colAd.Width = 250;
            // 
            // colTur
            // 
            colTur.HeaderText = "Tür";
            colTur.MinimumWidth = 20;
            colTur.Name = "colTur";
            colTur.Width = 200;
            // 
            // colIzlendi
            // 
            colIzlendi.HeaderText = "İzlendi Bilgisi";
            colIzlendi.MinimumWidth = 20;
            colIzlendi.Name = "colIzlendi";
            colIzlendi.Width = 200;
            // 
            // colPlatform
            // 
            colPlatform.HeaderText = "Platform";
            colPlatform.MinimumWidth = 20;
            colPlatform.Name = "colPlatform";
            colPlatform.Width = 200;
            // 
            // colPuan
            // 
            colPuan.HeaderText = "Puan";
            colPuan.MinimumWidth = 20;
            colPuan.Name = "colPuan";
            colPuan.Width = 150;
            // 
            // colYorum
            // 
            colYorum.HeaderText = "Yorum";
            colYorum.MinimumWidth = 20;
            colYorum.Name = "colYorum";
            colYorum.Width = 450;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cambria", 48F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.Maroon;
            label1.Location = new Point(49, 19);
            label1.Name = "label1";
            label1.Size = new Size(613, 112);
            label1.TabIndex = 1;
            label1.Text = "KÜTÜPHANE";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(632, -7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1072, 685);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(-25, 371);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(612, 583);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(644, 12);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(100, 107);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            // 
            // gboxGuncelle
            // 
            gboxGuncelle.BackColor = Color.MistyRose;
            gboxGuncelle.Controls.Add(btnSil);
            gboxGuncelle.Controls.Add(btnGuncelle);
            gboxGuncelle.Controls.Add(txtYorum);
            gboxGuncelle.Controls.Add(txtPuan);
            gboxGuncelle.Controls.Add(cmbDurum);
            gboxGuncelle.Controls.Add(lblYorum);
            gboxGuncelle.Controls.Add(lblPuan);
            gboxGuncelle.Controls.Add(lblDurum);
            gboxGuncelle.Font = new Font("Cambria", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            gboxGuncelle.Location = new Point(49, 717);
            gboxGuncelle.Name = "gboxGuncelle";
            gboxGuncelle.Size = new Size(1809, 295);
            gboxGuncelle.TabIndex = 5;
            gboxGuncelle.TabStop = false;
            gboxGuncelle.Text = "Seçili Kaydı Güncelle";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(1361, 212);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(138, 49);
            btnSil.TabIndex = 7;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(1172, 212);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(138, 49);
            btnGuncelle.TabIndex = 6;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // txtYorum
            // 
            txtYorum.Location = new Point(212, 184);
            txtYorum.Multiline = true;
            txtYorum.Name = "txtYorum";
            txtYorum.Size = new Size(512, 36);
            txtYorum.TabIndex = 5;
            // 
            // txtPuan
            // 
            txtPuan.Location = new Point(212, 130);
            txtPuan.Name = "txtPuan";
            txtPuan.Size = new Size(182, 36);
            txtPuan.TabIndex = 4;
            // 
            // cmbDurum
            // 
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(212, 65);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(182, 36);
            cmbDurum.TabIndex = 3;
            // 
            // lblYorum
            // 
            lblYorum.AutoSize = true;
            lblYorum.Location = new Point(65, 184);
            lblYorum.Name = "lblYorum";
            lblYorum.Size = new Size(80, 28);
            lblYorum.TabIndex = 2;
            lblYorum.Text = "Yorum";
            // 
            // lblPuan
            // 
            lblPuan.AutoSize = true;
            lblPuan.Location = new Point(65, 125);
            lblPuan.Name = "lblPuan";
            lblPuan.Size = new Size(75, 28);
            lblPuan.TabIndex = 1;
            lblPuan.Text = "Puan :";
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(65, 68);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(95, 28);
            lblDurum.TabIndex = 0;
            lblDurum.Text = "Durum :";
            // 
            // kutuphaneForm
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaShell;
            ClientSize = new Size(1898, 1024);
            Controls.Add(gboxGuncelle);
            Controls.Add(pictureBox3);
            Controls.Add(label1);
            Controls.Add(dgwKutup);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBox2);
            Font = new Font("Cambria", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            ForeColor = SystemColors.ControlText;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            Name = "kutuphaneForm";
            Text = "FiLog - Kütüphane Sayfası";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dgwKutup).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            gboxGuncelle.ResumeLayout(false);
            gboxGuncelle.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgwKutup;
        private Label label1;
        private DataGridViewTextBoxColumn colAd;
        private DataGridViewTextBoxColumn colTur;
        private DataGridViewTextBoxColumn colIzlendi;
        private DataGridViewTextBoxColumn colPlatform;
        private DataGridViewTextBoxColumn colPuan;
        private DataGridViewTextBoxColumn colYorum;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private GroupBox gboxGuncelle;
        private TextBox txtYorum;
        private TextBox txtPuan;
        private ComboBox cmbDurum;
        private Label lblYorum;
        private Label lblPuan;
        private Label lblDurum;
        private Button btnSil;
        private Button btnGuncelle;
    }
}