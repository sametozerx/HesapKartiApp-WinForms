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
    public partial class SehirEkleForm : Form
    {
        private string _kullaniciAdi;
        public SehirEkleForm(string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
        }

        private void buttonSehirEkle_Click(object sender, EventArgs e)
        {

            if (
                  string.IsNullOrWhiteSpace(textSehir.Text) ||
                  string.IsNullOrWhiteSpace(textSehirKodu.Text) ||
                  string.IsNullOrWhiteSpace(textIlce.Text) ||
                  string.IsNullOrWhiteSpace(textIlceKodu.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var context = new HesapKartiContext())
                {
                    var yeniSehir = new SehirKarti
                    {
                        Sehir = textSehir.Text.Trim(),
                        SehirKodu = textSehirKodu.Text.Trim(),
                        Ilce = textIlce.Text.Trim(),
                        IlceKodu = textIlceKodu.Text.Trim(),
                        Silindi = false,
                        Kaydeden = _kullaniciAdi,
                        KayitTarihi = DateTime.Now,

                    };

                    context.SehirKartis.Add(yeniSehir);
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

        private void textIlceKodu_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
