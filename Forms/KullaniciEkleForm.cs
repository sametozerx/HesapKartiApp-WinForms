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
    public partial class KullaniciEkleForm : Form
    {
        private string _kullaniciAdi;
        public KullaniciEkleForm(string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
        }

        private void buttonKullaniciEkle_Click(object sender, EventArgs e)
        {

            if (
                  string.IsNullOrWhiteSpace(textAd.Text) ||
                  string.IsNullOrWhiteSpace(textSoyad.Text) ||
                  string.IsNullOrWhiteSpace(textKullaniciAdi.Text) ||
                  string.IsNullOrWhiteSpace(textSifre.Text) ||
                  string.IsNullOrWhiteSpace(textEmail.Text) ||
                  string.IsNullOrWhiteSpace(textTelefonNo.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

        
            try
            {
                using (var context = new HesapKartiContext())
                {
                    var yeniKullanici = new Kullanici
                    {
                        Ad = textAd.Text.Trim(),
                        Soyad = textSoyad.Text.Trim(),
                        KullaniciAdi = textKullaniciAdi.Text.Trim(),
                        Sifre = textSifre.Text.Trim(),
                        Email = textEmail.Text.Trim(),
                        TelefonNo = textTelefonNo.Text.Trim(),
                        Silindi = false,
                        Kaydeden = _kullaniciAdi,
                        KayitTarihi = DateTime.Now,
                    };

                    context.Kullanicis.Add(yeniKullanici);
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
    }
}
