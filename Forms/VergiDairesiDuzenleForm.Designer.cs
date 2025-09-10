namespace HesapKartiApp.Forms
{
    partial class VergiDairesiDuzenleForm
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
            buttonVergiDairesiDuzenle = new Button();
            textVergiDairesi = new TextBox();
            labelVergiDairesiAdi = new Label();
            labelSehirKodu = new Label();
            textSehirKodu = new TextBox();
            SuspendLayout();
            // 
            // buttonVergiDairesiDuzenle
            // 
            buttonVergiDairesiDuzenle.Location = new Point(172, 194);
            buttonVergiDairesiDuzenle.Name = "buttonVergiDairesiDuzenle";
            buttonVergiDairesiDuzenle.Size = new Size(94, 29);
            buttonVergiDairesiDuzenle.TabIndex = 2;
            buttonVergiDairesiDuzenle.Text = "Düzenle";
            buttonVergiDairesiDuzenle.UseVisualStyleBackColor = true;
            buttonVergiDairesiDuzenle.Click += buttonVergiDairesiDuzenle_Click;
            // 
            // textVergiDairesi
            // 
            textVergiDairesi.Location = new Point(52, 98);
            textVergiDairesi.MaxLength = 100;
            textVergiDairesi.Name = "textVergiDairesi";
            textVergiDairesi.Size = new Size(125, 27);
            textVergiDairesi.TabIndex = 0;
            // 
            // labelVergiDairesiAdi
            // 
            labelVergiDairesiAdi.AutoSize = true;
            labelVergiDairesiAdi.Location = new Point(52, 66);
            labelVergiDairesiAdi.Name = "labelVergiDairesiAdi";
            labelVergiDairesiAdi.Size = new Size(120, 20);
            labelVergiDairesiAdi.TabIndex = 2;
            labelVergiDairesiAdi.Text = "Vergi Dairesi Adı";
            // 
            // labelSehirKodu
            // 
            labelSehirKodu.AutoSize = true;
            labelSehirKodu.Location = new Point(267, 66);
            labelSehirKodu.Name = "labelSehirKodu";
            labelSehirKodu.Size = new Size(81, 20);
            labelSehirKodu.TabIndex = 4;
            labelSehirKodu.Text = "Şehir Kodu";
            // 
            // textSehirKodu
            // 
            textSehirKodu.Location = new Point(267, 98);
            textSehirKodu.MaxLength = 10;
            textSehirKodu.Name = "textSehirKodu";
            textSehirKodu.Size = new Size(125, 27);
            textSehirKodu.TabIndex = 1;
            textSehirKodu.KeyPress += textSehirKodu_KeyPress;
            // 
            // VergiDairesiDuzenleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(457, 253);
            Controls.Add(labelSehirKodu);
            Controls.Add(textSehirKodu);
            Controls.Add(labelVergiDairesiAdi);
            Controls.Add(textVergiDairesi);
            Controls.Add(buttonVergiDairesiDuzenle);
            Name = "VergiDairesiDuzenleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Vergi Dairesi Düzenle";
            Load += VergiDairesiDuzenleForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonVergiDairesiDuzenle;
        private TextBox textVergiDairesi;
        private Label labelVergiDairesiAdi;
        private Label labelSehirKodu;
        private TextBox textSehirKodu;
    }
}