namespace HesapKartiApp.Forms
{
    partial class HesapKartAltGrupDuzenleForm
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
            buttonHesapKartAltGrupDuzenle = new Button();
            label2 = new Label();
            comboBoxGruplar = new ComboBox();
            label1 = new Label();
            textAltGrupAdi = new TextBox();
            SuspendLayout();
            // 
            // buttonHesapKartAltGrupDuzenle
            // 
            buttonHesapKartAltGrupDuzenle.Location = new Point(263, 202);
            buttonHesapKartAltGrupDuzenle.Name = "buttonHesapKartAltGrupDuzenle";
            buttonHesapKartAltGrupDuzenle.Size = new Size(94, 29);
            buttonHesapKartAltGrupDuzenle.TabIndex = 2;
            buttonHesapKartAltGrupDuzenle.Text = "Düzenle";
            buttonHesapKartAltGrupDuzenle.UseVisualStyleBackColor = true;
            buttonHesapKartAltGrupDuzenle.Click += buttonHesapKartAltGrupDuzenle_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(73, 65);
            label2.Name = "label2";
            label2.Size = new Size(176, 20);
            label2.TabIndex = 8;
            label2.Text = "Hesap Kart Grubu Seçiniz";
            // 
            // comboBoxGruplar
            // 
            comboBoxGruplar.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGruplar.FormattingEnabled = true;
            comboBoxGruplar.Location = new Point(73, 97);
            comboBoxGruplar.Name = "comboBoxGruplar";
            comboBoxGruplar.Size = new Size(194, 28);
            comboBoxGruplar.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(350, 64);
            label1.Name = "label1";
            label1.Size = new Size(168, 20);
            label1.TabIndex = 6;
            label1.Text = "Hesap Kart Alt Grup Adı";
            // 
            // textAltGrupAdi
            // 
            textAltGrupAdi.Location = new Point(350, 97);
            textAltGrupAdi.MaxLength = 100;
            textAltGrupAdi.Name = "textAltGrupAdi";
            textAltGrupAdi.Size = new Size(194, 27);
            textAltGrupAdi.TabIndex = 1;
            // 
            // HesapKartAltGrupDuzenleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(612, 273);
            Controls.Add(buttonHesapKartAltGrupDuzenle);
            Controls.Add(label2);
            Controls.Add(comboBoxGruplar);
            Controls.Add(label1);
            Controls.Add(textAltGrupAdi);
            Name = "HesapKartAltGrupDuzenleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hesap Kart Alt Grup Düzenle";
            Load += HesapKartAltGrupDuzenleForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonHesapKartAltGrupDuzenle;
        private Label label2;
        private ComboBox comboBoxGruplar;
        private Label label1;
        private TextBox textAltGrupAdi;
    }
}