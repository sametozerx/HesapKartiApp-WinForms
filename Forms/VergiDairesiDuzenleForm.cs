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
    public partial class VergiDairesiDuzenleForm : Form
    {
        private int _vergiDairesiId;
        private string _kullaniciAdi;

        public VergiDairesiDuzenleForm(int vergiDairesiId, string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
            _vergiDairesiId = vergiDairesiId;
        }

        private void VergiDairesiDuzenleForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    var vergiDairesi = context.VergiDairesis.FirstOrDefault(v => v.VergiDairesiId == _vergiDairesiId);
                    if (vergiDairesi != null)
                    {
                        textVergiDairesi.Text = vergiDairesi.VergiDairesiAdi;
                        textSehirKodu.Text = vergiDairesi.SehirKodu;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }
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
                    var vergiDairesi = context.VergiDairesis.FirstOrDefault(v => v.VergiDairesiId == _vergiDairesiId);
                    if (vergiDairesi != null)
                    {
                        vergiDairesi.VergiDairesiAdi = textVergiDairesi.Text.Trim();
                        vergiDairesi.SehirKodu = textSehirKodu.Text.Trim();
                        vergiDairesi.Degistiren = _kullaniciAdi;
                        vergiDairesi.DegistirmeTarihi = DateTime.Now;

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
    }
}
