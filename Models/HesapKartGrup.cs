using System;
using System.Collections.Generic;

namespace HesapKartiApp.Models;

public partial class HesapKartGrup
{
    public int GrupId { get; set; }

    public string GrupAdi { get; set; } = null!;

    public bool? Silindi { get; set; }

    public string? SilmeNedeni { get; set; }

    public string? Kaydeden { get; set; }

    public DateTime? KayitTarihi { get; set; }

    public string? Degistiren { get; set; }

    public DateTime? DegistirmeTarihi { get; set; }

    public virtual ICollection<HesapKartAltGrup> HesapKartAltGrups { get; set; } = new List<HesapKartAltGrup>();

    public virtual ICollection<HesapKarti> HesapKartis { get; set; } = new List<HesapKarti>();
}
