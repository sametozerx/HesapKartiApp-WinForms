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
    public partial class HesapKartTipDuzenleForm : Form
    {
        private int _tipId;
        private string _kullaniciAdi;
        
        public HesapKartTipDuzenleForm(int tipId, string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
            _tipId = tipId;
        }

        private void HesapKartTipDuzenleForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    var tip = context.HesapKartTips.FirstOrDefault(t => t.TipId == _tipId);
                    if (tip != null)
                    {
                        textHesapKartTip.Text = tip.TipAdi;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }
        }

        private void buttonHesapKartTipDuzenle_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(textHesapKartTip.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var context = new HesapKartiContext())
                {
                    var tip = context.HesapKartTips.FirstOrDefault(t => t.TipId == _tipId);
                    if (tip != null)
                    {
                        tip.TipAdi = textHesapKartTip.Text;
                        tip.Degistiren = _kullaniciAdi;
                        tip.DegistirmeTarihi = DateTime.Now;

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
