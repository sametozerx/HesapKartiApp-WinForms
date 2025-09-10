using HesapKartiApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HesapKartiApp.Forms
{
    public partial class VergiDairesiEkleForm : Form
    {
        private string _kullaniciAdi;
        public VergiDairesiEkleForm(string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
        }

        private void buttonVergiDairesiDuzenle_Click(object sender, EventArgs e)
        {

            if (
                 string.IsNullOrWhiteSpace(textVergiDairesi.Text) ||
                 string.IsNullOrWhiteSpace(textSehirKodu.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var context = new HesapKartiContext())
                {
                    var yeniVergiDairesi = new VergiDairesi
                    {
                        VergiDairesiAdi = textVergiDairesi.Text.Trim(),
                        SehirKodu = textSehirKodu.Text.Trim(),
                        Silindi = false,
                        Kaydeden = _kullaniciAdi,
                        KayitTarihi = DateTime.Now,

                    };

                    context.VergiDairesis.Add(yeniVergiDairesi);
                    context.SaveChanges();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void textSehirKodu_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
