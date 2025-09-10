namespace HesapKartiApp.Forms
{
    partial class HesapKartTipEkleForm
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
            textHesapKartTip = new TextBox();
            labelHesapKartTip = new Label();
            buttonHesapKartTipEkle = new Button();
            SuspendLayout();
            // 
            // textHesapKartTip
            // 
            textHesapKartTip.Location = new Point(67, 100);
            textHesapKartTip.MaxLength = 100;
            textHesapKartTip.Name = "textHesapKartTip";
            textHesapKartTip.Size = new Size(166, 27);
            textHesapKartTip.TabIndex = 0;
            // 
            // labelHesapKartTip
            // 
            labelHesapKartTip.AutoSize = true;
            labelHesapKartTip.Location = new Point(67, 68);
            labelHesapKartTip.Name = "labelHesapKartTip";
            labelHesapKartTip.Size = new Size(134, 20);
            labelHesapKartTip.TabIndex = 1;
            labelHesapKartTip.Text = "Hesap Kart Tip Adı";
            // 
            // buttonHesapKartTipEkle
            // 
            buttonHesapKartTipEkle.Location = new Point(107, 196);
            buttonHesapKartTipEkle.Name = "buttonHesapKartTipEkle";
            buttonHesapKartTipEkle.Size = new Size(94, 29);
            buttonHesapKartTipEkle.TabIndex = 2;
            buttonHesapKartTipEkle.Text = "Ekle";
            buttonHesapKartTipEkle.UseVisualStyleBackColor = true;
            buttonHesapKartTipEkle.Click += buttonHesapKartTipEkle_Click;
            // 
            // HesapKartTipEkleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(307, 253);
            Controls.Add(buttonHesapKartTipEkle);
            Controls.Add(labelHesapKartTip);
            Controls.Add(textHesapKartTip);
            Name = "HesapKartTipEkleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hesap Kart Tip Ekle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textHesapKartTip;
        private Label labelHesapKartTip;
        private Button buttonHesapKartTipEkle;
    }
}