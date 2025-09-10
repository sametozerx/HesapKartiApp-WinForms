namespace HesapKartiApp.Forms
{
    partial class HesapKartGrupDuzenleForm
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
            buttonHesapKartGrupDuzenle = new Button();
            labelHesapKartGrup = new Label();
            textHesapKartGrupAdi = new TextBox();
            SuspendLayout();
            // 
            // buttonHesapKartGrupDuzenle
            // 
            buttonHesapKartGrupDuzenle.Location = new Point(110, 186);
            buttonHesapKartGrupDuzenle.Name = "buttonHesapKartGrupDuzenle";
            buttonHesapKartGrupDuzenle.Size = new Size(94, 29);
            buttonHesapKartGrupDuzenle.TabIndex = 8;
            buttonHesapKartGrupDuzenle.Text = "Düzenle";
            buttonHesapKartGrupDuzenle.UseVisualStyleBackColor = true;
            buttonHesapKartGrupDuzenle.Click += buttonHesapKartGrupDuzenle_Click;
            // 
            // labelHesapKartGrup
            // 
            labelHesapKartGrup.AutoSize = true;
            labelHesapKartGrup.Location = new Point(70, 58);
            labelHesapKartGrup.Name = "labelHesapKartGrup";
            labelHesapKartGrup.Size = new Size(145, 20);
            labelHesapKartGrup.TabIndex = 7;
            labelHesapKartGrup.Text = "Hesap Kart Grup Adı";
            // 
            // textHesapKartGrupAdi
            // 
            textHesapKartGrupAdi.Location = new Point(70, 90);
            textHesapKartGrupAdi.MaxLength = 100;
            textHesapKartGrupAdi.Name = "textHesapKartGrupAdi";
            textHesapKartGrupAdi.Size = new Size(166, 27);
            textHesapKartGrupAdi.TabIndex = 6;
            // 
            // HesapKartGrupDuzenleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(307, 253);
            Controls.Add(buttonHesapKartGrupDuzenle);
            Controls.Add(labelHesapKartGrup);
            Controls.Add(textHesapKartGrupAdi);
            Name = "HesapKartGrupDuzenleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hesap Kart Grup Düzenle";
            Load += HesapKartGrupDuzenleForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonHesapKartGrupDuzenle;
        private Label labelHesapKartGrup;
        private TextBox textHesapKartGrupAdi;
    }
}