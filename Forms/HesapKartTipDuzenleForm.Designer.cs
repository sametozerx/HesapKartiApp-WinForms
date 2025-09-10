namespace HesapKartiApp.Forms
{
    partial class HesapKartTipDuzenleForm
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
            buttonHesapKartTipDuzenle = new Button();
            labelHesapKartTip = new Label();
            textHesapKartTip = new TextBox();
            SuspendLayout();
            // 
            // buttonHesapKartTipDuzenle
            // 
            buttonHesapKartTipDuzenle.Location = new Point(107, 196);
            buttonHesapKartTipDuzenle.Name = "buttonHesapKartTipDuzenle";
            buttonHesapKartTipDuzenle.Size = new Size(94, 29);
            buttonHesapKartTipDuzenle.TabIndex = 2;
            buttonHesapKartTipDuzenle.Text = "Düzenle";
            buttonHesapKartTipDuzenle.UseVisualStyleBackColor = true;
            buttonHesapKartTipDuzenle.Click += buttonHesapKartTipDuzenle_Click;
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
            // textHesapKartTip
            // 
            textHesapKartTip.Location = new Point(67, 100);
            textHesapKartTip.MaxLength = 100;
            textHesapKartTip.Name = "textHesapKartTip";
            textHesapKartTip.Size = new Size(166, 27);
            textHesapKartTip.TabIndex = 0;
            // 
            // HesapKartTipDuzenleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(307, 253);
            Controls.Add(buttonHesapKartTipDuzenle);
            Controls.Add(labelHesapKartTip);
            Controls.Add(textHesapKartTip);
            Name = "HesapKartTipDuzenleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hesap Kart Tip Düzenle";
            Load += HesapKartTipDuzenleForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonHesapKartTipDuzenle;
        private Label labelHesapKartTip;
        private TextBox textHesapKartTip;
    }
}