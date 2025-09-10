namespace HesapKartiApp.Forms
{
    partial class HesapKartGrupEkleForm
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
            buttonHesapKartGrupEkle = new Button();
            labelHesapKartGrup = new Label();
            textHesapKartGrupAdi = new TextBox();
            SuspendLayout();
            // 
            // buttonHesapKartGrupEkle
            // 
            buttonHesapKartGrupEkle.Location = new Point(108, 193);
            buttonHesapKartGrupEkle.Name = "buttonHesapKartGrupEkle";
            buttonHesapKartGrupEkle.Size = new Size(94, 29);
            buttonHesapKartGrupEkle.TabIndex = 1;
            buttonHesapKartGrupEkle.Text = "Ekle";
            buttonHesapKartGrupEkle.UseVisualStyleBackColor = true;
            buttonHesapKartGrupEkle.Click += buttonHesapKartGrupEkle_Click;
            // 
            // labelHesapKartGrup
            // 
            labelHesapKartGrup.AutoSize = true;
            labelHesapKartGrup.Location = new Point(68, 65);
            labelHesapKartGrup.Name = "labelHesapKartGrup";
            labelHesapKartGrup.Size = new Size(145, 20);
            labelHesapKartGrup.TabIndex = 4;
            labelHesapKartGrup.Text = "Hesap Kart Grup Adı";
            // 
            // textHesapKartGrupAdi
            // 
            textHesapKartGrupAdi.Location = new Point(68, 97);
            textHesapKartGrupAdi.MaxLength = 100;
            textHesapKartGrupAdi.Name = "textHesapKartGrupAdi";
            textHesapKartGrupAdi.Size = new Size(166, 27);
            textHesapKartGrupAdi.TabIndex = 0;
            // 
            // HesapKartGrupEkleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(307, 253);
            Controls.Add(buttonHesapKartGrupEkle);
            Controls.Add(labelHesapKartGrup);
            Controls.Add(textHesapKartGrupAdi);
            Name = "HesapKartGrupEkleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hesap Kart Grup Ekle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonHesapKartGrupEkle;
        private Label labelHesapKartGrup;
        private TextBox textHesapKartGrupAdi;
    }
}