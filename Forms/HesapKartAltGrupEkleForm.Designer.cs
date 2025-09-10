namespace HesapKartiApp.Forms
{
    partial class HesapKartAltGrupEkleForm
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
            textAltGrupAdi = new TextBox();
            label1 = new Label();
            comboBoxGruplar = new ComboBox();
            label2 = new Label();
            buttonHesapKartAltGrupEkle = new Button();
            SuspendLayout();
            // 
            // textAltGrupAdi
            // 
            textAltGrupAdi.Location = new Point(348, 89);
            textAltGrupAdi.MaxLength = 100;
            textAltGrupAdi.Name = "textAltGrupAdi";
            textAltGrupAdi.Size = new Size(194, 27);
            textAltGrupAdi.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(348, 56);
            label1.Name = "label1";
            label1.Size = new Size(168, 20);
            label1.TabIndex = 1;
            label1.Text = "Hesap Kart Alt Grup Adı";
            // 
            // comboBoxGruplar
            // 
            comboBoxGruplar.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGruplar.FormattingEnabled = true;
            comboBoxGruplar.Location = new Point(71, 89);
            comboBoxGruplar.Name = "comboBoxGruplar";
            comboBoxGruplar.Size = new Size(194, 28);
            comboBoxGruplar.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(71, 57);
            label2.Name = "label2";
            label2.Size = new Size(176, 20);
            label2.TabIndex = 3;
            label2.Text = "Hesap Kart Grubu Seçiniz";
            // 
            // buttonHesapKartAltGrupEkle
            // 
            buttonHesapKartAltGrupEkle.Location = new Point(261, 194);
            buttonHesapKartAltGrupEkle.Name = "buttonHesapKartAltGrupEkle";
            buttonHesapKartAltGrupEkle.Size = new Size(94, 29);
            buttonHesapKartAltGrupEkle.TabIndex = 2;
            buttonHesapKartAltGrupEkle.Text = "Ekle";
            buttonHesapKartAltGrupEkle.UseVisualStyleBackColor = true;
            buttonHesapKartAltGrupEkle.Click += buttonHesapKartAltGrupEkle_Click;
            // 
            // HesapKartAltGrupEkleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(612, 273);
            Controls.Add(buttonHesapKartAltGrupEkle);
            Controls.Add(label2);
            Controls.Add(comboBoxGruplar);
            Controls.Add(label1);
            Controls.Add(textAltGrupAdi);
            Name = "HesapKartAltGrupEkleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hesap Kart Alt Grup Ekle";
            Load += HesapKartAltGrupEkleForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textAltGrupAdi;
        private Label label1;
        private ComboBox comboBoxGruplar;
        private Label label2;
        private Button buttonHesapKartAltGrupEkle;
    }
}