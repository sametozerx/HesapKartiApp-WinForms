using System;
using System.Collections.Generic;

namespace HesapKartiApp.Models;

public partial class HesapKartTur
{
    public int TurId { get; set; }

    public string TurAdi { get; set; } = null!;

    public bool? Silindi { get; set; }

    public string? SilmeNedeni { get; set; }

    public string? Kaydeden { get; set; }

    public DateTime? KayitTarihi { get; set; }

    public string? Degistiren { get; set; }

    public DateTime? DegistirmeTarihi { get; set; }

    public virtual ICollection<HesapKarti> HesapKartis { get; set; } = new List<HesapKarti>();
}
