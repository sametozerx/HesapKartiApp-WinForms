namespace HesapKartiApp.Forms
{
    partial class HesapKartTurDuzenleForm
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
            buttonHesapKartTurDuzenle = new Button();
            labelHesapKartTur = new Label();
            textHesapKartTurAdi = new TextBox();
            SuspendLayout();
            // 
            // buttonHesapKartTurDuzenle
            // 
            buttonHesapKartTurDuzenle.Location = new Point(104, 184);
            buttonHesapKartTurDuzenle.Name = "buttonHesapKartTurDuzenle";
            buttonHesapKartTurDuzenle.Size = new Size(94, 29);
            buttonHesapKartTurDuzenle.TabIndex = 5;
            buttonHesapKartTurDuzenle.Text = "Düzenle";
            buttonHesapKartTurDuzenle.UseVisualStyleBackColor = true;
            buttonHesapKartTurDuzenle.Click += buttonHesapKartTurDuzenle_Click;
            // 
            // labelHesapKartTur
            // 
            labelHesapKartTur.AutoSize = true;
            labelHesapKartTur.Location = new Point(64, 56);
            labelHesapKartTur.Name = "labelHesapKartTur";
            labelHesapKartTur.Size = new Size(134, 20);
            labelHesapKartTur.TabIndex = 4;
            labelHesapKartTur.Text = "Hesap Kart Tür Adı";
            // 
            // textHesapKartTurAdi
            // 
            textHesapKartTurAdi.Location = new Point(64, 88);
            textHesapKartTurAdi.MaxLength = 100;
            textHesapKartTurAdi.Name = "textHesapKartTurAdi";
            textHesapKartTurAdi.Size = new Size(166, 27);
            textHesapKartTurAdi.TabIndex = 3;
            // 
            // HesapKartTurDuzenleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(307, 253);
            Controls.Add(buttonHesapKartTurDuzenle);
            Controls.Add(labelHesapKartTur);
            Controls.Add(textHesapKartTurAdi);
            Name = "HesapKartTurDuzenleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hesap Kart Tür Düzenle";
            Load += HesapKartTurDuzenleForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonHesapKartTurDuzenle;
        private Label labelHesapKartTur;
        private TextBox textHesapKartTurAdi;
    }
}