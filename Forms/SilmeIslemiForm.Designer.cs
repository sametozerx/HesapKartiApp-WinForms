namespace HesapKartiApp.Forms
{
    partial class SilmeIslemiForm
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
            buttonEvet = new Button();
            buttonHayir = new Button();
            textSilmeNedeni = new TextBox();
            labelUyari = new Label();
            labelSilmeNedeni = new Label();
            SuspendLayout();
            // 
            // buttonEvet
            // 
            buttonEvet.Location = new Point(191, 184);
            buttonEvet.Name = "buttonEvet";
            buttonEvet.Size = new Size(94, 29);
            buttonEvet.TabIndex = 0;
            buttonEvet.Text = "Evet";
            buttonEvet.UseVisualStyleBackColor = true;
            buttonEvet.Click += buttonEvet_Click;
            // 
            // buttonHayir
            // 
            buttonHayir.Location = new Point(303, 184);
            buttonHayir.Name = "buttonHayir";
            buttonHayir.Size = new Size(94, 29);
            buttonHayir.TabIndex = 1;
            buttonHayir.Text = "Hayır";
            buttonHayir.UseVisualStyleBackColor = true;
            buttonHayir.Click += buttonHayir_Click;
            // 
            // textSilmeNedeni
            // 
            textSilmeNedeni.Location = new Point(31, 122);
            textSilmeNedeni.MaxLength = 500;
            textSilmeNedeni.Name = "textSilmeNedeni";
            textSilmeNedeni.Size = new Size(353, 27);
            textSilmeNedeni.TabIndex = 2;
            // 
            // labelUyari
            // 
            labelUyari.AutoSize = true;
            labelUyari.Location = new Point(34, 45);
            labelUyari.Name = "labelUyari";
            labelUyari.Size = new Size(303, 20);
            labelUyari.TabIndex = 3;
            labelUyari.Text = "Seçili kaydı silmek istediğinize emin misiniz?";
            // 
            // labelSilmeNedeni
            // 
            labelSilmeNedeni.AutoSize = true;
            labelSilmeNedeni.Location = new Point(34, 98);
            labelSilmeNedeni.Name = "labelSilmeNedeni";
            labelSilmeNedeni.Size = new Size(190, 20);
            labelSilmeNedeni.TabIndex = 4;
            labelSilmeNedeni.Text = "Silme nedeni (isteğe bağlı):";
            // 
            // SilmeIslemiForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(409, 234);
            Controls.Add(labelSilmeNedeni);
            Controls.Add(labelUyari);
            Controls.Add(textSilmeNedeni);
            Controls.Add(buttonHayir);
            Controls.Add(buttonEvet);
            Name = "SilmeIslemiForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Silme Onayı";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonEvet;
        private Button buttonHayir;
        private TextBox textSilmeNedeni;
        private Label labelUyari;
        private Label labelSilmeNedeni;
    }
}