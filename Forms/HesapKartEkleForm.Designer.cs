namespace HesapKartiApp.Forms
{
    partial class HesapKartEkleForm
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
            labelSehir = new Label();
            comboBoxSehir = new ComboBox();
            labelUnvan = new Label();
            textUnvan = new TextBox();
            buttonEkle = new Button();
            comboBoxIlce = new ComboBox();
            labelIlce = new Label();
            textTcNo = new TextBox();
            labelTcNo = new Label();
            comboBoxTur = new ComboBox();
            labelTur = new Label();
            comboBoxTip = new ComboBox();
            labelTip = new Label();
            comboBoxAltGrup = new ComboBox();
            labelAltGrup = new Label();
            comboBoxGrup = new ComboBox();
            labelGrup = new Label();
            textAdres = new TextBox();
            labelAdres = new Label();
            textVergiNo = new TextBox();
            labelVergiNo = new Label();
            comboBoxVergiDairesi = new ComboBox();
            labelVergiDairesi = new Label();
            SuspendLayout();
            // 
            // labelSehir
            // 
            labelSehir.AutoSize = true;
            labelSehir.Location = new Point(58, 157);
            labelSehir.Name = "labelSehir";
            labelSehir.Size = new Size(42, 20);
            labelSehir.TabIndex = 0;
            labelSehir.Text = "Şehir";
            // 
            // comboBoxSehir
            // 
            comboBoxSehir.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSehir.FormattingEnabled = true;
            comboBoxSehir.Location = new Point(58, 190);
            comboBoxSehir.Name = "comboBoxSehir";
            comboBoxSehir.Size = new Size(151, 28);
            comboBoxSehir.TabIndex = 3;
            comboBoxSehir.SelectedIndexChanged += comboBoxSehir_SelectedIndexChanged;
            // 
            // labelUnvan
            // 
            labelUnvan.AutoSize = true;
            labelUnvan.Location = new Point(59, 48);
            labelUnvan.Name = "labelUnvan";
            labelUnvan.Size = new Size(50, 20);
            labelUnvan.TabIndex = 2;
            labelUnvan.Text = "Unvan";
            // 
            // textUnvan
            // 
            textUnvan.Location = new Point(59, 80);
            textUnvan.MaxLength = 100;
            textUnvan.Name = "textUnvan";
            textUnvan.Size = new Size(150, 27);
            textUnvan.TabIndex = 0;
            // 
            // buttonEkle
            // 
            buttonEkle.Location = new Point(388, 409);
            buttonEkle.Name = "buttonEkle";
            buttonEkle.Size = new Size(94, 29);
            buttonEkle.TabIndex = 11;
            buttonEkle.Text = "Ekle";
            buttonEkle.UseVisualStyleBackColor = true;
            buttonEkle.Click += buttonEkle_Click;
            // 
            // comboBoxIlce
            // 
            comboBoxIlce.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxIlce.FormattingEnabled = true;
            comboBoxIlce.Location = new Point(260, 190);
            comboBoxIlce.Name = "comboBoxIlce";
            comboBoxIlce.Size = new Size(151, 28);
            comboBoxIlce.TabIndex = 4;
            // 
            // labelIlce
            // 
            labelIlce.AutoSize = true;
            labelIlce.Location = new Point(260, 157);
            labelIlce.Name = "labelIlce";
            labelIlce.Size = new Size(32, 20);
            labelIlce.TabIndex = 5;
            labelIlce.Text = "İlçe";
            // 
            // textTcNo
            // 
            textTcNo.Location = new Point(260, 80);
            textTcNo.MaxLength = 11;
            textTcNo.Name = "textTcNo";
            textTcNo.Size = new Size(151, 27);
            textTcNo.TabIndex = 1;
            textTcNo.KeyPress += textTcNo_KeyPress;
            // 
            // labelTcNo
            // 
            labelTcNo.AutoSize = true;
            labelTcNo.Location = new Point(261, 48);
            labelTcNo.Name = "labelTcNo";
            labelTcNo.Size = new Size(168, 20);
            labelTcNo.TabIndex = 7;
            labelTcNo.Text = "TC No (Şahıs firması ise)";
            // 
            // comboBoxTur
            // 
            comboBoxTur.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTur.FormattingEnabled = true;
            comboBoxTur.Location = new Point(260, 307);
            comboBoxTur.Name = "comboBoxTur";
            comboBoxTur.Size = new Size(151, 28);
            comboBoxTur.TabIndex = 8;
            // 
            // labelTur
            // 
            labelTur.AutoSize = true;
            labelTur.Location = new Point(260, 274);
            labelTur.Name = "labelTur";
            labelTur.Size = new Size(107, 20);
            labelTur.TabIndex = 11;
            labelTur.Text = "Hesap Kart Tür";
            // 
            // comboBoxTip
            // 
            comboBoxTip.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTip.FormattingEnabled = true;
            comboBoxTip.Location = new Point(58, 307);
            comboBoxTip.Name = "comboBoxTip";
            comboBoxTip.Size = new Size(151, 28);
            comboBoxTip.TabIndex = 7;
            // 
            // labelTip
            // 
            labelTip.AutoSize = true;
            labelTip.Location = new Point(58, 274);
            labelTip.Name = "labelTip";
            labelTip.Size = new Size(107, 20);
            labelTip.TabIndex = 9;
            labelTip.Text = "Hesap Kart Tip";
            // 
            // comboBoxAltGrup
            // 
            comboBoxAltGrup.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxAltGrup.FormattingEnabled = true;
            comboBoxAltGrup.Location = new Point(675, 307);
            comboBoxAltGrup.Name = "comboBoxAltGrup";
            comboBoxAltGrup.Size = new Size(151, 28);
            comboBoxAltGrup.TabIndex = 10;
            // 
            // labelAltGrup
            // 
            labelAltGrup.AutoSize = true;
            labelAltGrup.Location = new Point(675, 274);
            labelAltGrup.Name = "labelAltGrup";
            labelAltGrup.Size = new Size(141, 20);
            labelAltGrup.TabIndex = 15;
            labelAltGrup.Tag = "";
            labelAltGrup.Text = "Hesap Kart Alt Grup";
            // 
            // comboBoxGrup
            // 
            comboBoxGrup.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGrup.FormattingEnabled = true;
            comboBoxGrup.Location = new Point(476, 307);
            comboBoxGrup.Name = "comboBoxGrup";
            comboBoxGrup.Size = new Size(151, 28);
            comboBoxGrup.TabIndex = 9;
            comboBoxGrup.SelectedIndexChanged += comboBoxGrup_SelectedIndexChanged;
            // 
            // labelGrup
            // 
            labelGrup.AutoSize = true;
            labelGrup.Location = new Point(476, 274);
            labelGrup.Name = "labelGrup";
            labelGrup.Size = new Size(118, 20);
            labelGrup.TabIndex = 13;
            labelGrup.Text = "Hesap Kart Grup";
            // 
            // textAdres
            // 
            textAdres.Location = new Point(476, 80);
            textAdres.MaxLength = 500;
            textAdres.Name = "textAdres";
            textAdres.Size = new Size(350, 27);
            textAdres.TabIndex = 2;
            // 
            // labelAdres
            // 
            labelAdres.AutoSize = true;
            labelAdres.Location = new Point(476, 48);
            labelAdres.Name = "labelAdres";
            labelAdres.Size = new Size(47, 20);
            labelAdres.TabIndex = 17;
            labelAdres.Text = "Adres";
            // 
            // textVergiNo
            // 
            textVergiNo.Location = new Point(675, 190);
            textVergiNo.MaxLength = 100;
            textVergiNo.Name = "textVergiNo";
            textVergiNo.Size = new Size(151, 27);
            textVergiNo.TabIndex = 6;
            textVergiNo.KeyPress += textVergiNo_KeyPress;
            // 
            // labelVergiNo
            // 
            labelVergiNo.AutoSize = true;
            labelVergiNo.Location = new Point(675, 158);
            labelVergiNo.Name = "labelVergiNo";
            labelVergiNo.Size = new Size(67, 20);
            labelVergiNo.TabIndex = 19;
            labelVergiNo.Text = "Vergi No";
            // 
            // comboBoxVergiDairesi
            // 
            comboBoxVergiDairesi.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxVergiDairesi.FormattingEnabled = true;
            comboBoxVergiDairesi.Location = new Point(476, 190);
            comboBoxVergiDairesi.Name = "comboBoxVergiDairesi";
            comboBoxVergiDairesi.Size = new Size(151, 28);
            comboBoxVergiDairesi.TabIndex = 5;
            // 
            // labelVergiDairesi
            // 
            labelVergiDairesi.AutoSize = true;
            labelVergiDairesi.Location = new Point(476, 157);
            labelVergiDairesi.Name = "labelVergiDairesi";
            labelVergiDairesi.Size = new Size(93, 20);
            labelVergiDairesi.TabIndex = 21;
            labelVergiDairesi.Text = "Vergi Dairesi";
            // 
            // HesapKartEkleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 483);
            Controls.Add(comboBoxVergiDairesi);
            Controls.Add(labelVergiDairesi);
            Controls.Add(textVergiNo);
            Controls.Add(labelVergiNo);
            Controls.Add(textAdres);
            Controls.Add(labelAdres);
            Controls.Add(comboBoxAltGrup);
            Controls.Add(labelAltGrup);
            Controls.Add(comboBoxGrup);
            Controls.Add(labelGrup);
            Controls.Add(comboBoxTur);
            Controls.Add(labelTur);
            Controls.Add(comboBoxTip);
            Controls.Add(labelTip);
            Controls.Add(textTcNo);
            Controls.Add(labelTcNo);
            Controls.Add(comboBoxIlce);
            Controls.Add(labelIlce);
            Controls.Add(buttonEkle);
            Controls.Add(textUnvan);
            Controls.Add(labelUnvan);
            Controls.Add(comboBoxSehir);
            Controls.Add(labelSehir);
            Name = "HesapKartEkleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hesap Kart Ekle";
            Load += HesapKartEkleForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelSehir;
        private ComboBox comboBoxSehir;
        private Label labelUnvan;
        private TextBox textUnvan;
        private Button buttonEkle;
        private ComboBox comboBoxIlce;
        private Label labelIlce;
        private TextBox textTcNo;
        private Label labelTcNo;
        private ComboBox comboBoxTur;
        private Label labelTur;
        private ComboBox comboBoxTip;
        private Label labelTip;
        private ComboBox comboBoxAltGrup;
        private Label labelAltGrup;
        private ComboBox comboBoxGrup;
        private Label labelGrup;
        private TextBox textAdres;
        private Label labelAdres;
        private TextBox textVergiNo;
        private Label labelVergiNo;
        private ComboBox comboBoxVergiDairesi;
        private Label labelVergiDairesi;
    }
}