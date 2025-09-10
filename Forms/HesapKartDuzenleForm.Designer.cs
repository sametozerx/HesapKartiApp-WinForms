namespace HesapKartiApp.Forms
{
    partial class HesapKartDuzenleForm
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
            comboBoxVergiDairesi = new ComboBox();
            labelVergiDairesi = new Label();
            textVergiNo = new TextBox();
            labelVergiNo = new Label();
            textAdres = new TextBox();
            labelAdres = new Label();
            comboBoxAltGrup = new ComboBox();
            labelAltGrup = new Label();
            comboBoxGrup = new ComboBox();
            labelGrup = new Label();
            comboBoxTur = new ComboBox();
            labelTur = new Label();
            comboBoxTip = new ComboBox();
            labelTip = new Label();
            textTcNo = new TextBox();
            labelTcNo = new Label();
            comboBoxIlce = new ComboBox();
            labelIlce = new Label();
            buttonDuzenle = new Button();
            textUnvan = new TextBox();
            labelUnvan = new Label();
            comboBoxSehir = new ComboBox();
            labelSehir = new Label();
            SuspendLayout();
            // 
            // comboBoxVergiDairesi
            // 
            comboBoxVergiDairesi.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxVergiDairesi.FormattingEnabled = true;
            comboBoxVergiDairesi.Location = new Point(475, 188);
            comboBoxVergiDairesi.Name = "comboBoxVergiDairesi";
            comboBoxVergiDairesi.Size = new Size(151, 28);
            comboBoxVergiDairesi.TabIndex = 30;
            // 
            // labelVergiDairesi
            // 
            labelVergiDairesi.AutoSize = true;
            labelVergiDairesi.Location = new Point(475, 155);
            labelVergiDairesi.Name = "labelVergiDairesi";
            labelVergiDairesi.Size = new Size(93, 20);
            labelVergiDairesi.TabIndex = 44;
            labelVergiDairesi.Text = "Vergi Dairesi";
            // 
            // textVergiNo
            // 
            textVergiNo.Location = new Point(674, 188);
            textVergiNo.MaxLength = 100;
            textVergiNo.Name = "textVergiNo";
            textVergiNo.Size = new Size(151, 27);
            textVergiNo.TabIndex = 31;
            textVergiNo.KeyPress += textVergiNo_KeyPress;
            // 
            // labelVergiNo
            // 
            labelVergiNo.AutoSize = true;
            labelVergiNo.Location = new Point(674, 156);
            labelVergiNo.Name = "labelVergiNo";
            labelVergiNo.Size = new Size(67, 20);
            labelVergiNo.TabIndex = 43;
            labelVergiNo.Text = "Vergi No";
            // 
            // textAdres
            // 
            textAdres.Location = new Point(475, 78);
            textAdres.MaxLength = 500;
            textAdres.Name = "textAdres";
            textAdres.Size = new Size(350, 27);
            textAdres.TabIndex = 26;
            // 
            // labelAdres
            // 
            labelAdres.AutoSize = true;
            labelAdres.Location = new Point(475, 46);
            labelAdres.Name = "labelAdres";
            labelAdres.Size = new Size(47, 20);
            labelAdres.TabIndex = 42;
            labelAdres.Text = "Adres";
            // 
            // comboBoxAltGrup
            // 
            comboBoxAltGrup.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxAltGrup.FormattingEnabled = true;
            comboBoxAltGrup.Location = new Point(674, 305);
            comboBoxAltGrup.Name = "comboBoxAltGrup";
            comboBoxAltGrup.Size = new Size(151, 28);
            comboBoxAltGrup.TabIndex = 37;
            // 
            // labelAltGrup
            // 
            labelAltGrup.AutoSize = true;
            labelAltGrup.Location = new Point(674, 272);
            labelAltGrup.Name = "labelAltGrup";
            labelAltGrup.Size = new Size(141, 20);
            labelAltGrup.TabIndex = 41;
            labelAltGrup.Tag = "";
            labelAltGrup.Text = "Hesap Kart Alt Grup";
            // 
            // comboBoxGrup
            // 
            comboBoxGrup.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGrup.FormattingEnabled = true;
            comboBoxGrup.Location = new Point(475, 305);
            comboBoxGrup.Name = "comboBoxGrup";
            comboBoxGrup.Size = new Size(151, 28);
            comboBoxGrup.TabIndex = 36;
            comboBoxGrup.SelectedIndexChanged += comboBoxGrup_SelectedIndexChanged;
            // 
            // labelGrup
            // 
            labelGrup.AutoSize = true;
            labelGrup.Location = new Point(475, 272);
            labelGrup.Name = "labelGrup";
            labelGrup.Size = new Size(118, 20);
            labelGrup.TabIndex = 40;
            labelGrup.Text = "Hesap Kart Grup";
            // 
            // comboBoxTur
            // 
            comboBoxTur.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTur.FormattingEnabled = true;
            comboBoxTur.Location = new Point(259, 305);
            comboBoxTur.Name = "comboBoxTur";
            comboBoxTur.Size = new Size(151, 28);
            comboBoxTur.TabIndex = 34;
            // 
            // labelTur
            // 
            labelTur.AutoSize = true;
            labelTur.Location = new Point(259, 272);
            labelTur.Name = "labelTur";
            labelTur.Size = new Size(107, 20);
            labelTur.TabIndex = 39;
            labelTur.Text = "Hesap Kart Tür";
            // 
            // comboBoxTip
            // 
            comboBoxTip.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTip.FormattingEnabled = true;
            comboBoxTip.Location = new Point(57, 305);
            comboBoxTip.Name = "comboBoxTip";
            comboBoxTip.Size = new Size(151, 28);
            comboBoxTip.TabIndex = 32;
            // 
            // labelTip
            // 
            labelTip.AutoSize = true;
            labelTip.Location = new Point(57, 272);
            labelTip.Name = "labelTip";
            labelTip.Size = new Size(107, 20);
            labelTip.TabIndex = 35;
            labelTip.Text = "Hesap Kart Tip";
            // 
            // textTcNo
            // 
            textTcNo.Location = new Point(259, 78);
            textTcNo.MaxLength = 11;
            textTcNo.Name = "textTcNo";
            textTcNo.Size = new Size(151, 27);
            textTcNo.TabIndex = 24;
            textTcNo.KeyPress += textTcNo_KeyPress;
            // 
            // labelTcNo
            // 
            labelTcNo.AutoSize = true;
            labelTcNo.Location = new Point(260, 46);
            labelTcNo.Name = "labelTcNo";
            labelTcNo.Size = new Size(168, 20);
            labelTcNo.TabIndex = 33;
            labelTcNo.Text = "TC No (Şahıs firması ise)";
            // 
            // comboBoxIlce
            // 
            comboBoxIlce.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxIlce.FormattingEnabled = true;
            comboBoxIlce.Location = new Point(259, 188);
            comboBoxIlce.Name = "comboBoxIlce";
            comboBoxIlce.Size = new Size(151, 28);
            comboBoxIlce.TabIndex = 28;
            // 
            // labelIlce
            // 
            labelIlce.AutoSize = true;
            labelIlce.Location = new Point(259, 155);
            labelIlce.Name = "labelIlce";
            labelIlce.Size = new Size(32, 20);
            labelIlce.TabIndex = 29;
            labelIlce.Text = "İlçe";
            // 
            // buttonDuzenle
            // 
            buttonDuzenle.Location = new Point(387, 407);
            buttonDuzenle.Name = "buttonDuzenle";
            buttonDuzenle.Size = new Size(94, 29);
            buttonDuzenle.TabIndex = 38;
            buttonDuzenle.Text = "Düzenle";
            buttonDuzenle.UseVisualStyleBackColor = true;
            buttonDuzenle.Click += buttonDuzenle_Click;
            // 
            // textUnvan
            // 
            textUnvan.Location = new Point(58, 78);
            textUnvan.MaxLength = 100;
            textUnvan.Name = "textUnvan";
            textUnvan.Size = new Size(150, 27);
            textUnvan.TabIndex = 23;
            // 
            // labelUnvan
            // 
            labelUnvan.AutoSize = true;
            labelUnvan.Location = new Point(58, 46);
            labelUnvan.Name = "labelUnvan";
            labelUnvan.Size = new Size(50, 20);
            labelUnvan.TabIndex = 25;
            labelUnvan.Text = "Unvan";
            // 
            // comboBoxSehir
            // 
            comboBoxSehir.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSehir.FormattingEnabled = true;
            comboBoxSehir.Location = new Point(57, 188);
            comboBoxSehir.Name = "comboBoxSehir";
            comboBoxSehir.Size = new Size(151, 28);
            comboBoxSehir.TabIndex = 27;
            comboBoxSehir.SelectedIndexChanged += comboBoxSehir_SelectedIndexChanged;
            // 
            // labelSehir
            // 
            labelSehir.AutoSize = true;
            labelSehir.Location = new Point(57, 155);
            labelSehir.Name = "labelSehir";
            labelSehir.Size = new Size(42, 20);
            labelSehir.TabIndex = 22;
            labelSehir.Text = "Şehir";
            // 
            // HesapKartDuzenleForm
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
            Controls.Add(buttonDuzenle);
            Controls.Add(textUnvan);
            Controls.Add(labelUnvan);
            Controls.Add(comboBoxSehir);
            Controls.Add(labelSehir);
            Name = "HesapKartDuzenleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hesap Kart Düzenle";
            Load += HesapKartDuzenleForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxVergiDairesi;
        private Label labelVergiDairesi;
        private TextBox textVergiNo;
        private Label labelVergiNo;
        private TextBox textAdres;
        private Label labelAdres;
        private ComboBox comboBoxAltGrup;
        private Label labelAltGrup;
        private ComboBox comboBoxGrup;
        private Label labelGrup;
        private ComboBox comboBoxTur;
        private Label labelTur;
        private ComboBox comboBoxTip;
        private Label labelTip;
        private TextBox textTcNo;
        private Label labelTcNo;
        private ComboBox comboBoxIlce;
        private Label labelIlce;
        private Button buttonDuzenle;
        private TextBox textUnvan;
        private Label labelUnvan;
        private ComboBox comboBoxSehir;
        private Label labelSehir;
    }
}