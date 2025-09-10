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
    public partial class HesapKartAltGrupDuzenleForm : Form
    {
        private int _altGrupId;
        private string _kullaniciAdi;
        public HesapKartAltGrupDuzenleForm(int altGrupId, string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
            _altGrupId = altGrupId;
        }

        private void HesapKartAltGrupDuzenleForm_Load(object sender, EventArgs e)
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
                    comboBoxGruplar.ValueMember = "GrupID";

                    var altGrup = context.HesapKartAltGrups.FirstOrDefault(a => a.AltGrupId == _altGrupId);
                    if (altGrup != null)
                    {
                        textAltGrupAdi.Text = altGrup.AltGrupAdi;
                        comboBoxGruplar.SelectedValue = altGrup.GrupId;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }
        }

        private void buttonHesapKartAltGrupDuzenle_Click(object sender, EventArgs e)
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
                   
                    var altGrup = context.HesapKartAltGrups.FirstOrDefault(a => a.AltGrupId == _altGrupId);
                    if (altGrup != null)
                    {
                        altGrup.AltGrupAdi = textAltGrupAdi.Text;
                        altGrup.GrupId = (int)comboBoxGruplar.SelectedValue;
                        altGrup.Degistiren = _kullaniciAdi;
                        altGrup.DegistirmeTarihi = DateTime.Now;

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
