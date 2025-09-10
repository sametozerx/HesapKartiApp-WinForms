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
    public partial class HesapKartAltGrupEkleForm : Form
    {
        private string _kullaniciAdi;
        public HesapKartAltGrupEkleForm(string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
        }

        private void HesapKartAltGrupEkleForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    var gruplar = context.HesapKartGrups
                        .Where(g => g.Silindi == false)
                        .Select(g => new { g.GrupId, g.GrupAdi })
                        .ToList();

                    comboBoxGruplar.DataSource = gruplar;
                    comboBoxGruplar.DisplayMember = "GrupAdi"; 
                    comboBoxGruplar.ValueMember = "GrupId";
                    comboBoxGruplar.SelectedIndex = -1;
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }
        }

        private void buttonHesapKartAltGrupEkle_Click(object sender, EventArgs e)
        {

            if (
                  comboBoxGruplar.SelectedValue == null ||
                  string.IsNullOrWhiteSpace(textAltGrupAdi.Text)
                 )
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
         

            try
            {
                using (var context = new HesapKartiContext())
                {
                    var yeniAltGrup = new HesapKartAltGrup
                    {
                        GrupId = (int)comboBoxGruplar.SelectedValue,
                        AltGrupAdi = textAltGrupAdi.Text.Trim(),
                        Silindi = false,
                        Kaydeden = _kullaniciAdi,
                        KayitTarihi = DateTime.Now,
                    };

                    context.HesapKartAltGrups.Add(yeniAltGrup);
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
