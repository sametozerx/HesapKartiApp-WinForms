namespace HesapKartiApp.Forms
{
    partial class HesapKartTurEkleForm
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
            buttonHesapKartTurEkle = new Button();
            labelHesapKartTur = new Label();
            textHesapKartTurAdi = new TextBox();
            SuspendLayout();
            // 
            // buttonHesapKartTurEkle
            // 
            buttonHesapKartTurEkle.Location = new Point(108, 192);
            buttonHesapKartTurEkle.Name = "buttonHesapKartTurEkle";
            buttonHesapKartTurEkle.Size = new Size(94, 29);
            buttonHesapKartTurEkle.TabIndex = 5;
            buttonHesapKartTurEkle.Text = "Ekle";
            buttonHesapKartTurEkle.UseVisualStyleBackColor = true;
            buttonHesapKartTurEkle.Click += buttonHesapKartTurEkle_Click;
            // 
            // labelHesapKartTur
            // 
            labelHesapKartTur.AutoSize = true;
            labelHesapKartTur.Location = new Point(68, 64);
            labelHesapKartTur.Name = "labelHesapKartTur";
            labelHesapKartTur.Size = new Size(134, 20);
            labelHesapKartTur.TabIndex = 4;
            labelHesapKartTur.Text = "Hesap Kart Tür Adı";
            // 
            // textHesapKartTurAdi
            // 
            textHesapKartTurAdi.Location = new Point(68, 96);
            textHesapKartTurAdi.MaxLength = 100;
            textHesapKartTurAdi.Name = "textHesapKartTurAdi";
            textHesapKartTurAdi.Size = new Size(166, 27);
            textHesapKartTurAdi.TabIndex = 3;
            // 
            // HesapKartTurEkleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(307, 253);
            Controls.Add(buttonHesapKartTurEkle);
            Controls.Add(labelHesapKartTur);
            Controls.Add(textHesapKartTurAdi);
            Name = "HesapKartTurEkleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hesap Kart Tür Ekle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonHesapKartTurEkle;
        private Label labelHesapKartTur;
        private TextBox textHesapKartTurAdi;
    }
}