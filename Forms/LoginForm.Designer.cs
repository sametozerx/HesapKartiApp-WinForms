namespace HesapKartiApp.Forms
{
    partial class LoginForm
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
            labelKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            labelSifre = new Label();
            txtSifre = new TextBox();
            btnGiris = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // labelKullaniciAdi
            // 
            labelKullaniciAdi.AutoSize = true;
            labelKullaniciAdi.Location = new Point(462, 111);
            labelKullaniciAdi.Name = "labelKullaniciAdi";
            labelKullaniciAdi.Size = new Size(92, 20);
            labelKullaniciAdi.TabIndex = 0;
            labelKullaniciAdi.Text = "Kullanıcı Adı";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(462, 134);
            txtKullaniciAdi.MaxLength = 50;
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(221, 27);
            txtKullaniciAdi.TabIndex = 1;
            // 
            // labelSifre
            // 
            labelSifre.AutoSize = true;
            labelSifre.Location = new Point(462, 192);
            labelSifre.Name = "labelSifre";
            labelSifre.Size = new Size(39, 20);
            labelSifre.TabIndex = 2;
            labelSifre.Text = "Şifre";
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(462, 215);
            txtSifre.MaxLength = 100;
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(221, 27);
            txtSifre.TabIndex = 3;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // btnGiris
            // 
            btnGiris.Location = new Point(527, 302);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(94, 29);
            btnGiris.TabIndex = 4;
            btnGiris.Text = "Giriş";
            btnGiris.UseVisualStyleBackColor = true;
            btnGiris.Click += btnGiris_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icon;
            pictureBox1.Location = new Point(91, 85);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(228, 220);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(labelSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(labelKullaniciAdi);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += LoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label labelSifre;
        private TextBox txtSifre;
        private Button btnGiris;
        private PictureBox pictureBox1;
    }
}