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
    public partial class SehirDuzenleForm : Form
    {
        private int _sehirId;
        private string _kullaniciAdi;
        public SehirDuzenleForm(int sehirId, string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
            _sehirId = sehirId;
        }

        private void SehirDuzenleForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    var sehir = context.SehirKartis.FirstOrDefault(s => s.SehirId == _sehirId);
                    if (sehir != null)
                    {
                        textSehir.Text = sehir.Sehir;
                        textSehirKodu.Text = sehir.SehirKodu;
                        textIlce.Text = sehir.Ilce;
                        textIlceKodu.Text = sehir.IlceKodu;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }
        }

        private void buttonSehirDuzenle_Click(object sender, EventArgs e)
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
                    var sehir = context.SehirKartis.FirstOrDefault(s => s.SehirId == _sehirId);
                    if (sehir != null)
                    {
                        sehir.Sehir = textSehir.Text.Trim();
                        sehir.SehirKodu = textSehirKodu.Text.Trim();
                        sehir.Ilce = textIlce.Text.Trim();
                        sehir.IlceKodu = textIlceKodu.Text.Trim();
                        sehir.Degistiren = _kullaniciAdi;
                        sehir.DegistirmeTarihi = DateTime.Now;

                        context.SaveChanges();
                    }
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
