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
    public partial class HesapKartTurDuzenleForm : Form
    {
        private int _turId;
        private string _kullaniciAdi;
        
        public HesapKartTurDuzenleForm(int turId, string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
            _turId = turId;
        }

        private void HesapKartTurDuzenleForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    var tur = context.HesapKartTurs.FirstOrDefault(t => t.TurId == _turId);
                    if (tur != null)
                    {
                        textHesapKartTurAdi.Text = tur.TurAdi;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }
        }

        private void buttonHesapKartTurDuzenle_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(textHesapKartTurAdi.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var context = new HesapKartiContext())
                {
                    var tur = context.HesapKartTurs.FirstOrDefault(t => t.TurId == _turId);
                    if (tur != null)
                    {
                        tur.TurAdi = textHesapKartTurAdi.Text;
                        tur.Degistiren = _kullaniciAdi;
                        tur.DegistirmeTarihi = DateTime.Now;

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
