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
    public partial class MenuForm : Form
    {
        private string _kullaniciAdi;
        private LoginForm _loginForm;
        public MenuForm(LoginForm loginForm, string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
            _loginForm = loginForm;
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
            loadHesapKartlari();
            loadHesapKartTipleri();
        }



        private void tabMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMenu.SelectedTab == tabSehirTanimlari)
            {
                loadSehirler();
            }
            else if (tabMenu.SelectedTab == tabVergiDairesiTanimlari)
            {
                loadVergiDaireleri();
            }
            else if (tabMenu.SelectedTab == tabKullaniciIslemleri)
            {
                loadKullanicilar();
            }
            else if (tabMenu.SelectedTab == tabHesapKartIslemleri)
            {
                loadHesapKartlari();
            }
        }

        private void tabHesapKartMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabHesapKartMenu.SelectedTab == tabHesapKartTipTanimlari)
            {
                loadHesapKartTipleri();
            }
            else if (tabHesapKartMenu.SelectedTab == tabHesapKartTurTanimlari)
            {
                loadHesapKartTurleri();
            }
            else if (tabHesapKartMenu.SelectedTab == tabHesapKartGrupTanimlari)
            {
                loadHesapKartGruplari();
            }
            else if (tabHesapKartMenu.SelectedTab == tabHesapKartAltGrupTanimlari)
            {
                loadHesapKartAltGruplari();
            }

        }

        // Şehir Tanımları Tab

        private void btnSehirTanimlariYenile_Click(object sender, EventArgs e)
        {
            loadSehirler();
        }

        private void btnSehirTanimlariEkle_Click(object sender, EventArgs e)
        {
            using (var form = new SehirEkleForm(_kullaniciAdi))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    loadSehirler();
                }
            }

        }

        private void btnSehirTanimlariSil_Click(object sender, EventArgs e)
        {
            if (dataSehirTanimlari.CurrentRow == null)
                return;

            using (var popup = new SilmeIslemiForm())
            {
                var result = popup.ShowDialog();
                if (result == DialogResult.OK)
                {
                    int seciliId = Convert.ToInt32(dataSehirTanimlari.CurrentRow.Cells["SehirId"].Value);

                    try
                    {
                        using (var context = new HesapKartiContext())
                        {
                            var sehir = context.SehirKartis.FirstOrDefault(s => s.SehirId == seciliId);
                            if (sehir != null)
                            {
                                sehir.Silindi = true;
                                sehir.SilmeNedeni = popup.Neden;
                                sehir.Degistiren = _kullaniciAdi;
                                sehir.DegistirmeTarihi = DateTime.Now;
                                context.SaveChanges();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
                    }

                    loadSehirler();
                }
            }


        }
        private void btnSehirTanimlariDuzenle_Click(object sender, EventArgs e)
        {
            if (dataSehirTanimlari.CurrentRow == null) return;

            int seciliId = Convert.ToInt32(dataSehirTanimlari.CurrentRow.Cells["SehirId"].Value);
            using (var form = new SehirDuzenleForm(seciliId, _kullaniciAdi))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    loadSehirler();
            }

        }


        private void loadSehirler()
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    var sehirler = context.SehirKartis
                        .Where(s => s.Silindi == false)
                        .Select(s => new
                        {
                            s.SehirId,
                            s.Sehir,
                            s.SehirKodu,
                            s.Ilce,
                            s.IlceKodu,
                            s.Kaydeden,
                            s.KayitTarihi,
                            s.Degistiren,
                            s.DegistirmeTarihi
                        })
                        .ToList();

                    dataSehirTanimlari.DataSource = sehirler;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }
        }


        // Vergi Dairesi Tanımları Tab
        private void btnVergiDairesiTanimlariYenile_Click(object sender, EventArgs e)
        {
            loadVergiDaireleri();
        }

        private void btnVergiDairesiTanimlariEkle_Click(object sender, EventArgs e)
        {
            using (var form = new VergiDairesiEkleForm(_kullaniciAdi))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    loadVergiDaireleri();
                }
            }
        }

        private void btnVergiDairesiTanimlariSil_Click(object sender, EventArgs e)
        {
            if (dataVergiDairesiTanimlari.CurrentRow == null)
                return;

            using (var popup = new SilmeIslemiForm())
            {
                var result = popup.ShowDialog();
                if (result == DialogResult.OK)
                {
                    int seciliId = Convert.ToInt32(dataVergiDairesiTanimlari.CurrentRow.Cells["VergiDairesiId"].Value);

                    try
                    {
                        using (var context = new HesapKartiContext())
                        {
                            var vergiDairesi = context.VergiDairesis.FirstOrDefault(v => v.VergiDairesiId == seciliId);
                            if (vergiDairesi != null)
                            {
                                vergiDairesi.Silindi = true;
                                vergiDairesi.SilmeNedeni = popup.Neden;
                                vergiDairesi.Degistiren = _kullaniciAdi;
                                vergiDairesi.DegistirmeTarihi = DateTime.Now;
                                context.SaveChanges();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
                    }

                    loadVergiDaireleri();
                }
            }

        }

        private void btnVergiDairesiTanimlariDuzenle_Click(object sender, EventArgs e)
        {
            if (dataVergiDairesiTanimlari.CurrentRow == null) return;

            int seciliId = Convert.ToInt32(dataVergiDairesiTanimlari.CurrentRow.Cells["VergiDairesiId"].Value);
            using (var form = new VergiDairesiDuzenleForm(seciliId, _kullaniciAdi))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    loadVergiDaireleri();
            }
        }

        private void loadVergiDaireleri()
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    var vergiDaireleri = context.VergiDairesis
                        .Where(v => v.Silindi == false)
                        .Select(v => new
                        {
                            v.VergiDairesiId,
                            v.VergiDairesiAdi,
                            v.SehirKodu,
                            v.Kaydeden,
                            v.KayitTarihi,
                            v.Degistiren,
                            v.DegistirmeTarihi
                        })
                        .ToList();

                    dataVergiDairesiTanimlari.DataSource = vergiDaireleri;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }

        }

        // Hesap Kart Tip Tanımları Tab
        private void btnTipTanimlariYenile_Click(object sender, EventArgs e)
        {
            loadHesapKartTipleri();
        }

        private void btnTipTanimlariEkle_Click(object sender, EventArgs e)
        {
            using (var form = new HesapKartTipEkleForm(_kullaniciAdi))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    loadHesapKartTipleri();
                }
            }
        }

        private void btnTipTanimlariSil_Click(object sender, EventArgs e)
        {
            if (dataTipTanimlari.CurrentRow == null)
                return;

            using (var popup = new SilmeIslemiForm())
            {
                var result = popup.ShowDialog();
                if (result == DialogResult.OK)
                {
                    int seciliId = Convert.ToInt32(dataTipTanimlari.CurrentRow.Cells["TipId"].Value);

                    try
                    {
                        using (var context = new HesapKartiContext())
                        {
                            var tip = context.HesapKartTips.FirstOrDefault(t => t.TipId == seciliId);
                            if (tip != null)
                            {
                                tip.Silindi = true;
                                tip.SilmeNedeni = popup.Neden;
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

                    loadHesapKartTipleri();
                }
            }
        }

        private void btnTipTanimlariDuzenle_Click(object sender, EventArgs e)
        {
            if (dataTipTanimlari.CurrentRow == null) return;

            int seciliId = Convert.ToInt32(dataTipTanimlari.CurrentRow.Cells["TipId"].Value);
            using (var form = new HesapKartTipDuzenleForm(seciliId, _kullaniciAdi))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    loadHesapKartTipleri();
            }
        }

        private void loadHesapKartTipleri()
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    var tipler = context.HesapKartTips
                        .Where(t => t.Silindi == false)
                        .Select(t => new
                        {
                            t.TipId,
                            t.TipAdi,
                            t.Kaydeden,
                            t.KayitTarihi,
                            t.Degistiren,
                            t.DegistirmeTarihi
                        })
                        .ToList();

                    dataTipTanimlari.DataSource = tipler;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }
        }

        // Hesap Kart Türü Tanımları Tab
        private void btnTurTanimlariYenile_Click(object sender, EventArgs e)
        {
            loadHesapKartTurleri();
        }

        private void btnTurTanimlariEkle_Click(object sender, EventArgs e)
        {
            using (var form = new HesapKartTurEkleForm(_kullaniciAdi))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    loadHesapKartTurleri();
                }
            }
        }

        private void btnTurTanimlariSil_Click(object sender, EventArgs e)
        {
            if (dataTurTanimlari.CurrentRow == null)
                return;

            using (var popup = new SilmeIslemiForm())
            {
                var result = popup.ShowDialog();
                if (result == DialogResult.OK)
                {
                    int seciliId = Convert.ToInt32(dataTurTanimlari.CurrentRow.Cells["TurId"].Value);

                    try
                    {
                        using (var context = new HesapKartiContext())
                        {
                            var tur = context.HesapKartTurs.FirstOrDefault(t => t.TurId == seciliId);
                            if (tur != null)
                            {
                                tur.Silindi = true;
                                tur.SilmeNedeni = popup.Neden;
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

                    loadHesapKartTurleri();
                }
            }
        }

        private void btnTurTanimlariDuzenle_Click(object sender, EventArgs e)
        {
            if (dataTurTanimlari.CurrentRow == null) return;

            int seciliId = Convert.ToInt32(dataTurTanimlari.CurrentRow.Cells["TurId"].Value);
            using (var form = new HesapKartTurDuzenleForm(seciliId, _kullaniciAdi))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    loadHesapKartTurleri();
            }
        }

        private void loadHesapKartTurleri()
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    var turler = context.HesapKartTurs
                        .Where(t => t.Silindi == false)
                        .Select(t => new
                        {
                            t.TurId,
                            t.TurAdi,
                            t.Kaydeden,
                            t.KayitTarihi,
                            t.Degistiren,
                            t.DegistirmeTarihi
                        })
                        .ToList();

                    dataTurTanimlari.DataSource = turler;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }
        }

        // Hesap Kart Grup Tanımları Tab
        private void btnGrupTanımlariYenile_Click(object sender, EventArgs e)
        {
            loadHesapKartGruplari();
        }

        private void btnGrupTanımlariEkle_Click(object sender, EventArgs e)
        {
            using (var form = new HesapKartGrupEkleForm(_kullaniciAdi))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    loadHesapKartGruplari();
                }
            }
        }

        private void btnGrupTanımlariSil_Click(object sender, EventArgs e)
        {
            if (dataGrupTanimlari.CurrentRow == null)
                return;

            using (var popup = new SilmeIslemiForm())
            {
                var result = popup.ShowDialog();
                if (result == DialogResult.OK)
                {
                    int seciliId = Convert.ToInt32(dataGrupTanimlari.CurrentRow.Cells["GrupId"].Value);

                    try
                    {
                        using (var context = new HesapKartiContext())
                        {
                            var grup = context.HesapKartGrups.FirstOrDefault(g => g.GrupId == seciliId);
                            if (grup != null)
                            {
                                grup.Silindi = true;
                                grup.SilmeNedeni = popup.Neden;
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

                    loadHesapKartGruplari();
                }
            }
        }

        private void btnGrupTanımlariDuzenle_Click(object sender, EventArgs e)
        {
            if (dataGrupTanimlari.CurrentRow == null) return;

            int seciliId = Convert.ToInt32(dataGrupTanimlari.CurrentRow.Cells["GrupId"].Value);
            using (var form = new HesapKartGrupDuzenleForm(seciliId, _kullaniciAdi))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    loadHesapKartGruplari();
            }
        }

        private void loadHesapKartGruplari()
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    var gruplar = context.HesapKartGrups
                        .Where(g => g.Silindi == false)
                        .Select(g => new
                        {
                            g.GrupId,
                            g.GrupAdi,
                            g.Kaydeden,
                            g.KayitTarihi,
                            g.Degistiren,
                            g.DegistirmeTarihi
                        })
                        .ToList();

                    dataGrupTanimlari.DataSource = gruplar;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }
        }

        // Hesap Kart Alt Grup Tanımları Tab

        private void btnAltGrupTanimlariYenile_Click(object sender, EventArgs e)
        {
            loadHesapKartAltGruplari();
        }

        private void btnAltGrupTanimlariEkle_Click(object sender, EventArgs e)
        {
            using (var form = new HesapKartAltGrupEkleForm(_kullaniciAdi))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    loadHesapKartAltGruplari();
                }
            }
        }

        private void btnAltGrupTanimlariSil_Click(object sender, EventArgs e)
        {
            if (dataAltGrupTanimlari.CurrentRow == null)
                return;

            using (var popup = new SilmeIslemiForm())
            {
                var result = popup.ShowDialog();
                if (result == DialogResult.OK)
                {
                    int seciliId = Convert.ToInt32(dataAltGrupTanimlari.CurrentRow.Cells["AltGrupId"].Value);

                    try
                    {
                        using (var context = new HesapKartiContext())
                        {
                            var altGrup = context.HesapKartAltGrups.FirstOrDefault(a => a.AltGrupId == seciliId);
                            if (altGrup != null)
                            {
                                altGrup.Silindi = true;
                                altGrup.SilmeNedeni = popup.Neden;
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

                    loadHesapKartAltGruplari();
                }
            }
        }

        private void btnAltGrupTanimlariDuzenle_Click(object sender, EventArgs e)
        {
            if (dataAltGrupTanimlari.CurrentRow == null) return;

            int seciliId = Convert.ToInt32(dataAltGrupTanimlari.CurrentRow.Cells["AltGrupId"].Value);
            using (var form = new HesapKartAltGrupDuzenleForm(seciliId, _kullaniciAdi))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    loadHesapKartAltGruplari();
            }

        }

        private void loadHesapKartAltGruplari()
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    var altGruplar = context.HesapKartAltGrups
                        .Where(a => a.Silindi == false)
                        .Select(a => new
                        {
                            a.AltGrupId,
                            GrupAdi = a.Grup.GrupAdi,
                            a.AltGrupAdi,
                            a.Kaydeden,
                            a.KayitTarihi,
                            a.Degistiren,
                            a.DegistirmeTarihi
                        })
                        .ToList();

                    dataAltGrupTanimlari.DataSource = altGruplar;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }

        }

        // Kullanıcı İşlemleri Tab
        private void btnKullaniciIslemleriYenile_Click(object sender, EventArgs e)
        {
            loadKullanicilar();
        }

        private void btnKullaniciIslemleriEkle_Click(object sender, EventArgs e)
        {
            using (var form = new KullaniciEkleForm(_kullaniciAdi))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    loadKullanicilar();
                }
            }
        }

        private void btnKullaniciIslemleriSil_Click(object sender, EventArgs e)
        {
            if (dataKullaniciIslemleri.CurrentRow == null)
                return;

            using (var popup = new SilmeIslemiForm())
            {
                var result = popup.ShowDialog();
                if (result == DialogResult.OK)
                {
                    int seciliId = Convert.ToInt32(dataKullaniciIslemleri.CurrentRow.Cells["UserId"].Value);

                    try
                    {
                        using (var context = new HesapKartiContext())
                        {
                            var kullanici = context.Kullanicis.FirstOrDefault(k => k.UserId == seciliId);
                            if (kullanici != null)
                            {
                                kullanici.Silindi = true;
                                kullanici.SilmeNedeni = popup.Neden;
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

                    loadKullanicilar();
                }
            }
        }

        private void btnKullaniciIslemleriDuzenle_Click(object sender, EventArgs e)
        {
            if (dataKullaniciIslemleri.CurrentRow == null) return;

            int seciliId = Convert.ToInt32(dataKullaniciIslemleri.CurrentRow.Cells["UserId"].Value);
            using (var form = new KullaniciDuzenleForm(seciliId, _kullaniciAdi))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    loadKullanicilar();
            }
        }

        private void loadKullanicilar()
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    var kullanicilar = context.Kullanicis
                        .Where(k => k.Silindi == false)
                        .Select(k => new
                        {
                            k.UserId,
                            k.Ad,
                            k.Soyad,
                            k.KullaniciAdi,
                            k.Email,
                            k.TelefonNo,
                            k.Kaydeden,
                            k.KayitTarihi,
                            k.Degistiren,
                            k.DegistirmeTarihi
                        })
                        .ToList();

                    dataKullaniciIslemleri.DataSource = kullanicilar;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }
        }

        // Hesap Kart İşlemleri Tab
        private void btnHesapKartIslemleriYenile_Click(object sender, EventArgs e)
        {
            loadHesapKartlari();
        }

        private void btnHesapKartIslemleriEkle_Click(object sender, EventArgs e)
        {
            using (var form = new HesapKartEkleForm(_kullaniciAdi))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    loadHesapKartlari();
                }
            }
        }

        private void btnHesapKartIslemleriSil_Click(object sender, EventArgs e)
        {
            if (dataHesapKartiIslemleri.CurrentRow == null)
                return;

            using (var popup = new SilmeIslemiForm())
            {
                var result = popup.ShowDialog();
                if (result == DialogResult.OK)
                {
                    int seciliId = Convert.ToInt32(dataHesapKartiIslemleri.CurrentRow.Cells["KartId"].Value);

                    try
                    {
                        using (var context = new HesapKartiContext())
                        {
                            var hesapKart = context.HesapKartis.FirstOrDefault(h => h.KartId == seciliId);
                            if (hesapKart != null)
                            {
                                hesapKart.Silindi = true;
                                hesapKart.SilmeNedeni = popup.Neden;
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

                    loadHesapKartlari();
                }
            }
        }

        private void btnHesapKartIslemleriDuzenle_Click(object sender, EventArgs e)
        {
            if (dataHesapKartiIslemleri.CurrentRow == null) return;

            int seciliId = Convert.ToInt32(dataHesapKartiIslemleri.CurrentRow.Cells["KartId"].Value);
            using (var form = new HesapKartDuzenleForm(seciliId, _kullaniciAdi))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    loadHesapKartlari();
            }
        }

        private void loadHesapKartlari()
        {
            try
            {
                using (var context = new HesapKartiContext())
                {
                    var hesapKartlar = context.HesapKartis
                        .Where(h => h.Silindi == false)
                        .Select(h => new
                        {
                            h.KartId,
                            h.Unvan,
                            h.VergiNo,
                            h.Tcno,
                            h.Adres,
                            SehirAdi = h.Sehir.Sehir,
                            VergiDairesiAdi = h.VergiDairesi.VergiDairesiAdi,
                            TipAdi = h.Tip.TipAdi,
                            TurAdi = h.Tur.TurAdi,
                            GrupAdi = h.Grup.GrupAdi,
                            AltGrupAdi = h.AltGrup.AltGrupAdi,
                            h.Kaydeden,
                            h.KayitTarihi,
                            h.Degistiren,
                            h.DegistirmeTarihi
                        })
                        .ToList();

                    dataHesapKartiIslemleri.DataSource = hesapKartlar;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı veya sorgu sırasında bir hata oluştu.");
            }
        }

        private void MenuForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _loginForm.Show();
        }


    }
}
