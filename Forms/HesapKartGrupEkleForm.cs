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
    public partial class HesapKartGrupEkleForm : Form
    {
        private string _kullaniciAdi;
        
        public HesapKartGrupEkleForm(string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
        }

        private void buttonHesapKartGrupEkle_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(textHesapKartGrupAdi.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var context = new HesapKartiContext())
                {
                    var yeniGrup = new HesapKartGrup
                    {
                        GrupAdi = textHesapKartGrupAdi.Text.Trim(),
                        Silindi = false,
                        Kaydeden = _kullaniciAdi,
                        KayitTarihi = DateTime.Now,
                    };

                    context.HesapKartGrups.Add(yeniGrup);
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
