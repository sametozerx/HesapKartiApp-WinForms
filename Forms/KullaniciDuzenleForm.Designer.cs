namespace HesapKartiApp.Forms
{
    partial class KullaniciDuzenleForm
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
            textTelefonNo = new TextBox();
            labelTelefonNo = new Label();
            textSifre = new TextBox();
            labelSifre = new Label();
            textSoyad = new TextBox();
            labelSoyad = new Label();
            textEmail = new TextBox();
            labelEmail = new Label();
            textKullaniciAdi = new TextBox();
            labelKullaniciAdi = new Label();
            textAd = new TextBox();
            labelAd = new Label();
            buttonKullaniciDuzenle = new Button();
            SuspendLayout();
            // 
            // textTelefonNo
            // 
            textTelefonNo.Location = new Point(572, 200);
            textTelefonNo.MaxLength = 20;
            textTelefonNo.Name = "textTelefonNo";
            textTelefonNo.Size = new Size(125, 27);
            textTelefonNo.TabIndex = 5;
            // 
            // labelTelefonNo
            // 
            labelTelefonNo.AutoSize = true;
            labelTelefonNo.Location = new Point(572, 168);
            labelTelefonNo.Name = "labelTelefonNo";
            labelTelefonNo.Size = new Size(125, 20);
            labelTelefonNo.TabIndex = 24;
            labelTelefonNo.Text = "Telefon Numarası";
            // 
            // textSifre
            // 
            textSifre.Location = new Point(331, 200);
            textSifre.MaxLength = 100;
            textSifre.Name = "textSifre";
            textSifre.Size = new Size(125, 27);
            textSifre.TabIndex = 3;
            // 
            // labelSifre
            // 
            labelSifre.AutoSize = true;
            labelSifre.Location = new Point(331, 168);
            labelSifre.Name = "labelSifre";
            labelSifre.Size = new Size(39, 20);
            labelSifre.TabIndex = 22;
            labelSifre.Text = "Şifre";
            // 
            // textSoyad
            // 
            textSoyad.Location = new Point(86, 200);
            textSoyad.MaxLength = 100;
            textSoyad.Name = "textSoyad";
            textSoyad.Size = new Size(125, 27);
            textSoyad.TabIndex = 1;
            // 
            // labelSoyad
            // 
            labelSoyad.AutoSize = true;
            labelSoyad.Location = new Point(86, 168);
            labelSoyad.Name = "labelSoyad";
            labelSoyad.Size = new Size(50, 20);
            labelSoyad.TabIndex = 20;
            labelSoyad.Text = "Soyad";
            // 
            // textEmail
            // 
            textEmail.Location = new Point(572, 95);
            textEmail.MaxLength = 100;
            textEmail.Name = "textEmail";
            textEmail.Size = new Size(125, 27);
            textEmail.TabIndex = 4;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Location = new Point(572, 63);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(46, 20);
            labelEmail.TabIndex = 18;
            labelEmail.Text = "Email";
            // 
            // textKullaniciAdi
            // 
            textKullaniciAdi.Location = new Point(331, 95);
            textKullaniciAdi.MaxLength = 50;
            textKullaniciAdi.Name = "textKullaniciAdi";
            textKullaniciAdi.Size = new Size(125, 27);
            textKullaniciAdi.TabIndex = 2;
            // 
            // labelKullaniciAdi
            // 
            labelKullaniciAdi.AutoSize = true;
            labelKullaniciAdi.Location = new Point(331, 63);
            labelKullaniciAdi.Name = "labelKullaniciAdi";
            labelKullaniciAdi.Size = new Size(92, 20);
            labelKullaniciAdi.TabIndex = 16;
            labelKullaniciAdi.Text = "Kullanıcı Adı";
            // 
            // textAd
            // 
            textAd.Location = new Point(86, 95);
            textAd.MaxLength = 100;
            textAd.Name = "textAd";
            textAd.Size = new Size(125, 27);
            textAd.TabIndex = 0;
            // 
            // labelAd
            // 
            labelAd.AutoSize = true;
            labelAd.Location = new Point(86, 63);
            labelAd.Name = "labelAd";
            labelAd.Size = new Size(28, 20);
            labelAd.TabIndex = 14;
            labelAd.Text = "Ad";
            // 
            // buttonKullaniciDuzenle
            // 
            buttonKullaniciDuzenle.Location = new Point(343, 310);
            buttonKullaniciDuzenle.Name = "buttonKullaniciDuzenle";
            buttonKullaniciDuzenle.Size = new Size(94, 29);
            buttonKullaniciDuzenle.TabIndex = 6;
            buttonKullaniciDuzenle.Text = "Düzenle";
            buttonKullaniciDuzenle.UseVisualStyleBackColor = true;
            buttonKullaniciDuzenle.Click += buttonKullaniciDuzenle_Click;
            // 
            // KullaniciDuzenleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 383);
            Controls.Add(textTelefonNo);
            Controls.Add(labelTelefonNo);
            Controls.Add(textSifre);
            Controls.Add(labelSifre);
            Controls.Add(textSoyad);
            Controls.Add(labelSoyad);
            Controls.Add(textEmail);
            Controls.Add(labelEmail);
            Controls.Add(textKullaniciAdi);
            Controls.Add(labelKullaniciAdi);
            Controls.Add(textAd);
            Controls.Add(labelAd);
            Controls.Add(buttonKullaniciDuzenle);
            Name = "KullaniciDuzenleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kullanıcı Düzenle";
            Load += KullaniciDuzenleForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textTelefonNo;
        private Label labelTelefonNo;
        private TextBox textSifre;
        private Label labelSifre;
        private TextBox textSoyad;
        private Label labelSoyad;
        private TextBox textEmail;
        private Label labelEmail;
        private TextBox textKullaniciAdi;
        private Label labelKullaniciAdi;
        private TextBox textAd;
        private Label labelAd;
        private Button buttonKullaniciDuzenle;
    }
}