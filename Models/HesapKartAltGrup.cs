using System;
using System.Collections.Generic;

namespace HesapKartiApp.Models;

public partial class HesapKartAltGrup
{
    public int AltGrupId { get; set; }

    public int GrupId { get; set; }

    public string AltGrupAdi { get; set; } = null!;

    public bool? Silindi { get; set; }

    public string? SilmeNedeni { get; set; }

    public string? Kaydeden { get; set; }

    public DateTime? KayitTarihi { get; set; }

    public string? Degistiren { get; set; }

    public DateTime? DegistirmeTarihi { get; set; }

    public virtual HesapKartGrup Grup { get; set; } = null!;

    public virtual ICollection<HesapKarti> HesapKartis { get; set; } = new List<HesapKarti>();
}
