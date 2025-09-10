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
    public partial class HesapKartEkleForm : Form
    {
        private string _kullaniciAdi;
        public HesapKartEkleForm(string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
        }

        private void HesapKartEkleForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    // Şehirler
                    var sehirler = context.SehirKartis
                        .Where(s => s.Silindi == false)
                        .GroupBy(s => s.Sehir)
                        .Select(g => new { SehirId = g.First().SehirId, Sehir = g.Key })
                        .OrderBy(s => s.Sehir)
                        .ToList();
                    comboBoxSehir.DataSource = sehirler;
                    comboBoxSehir.DisplayMember = "Sehir";
                    comboBoxSehir.ValueMember = "SehirId";

                    // Tipler
                    var tipler = context.HesapKartTips
                        .Where(t => t.Silindi == false)
                        .Select(t => new { TipId = t.TipId, TipAdi = t.TipAdi })
                        .ToList();
                    comboBoxTip.DataSource = tipler;
                    comboBoxTip.DisplayMember = "TipAdi";
                    comboBoxTip.ValueMember = "TipId";

                    // Türler
                    var turler = context.HesapKartTurs
                        .Where(t => t.Silindi == false)
                        .Select(t => new { TurId = t.TurId, TurAdi = t.TurAdi })
                        .ToList();
                    comboBoxTur.DataSource = turler;
                    comboBoxTur.DisplayMember = "TurAdi";
                    comboBoxTur.ValueMember = "TurId";

                    // Gruplar
                    var gruplar = context.HesapKartGrups
                        .Where(g => g.Silindi == false)
                        .Select(g => new { GrupId = g.GrupId, GrupAdi = g.GrupAdi })
                        .ToList();
                    comboBoxGrup.DataSource = gruplar;
                    comboBoxGrup.DisplayMember = "GrupAdi";
                    comboBoxGrup.ValueMember = "GrupId";

                    // Comboboxları boş getirmek için
                    comboBoxSehir.SelectedIndex = -1;
                    comboBoxIlce.SelectedIndex = -1;
                    comboBoxTip.SelectedIndex = -1;
                    comboBoxTur.SelectedIndex = -1;
                    comboBoxGrup.SelectedIndex = -1;
                    comboBoxAltGrup.SelectedIndex = -1;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }

        }

        private void buttonEkle_Click(object sender, EventArgs e)
        {
        

            try
            {
                using (var context = new HesapKartiContext())
                {
                    if (comboBoxSehir.SelectedValue == null ||
                        comboBoxVergiDairesi.SelectedValue == null ||
                        comboBoxTip.SelectedValue == null ||
                        comboBoxTur.SelectedValue == null ||
                        comboBoxGrup.SelectedValue == null || 
                        comboBoxAltGrup.SelectedValue == null ||
                        string.IsNullOrWhiteSpace(textUnvan.Text) ||
                        string.IsNullOrWhiteSpace(textAdres.Text) ||
                        string.IsNullOrWhiteSpace(textVergiNo.Text)
                        )
                    {
                        MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var sehirId = context.SehirKartis
                        .Where(s => s.Silindi == false && s.Sehir == comboBoxSehir.Text && s.Ilce == comboBoxIlce.Text)
                        .Select(s => (int?)s.SehirId)
                        .FirstOrDefault();

                    if (sehirId == null)
                    {
                        MessageBox.Show("Lütfen geçerli bir şehir ve ilçe seçiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var yeniHesapKart = new HesapKarti
                    {
                        Unvan = textUnvan.Text.Trim(),
                        SehirId = sehirId.Value,
                        VergiDairesiId = (int)comboBoxVergiDairesi.SelectedValue,
                        Tcno = textTcNo.Text.Trim(),
                        Adres = textAdres.Text.Trim(),
                        VergiNo = textVergiNo.Text.Trim(),
                        TipId = (int)comboBoxTip.SelectedValue,
                        TurId = (int)comboBoxTur.SelectedValue,
                        GrupId = (int)comboBoxGrup.SelectedValue,
                        AltGrupId = (int)comboBoxAltGrup.SelectedValue,
                        Silindi = false,
                        Kaydeden = _kullaniciAdi,
                        KayitTarihi = DateTime.Now,
                    };

                    context.HesapKartis.Add(yeniHesapKart);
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



        private void comboBoxSehir_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxSehir.SelectedValue == null || !(comboBoxSehir.SelectedValue is int))
                return;

            string secilenSehirAd = comboBoxSehir.Text;

            try
            {
                using (var context = new HesapKartiContext())
                {
                    //ilçeler Comboboxu doldurmak için
                    var ilceler = context.SehirKartis
                        .Where(s => s.Sehir == secilenSehirAd && s.Silindi == false)
                        .Select(s => new { s.SehirId, s.Ilce })
                        .ToList();

                    if (ilceler != null)
                    {
                        comboBoxIlce.DataSource = ilceler;
                        comboBoxIlce.DisplayMember = "Ilce";
                        comboBoxIlce.ValueMember = "SehirId";

                    }

                    //Vergi Daireleri Comboboxu doldurmak için
                    string? sehirKodu = context.SehirKartis
                      .Where(s => s.Sehir == secilenSehirAd && s.Silindi == false)
                      .Select(s => s.SehirKodu)
                      .FirstOrDefault();

                    if (sehirKodu != null)
                    {

                        var vergiDaireleri = context.VergiDairesis
                           .Where(v => v.SehirKodu == sehirKodu && v.Silindi == false)
                           .Select(v => new { v.VergiDairesiId, v.VergiDairesiAdi })
                           .ToList();

                        comboBoxVergiDairesi.DataSource = vergiDaireleri;
                        comboBoxVergiDairesi.DisplayMember = "VergiDairesiAdi";
                        comboBoxVergiDairesi.ValueMember = "VergiDairesiId";
                    }



                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }



        }

        private void comboBoxGrup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxGrup.SelectedValue == null || !(comboBoxGrup.SelectedValue is int))
                return;

            int secilenGrupId = (int)comboBoxGrup.SelectedValue;

            try
            {
                using (var context = new HesapKartiContext())
                {
                    var altGruplar = context.HesapKartAltGrups
                        .Where(a => a.GrupId == secilenGrupId && a.Silindi == false)
                        .Select(a => new { AltGrupId = a.AltGrupId, AltGrupAdi = a.AltGrupAdi })
                        .ToList();

                    comboBoxAltGrup.DataSource = altGruplar;
                    comboBoxAltGrup.DisplayMember = "AltGrupAdi";
                    comboBoxAltGrup.ValueMember = "AltGrupId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }

        }

        private void textTcNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textVergiNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
