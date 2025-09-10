namespace HesapKartiApp.Forms
{
    partial class SehirDuzenleForm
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
            textIlceKodu = new TextBox();
            labelIlceKodu = new Label();
            textIlce = new TextBox();
            labelIlce = new Label();
            textSehirKodu = new TextBox();
            labelSehirKodu = new Label();
            textSehir = new TextBox();
            buttonSehirDuzenle = new Button();
            labelSehir = new Label();
            SuspendLayout();
            // 
            // textIlceKodu
            // 
            textIlceKodu.Location = new Point(638, 88);
            textIlceKodu.MaxLength = 10;
            textIlceKodu.Name = "textIlceKodu";
            textIlceKodu.Size = new Size(125, 27);
            textIlceKodu.TabIndex = 3;
            textIlceKodu.KeyPress += textIlceKodu_KeyPress;
            // 
            // labelIlceKodu
            // 
            labelIlceKodu.AutoSize = true;
            labelIlceKodu.Location = new Point(638, 55);
            labelIlceKodu.Name = "labelIlceKodu";
            labelIlceKodu.Size = new Size(67, 20);
            labelIlceKodu.TabIndex = 7;
            labelIlceKodu.Text = "İlçeKodu";
            // 
            // textIlce
            // 
            textIlce.Location = new Point(448, 88);
            textIlce.MaxLength = 100;
            textIlce.Name = "textIlce";
            textIlce.Size = new Size(125, 27);
            textIlce.TabIndex = 2;
            // 
            // labelIlce
            // 
            labelIlce.AutoSize = true;
            labelIlce.Location = new Point(448, 55);
            labelIlce.Name = "labelIlce";
            labelIlce.Size = new Size(32, 20);
            labelIlce.TabIndex = 5;
            labelIlce.Text = "İlçe";
            // 
            // textSehirKodu
            // 
            textSehirKodu.Location = new Point(254, 88);
            textSehirKodu.MaxLength = 10;
            textSehirKodu.Name = "textSehirKodu";
            textSehirKodu.Size = new Size(125, 27);
            textSehirKodu.TabIndex = 1;
            textSehirKodu.KeyPress += textSehirKodu_KeyPress;
            // 
            // labelSehirKodu
            // 
            labelSehirKodu.AutoSize = true;
            labelSehirKodu.Location = new Point(254, 55);
            labelSehirKodu.Name = "labelSehirKodu";
            labelSehirKodu.Size = new Size(81, 20);
            labelSehirKodu.TabIndex = 3;
            labelSehirKodu.Text = "Şehir Kodu";
            // 
            // textSehir
            // 
            textSehir.Location = new Point(59, 88);
            textSehir.MaxLength = 100;
            textSehir.Name = "textSehir";
            textSehir.Size = new Size(125, 27);
            textSehir.TabIndex = 0;
            // 
            // buttonSehirDuzenle
            // 
            buttonSehirDuzenle.Location = new Point(363, 191);
            buttonSehirDuzenle.Name = "buttonSehirDuzenle";
            buttonSehirDuzenle.Size = new Size(94, 29);
            buttonSehirDuzenle.TabIndex = 1;
            buttonSehirDuzenle.Text = "Düzenle";
            buttonSehirDuzenle.UseVisualStyleBackColor = true;
            buttonSehirDuzenle.Click += buttonSehirDuzenle_Click;
            // 
            // labelSehir
            // 
            labelSehir.AutoSize = true;
            labelSehir.Location = new Point(59, 55);
            labelSehir.Name = "labelSehir";
            labelSehir.Size = new Size(42, 20);
            labelSehir.TabIndex = 0;
            labelSehir.Text = "Şehir";
            // 
            // SehirDuzenleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 253);
            Controls.Add(textIlceKodu);
            Controls.Add(labelIlceKodu);
            Controls.Add(textIlce);
            Controls.Add(labelIlce);
            Controls.Add(textSehirKodu);
            Controls.Add(labelSehirKodu);
            Controls.Add(textSehir);
            Controls.Add(buttonSehirDuzenle);
            Controls.Add(labelSehir);
            Name = "SehirDuzenleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Şehir Düzenle";
            Load += SehirDuzenleForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textIlceKodu;
        private Label labelIlceKodu;
        private TextBox textIlce;
        private Label labelIlce;
        private TextBox textSehirKodu;
        private Label labelSehirKodu;
        private TextBox textSehir;
        private Button buttonSehirDuzenle;
        private Label labelSehir;
    }
}