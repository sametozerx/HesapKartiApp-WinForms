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
    public partial class HesapKartDuzenleForm : Form
    {
        private int _kartId;
        private string _kullaniciAdi;
        public HesapKartDuzenleForm(int kartId, string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
            _kartId = kartId;
        }

        private void HesapKartDuzenleForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    // Şehirler 
                    var hesapKart = context.HesapKartis.FirstOrDefault(h => h.KartId == _kartId);
                    var mevcutSehirId = hesapKart.SehirId;

                    var sehirler = context.SehirKartis
                        .Where(s => s.Silindi == false)
                        .AsEnumerable()
                        .GroupBy(s => s.Sehir)
                        .Select(g =>
                        {
                            var match = g.FirstOrDefault(x => x.SehirId == mevcutSehirId);
                            var pick = match ?? g.First();
                            return new { SehirId = pick.SehirId, Sehir = g.Key };
                        })
                        .OrderBy(x => x.Sehir)
                        .ToList();

                    comboBoxSehir.DisplayMember = "Sehir";
                    comboBoxSehir.ValueMember = "SehirId";
                    comboBoxSehir.DataSource = sehirler;


                    // İlçe ve vergi dairesi yükleme 

                    string secilenSehirAdi = comboBoxSehir.Text;

                    var ilceler = context.SehirKartis
                        .Where(s => s.Sehir == secilenSehirAdi && s.Silindi == false)
                        .Select(s => new { s.SehirId, s.Ilce })
                        .ToList();

                    if (ilceler != null)
                    {
                        comboBoxIlce.DataSource = ilceler;
                        comboBoxIlce.DisplayMember = "Ilce";
                        comboBoxIlce.ValueMember = "SehirId";
                    }


                    // Vergi Daireleri Comboboxu doldurmak için
                    string? sehirKodu = context.SehirKartis
                        .Where(s => s.Sehir == secilenSehirAdi && s.Silindi == false)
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

                    // Alt gruplar
                    var altGruplar = context.HesapKartAltGrups
                        .Where(a => a.Silindi == false && a.GrupId == hesapKart.GrupId)
                        .Select(a => new { AltGrupId = a.AltGrupId, AltGrupAdi = a.AltGrupAdi })
                        .ToList();
                    comboBoxAltGrup.DataSource = altGruplar;
                    comboBoxAltGrup.DisplayMember = "AltGrupAdi";
                    comboBoxAltGrup.ValueMember = "AltGrupId";

                    // kutuları doldurmak
                    textUnvan.Text = hesapKart.Unvan;
                    textTcNo.Text = hesapKart.Tcno;
                    textAdres.Text = hesapKart.Adres;
                    textVergiNo.Text = hesapKart.VergiNo;
                    comboBoxSehir.SelectedValue = hesapKart.SehirId;
                    comboBoxVergiDairesi.SelectedValue = hesapKart.VergiDairesiId;
                    comboBoxIlce.SelectedValue = hesapKart.SehirId;
                    comboBoxTip.SelectedValue = hesapKart.TipId;
                    comboBoxTur.SelectedValue = hesapKart.TurId;
                    comboBoxGrup.SelectedValue = hesapKart.GrupId;
                    comboBoxAltGrup.SelectedValue = hesapKart.AltGrupId;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }
        }

        private void buttonDuzenle_Click(object sender, EventArgs e)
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

                    var hesapKart = context.HesapKartis.FirstOrDefault(h => h.KartId == _kartId);
                    if (hesapKart != null)
                    {
                        hesapKart.Unvan = textUnvan.Text.Trim();
                        hesapKart.SehirId = (int)comboBoxIlce.SelectedValue;
                        hesapKart.VergiDairesiId = (int)comboBoxVergiDairesi.SelectedValue;
                        hesapKart.Tcno = textTcNo.Text.Trim();
                        hesapKart.Adres = textAdres.Text.Trim();
                        hesapKart.VergiNo = textVergiNo.Text.Trim();
                        hesapKart.TipId = (int)comboBoxTip.SelectedValue;
                        hesapKart.TurId = (int)comboBoxTur.SelectedValue;
                        hesapKart.GrupId = (int)comboBoxGrup.SelectedValue;
                        hesapKart.AltGrupId = (int)comboBoxAltGrup.SelectedValue;
                        hesapKart.Degistiren = _kullaniciAdi;
                        hesapKart.DegistirmeTarihi = DateTime.Now;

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

        private void comboBoxSehir_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxSehir.SelectedValue == null || !(comboBoxSehir.SelectedValue is int))
                return;

            string secilenSehirAdi = comboBoxSehir.Text;

            try
            {
                using (var context = new HesapKartiContext())
                {
                    // İlçeler Comboboxu doldurmak için
                    var ilceler = context.SehirKartis
                        .Where(s => s.Sehir == secilenSehirAdi && s.Silindi == false)
                        .Select(s => new { s.SehirId, s.Ilce })
                        .ToList();

                    if (ilceler != null)
                    {

                        comboBoxIlce.DataSource = ilceler;
                        comboBoxIlce.DisplayMember = "Ilce";
                        comboBoxIlce.ValueMember = "SehirId";
                    }



                    // Vergi Daireleri Comboboxu doldurmak için
                    string? sehirKodu = context.SehirKartis
                        .Where(s => s.Sehir == secilenSehirAdi && s.Silindi == false)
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
