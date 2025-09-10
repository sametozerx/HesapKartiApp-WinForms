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
    public partial class KullaniciDuzenleForm : Form
    {
        private int _userId;
        private string _kullaniciAdi;
        
        public KullaniciDuzenleForm(int userId, string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
            _userId = userId;
        }

        private void KullaniciDuzenleForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    var kullanici = context.Kullanicis.FirstOrDefault(k => k.UserId == _userId);
                    if (kullanici != null)
                    {
                        textAd.Text = kullanici.Ad;
                        textSoyad.Text = kullanici.Soyad;
                        textKullaniciAdi.Text = kullanici.KullaniciAdi;
                        textSifre.Text = kullanici.Sifre;
                        textEmail.Text = kullanici.Email;
                        textTelefonNo.Text = kullanici.TelefonNo;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }
        }

        private void buttonKullaniciDuzenle_Click(object sender, EventArgs e)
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

            string ad = textAd.Text.Trim();
            string soyad = textSoyad.Text.Trim();
            string kullaniciAdi = textKullaniciAdi.Text.Trim();
            string sifre = textSifre.Text.Trim();
            string email = textEmail.Text.Trim();
            string telefonNo = textTelefonNo.Text.Trim();

            try
            {
                using (var context = new HesapKartiContext())
                {
                    var kullanici = context.Kullanicis.FirstOrDefault(k => k.UserId == _userId);
                    if (kullanici != null)
                    {
                        kullanici.Ad = textAd.Text.Trim();
                        kullanici.Soyad = textSoyad.Text.Trim();
                        kullanici.KullaniciAdi = textKullaniciAdi.Text.Trim();
                        kullanici.Sifre = textSifre.Text.Trim();
                        kullanici.Email = textEmail.Text.Trim();
                        kullanici.TelefonNo = textTelefonNo.Text.Trim();
                        kullanici.Degistiren = _kullaniciAdi;
                        kullanici.DegistirmeTarihi = DateTime.Now;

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
    }
}
