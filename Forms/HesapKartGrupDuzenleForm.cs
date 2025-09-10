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
    public partial class HesapKartGrupDuzenleForm : Form
    {
        private int _grupId;
        private string _kullaniciAdi;
        
        public HesapKartGrupDuzenleForm(int grupId, string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
            _grupId = grupId;
        }

        private void HesapKartGrupDuzenleForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    var grup = context.HesapKartGrups.FirstOrDefault(g => g.GrupId == _grupId);
                    if (grup != null)
                    {
                        textHesapKartGrupAdi.Text = grup.GrupAdi;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }
        }

        private void buttonHesapKartGrupDuzenle_Click(object sender, EventArgs e)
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
                    var grup = context.HesapKartGrups.FirstOrDefault(g => g.GrupId == _grupId);
                    if (grup != null)
                    {
                        grup.GrupAdi = textHesapKartGrupAdi.Text;
                        grup.Degistiren = _kullaniciAdi;
                        grup.DegistirmeTarihi = DateTime.Now;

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
