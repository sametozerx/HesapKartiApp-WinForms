using System;
using System.Collections.Generic;

namespace HesapKartiApp.Models;

public partial class HesapKarti
{
    public int KartId { get; set; }

    public string Unvan { get; set; } = null!;

    public int SehirId { get; set; }

    public int VergiDairesiId { get; set; }

    public string VergiNo { get; set; } = null!;

    public string? Tcno { get; set; }

    public string Adres { get; set; } = null!;

    public int TipId { get; set; }

    public int TurId { get; set; }

    public int GrupId { get; set; }

    public int AltGrupId { get; set; }

    public bool? Silindi { get; set; }

    public string? SilmeNedeni { get; set; }

    public string? Kaydeden { get; set; }

    public DateTime? KayitTarihi { get; set; }

    public string? Degistiren { get; set; }

    public DateTime? DegistirmeTarihi { get; set; }

    public virtual HesapKartAltGrup AltGrup { get; set; } = null!;

    public virtual HesapKartGrup Grup { get; set; } = null!;

    public virtual SehirKarti Sehir { get; set; } = null!;

    public virtual HesapKartTip Tip { get; set; } = null!;

    public virtual HesapKartTur Tur { get; set; } = null!;

    public virtual VergiDairesi VergiDairesi { get; set; } = null!;
}
