using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace HesapKartiApp.Models;

public partial class HesapKartiContext : DbContext
{
    public HesapKartiContext()
    {
    }

    public HesapKartiContext(DbContextOptions<HesapKartiContext> options)
        : base(options)
    {
    }

    public virtual DbSet<HesapKartAltGrup> HesapKartAltGrups { get; set; }

    public virtual DbSet<HesapKartGrup> HesapKartGrups { get; set; }

    public virtual DbSet<HesapKartTip> HesapKartTips { get; set; }

    public virtual DbSet<HesapKartTur> HesapKartTurs { get; set; }

    public virtual DbSet<HesapKarti> HesapKartis { get; set; }

    public virtual DbSet<Kullanici> Kullanicis { get; set; }

    public virtual DbSet<SehirKarti> SehirKartis { get; set; }

    public virtual DbSet<VergiDairesi> VergiDairesis { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=HesapKartiDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HesapKartAltGrup>(entity =>
        {
            entity.HasKey(e => e.AltGrupId).HasName("PK__HesapKar__735486285CCAA6E8");

            entity.ToTable("HesapKartAltGrup");

            entity.Property(e => e.AltGrupId).HasColumnName("AltGrupID");
            entity.Property(e => e.AltGrupAdi).HasMaxLength(100);
            entity.Property(e => e.Degistiren).HasMaxLength(50);
            entity.Property(e => e.DegistirmeTarihi).HasColumnType("datetime");
            entity.Property(e => e.GrupId).HasColumnName("GrupID");
            entity.Property(e => e.Kaydeden).HasMaxLength(50);
            entity.Property(e => e.KayitTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Silindi).HasDefaultValue(false);
            entity.Property(e => e.SilmeNedeni).HasMaxLength(500);

            entity.HasOne(d => d.Grup).WithMany(p => p.HesapKartAltGrups)
                .HasForeignKey(d => d.GrupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HesapKart__GrupI__6383C8BA");
        });

        modelBuilder.Entity<HesapKartGrup>(entity =>
        {
            entity.HasKey(e => e.GrupId).HasName("PK__HesapKar__8111F2DD6793A170");

            entity.ToTable("HesapKartGrup");

            entity.Property(e => e.GrupId).HasColumnName("GrupID");
            entity.Property(e => e.Degistiren).HasMaxLength(50);
            entity.Property(e => e.DegistirmeTarihi).HasColumnType("datetime");
            entity.Property(e => e.GrupAdi).HasMaxLength(100);
            entity.Property(e => e.Kaydeden).HasMaxLength(50);
            entity.Property(e => e.KayitTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Silindi).HasDefaultValue(false);
            entity.Property(e => e.SilmeNedeni).HasMaxLength(500);
        });

        modelBuilder.Entity<HesapKartTip>(entity =>
        {
            entity.HasKey(e => e.TipId).HasName("PK__HesapKar__2DB1A1A875ECEE13");

            entity.ToTable("HesapKartTip");

            entity.Property(e => e.TipId).HasColumnName("TipID");
            entity.Property(e => e.Degistiren).HasMaxLength(50);
            entity.Property(e => e.DegistirmeTarihi).HasColumnType("datetime");
            entity.Property(e => e.Kaydeden).HasMaxLength(50);
            entity.Property(e => e.KayitTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Silindi).HasDefaultValue(false);
            entity.Property(e => e.SilmeNedeni).HasMaxLength(500);
            entity.Property(e => e.TipAdi).HasMaxLength(100);
        });

        modelBuilder.Entity<HesapKartTur>(entity =>
        {
            entity.HasKey(e => e.TurId).HasName("PK__HesapKar__A1DF5E7AF3497421");

            entity.ToTable("HesapKartTur");

            entity.Property(e => e.TurId).HasColumnName("TurID");
            entity.Property(e => e.Degistiren).HasMaxLength(50);
            entity.Property(e => e.DegistirmeTarihi).HasColumnType("datetime");
            entity.Property(e => e.Kaydeden).HasMaxLength(50);
            entity.Property(e => e.KayitTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Silindi).HasDefaultValue(false);
            entity.Property(e => e.SilmeNedeni).HasMaxLength(500);
            entity.Property(e => e.TurAdi).HasMaxLength(100);
        });

        modelBuilder.Entity<HesapKarti>(entity =>
        {
            entity.HasKey(e => e.KartId).HasName("PK__HesapKar__88CAE03D7F649135");

            entity.ToTable("HesapKarti");

            entity.Property(e => e.KartId).HasColumnName("KartID");
            entity.Property(e => e.Adres).HasMaxLength(500);
            entity.Property(e => e.AltGrupId).HasColumnName("AltGrupID");
            entity.Property(e => e.Degistiren).HasMaxLength(50);
            entity.Property(e => e.DegistirmeTarihi).HasColumnType("datetime");
            entity.Property(e => e.GrupId).HasColumnName("GrupID");
            entity.Property(e => e.Kaydeden).HasMaxLength(50);
            entity.Property(e => e.KayitTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SehirId).HasColumnName("SehirID");
            entity.Property(e => e.Silindi).HasDefaultValue(false);
            entity.Property(e => e.SilmeNedeni).HasMaxLength(500);
            entity.Property(e => e.Tcno)
                .HasMaxLength(11)
                .HasColumnName("TCNo");
            entity.Property(e => e.TipId).HasColumnName("TipID");
            entity.Property(e => e.TurId).HasColumnName("TurID");
            entity.Property(e => e.Unvan).HasMaxLength(100);
            entity.Property(e => e.VergiDairesiId).HasColumnName("VergiDairesiID");
            entity.Property(e => e.VergiNo).HasMaxLength(100);

            entity.HasOne(d => d.AltGrup).WithMany(p => p.HesapKartis)
                .HasForeignKey(d => d.AltGrupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HesapKart__AltGr__6D0D32F4");

            entity.HasOne(d => d.Grup).WithMany(p => p.HesapKartis)
                .HasForeignKey(d => d.GrupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HesapKart__GrupI__6C190EBB");

            entity.HasOne(d => d.Sehir).WithMany(p => p.HesapKartis)
                .HasForeignKey(d => d.SehirId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HesapKart__Sehir__68487DD7");

            entity.HasOne(d => d.Tip).WithMany(p => p.HesapKartis)
                .HasForeignKey(d => d.TipId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HesapKart__TipID__6A30C649");

            entity.HasOne(d => d.Tur).WithMany(p => p.HesapKartis)
                .HasForeignKey(d => d.TurId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HesapKart__TurID__6B24EA82");

            entity.HasOne(d => d.VergiDairesi).WithMany(p => p.HesapKartis)
                .HasForeignKey(d => d.VergiDairesiId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HesapKart__Vergi__693CA210");
        });

        modelBuilder.Entity<Kullanici>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Kullanic__1788CCAC2494C881");

            entity.ToTable("Kullanici");

            entity.HasIndex(e => e.KullaniciAdi, "UQ__Kullanic__5BAE6A759B32E310").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Ad).HasMaxLength(100);
            entity.Property(e => e.Degistiren).HasMaxLength(50);
            entity.Property(e => e.DegistirmeTarihi).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Kaydeden).HasMaxLength(50);
            entity.Property(e => e.KayitTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.KullaniciAdi).HasMaxLength(50);
            entity.Property(e => e.Sifre).HasMaxLength(100);
            entity.Property(e => e.Silindi).HasDefaultValue(false);
            entity.Property(e => e.SilmeNedeni).HasMaxLength(500);
            entity.Property(e => e.Soyad).HasMaxLength(100);
            entity.Property(e => e.TelefonNo).HasMaxLength(20);
        });

        modelBuilder.Entity<SehirKarti>(entity =>
        {
            entity.HasKey(e => e.SehirId).HasName("PK__SehirKar__D1E8748B08B1C3CC");

            entity.ToTable("SehirKarti");

            entity.Property(e => e.SehirId).HasColumnName("SehirID");
            entity.Property(e => e.Degistiren).HasMaxLength(50);
            entity.Property(e => e.DegistirmeTarihi).HasColumnType("datetime");
            entity.Property(e => e.Ilce).HasMaxLength(100);
            entity.Property(e => e.IlceKodu).HasMaxLength(10);
            entity.Property(e => e.Kaydeden).HasMaxLength(50);
            entity.Property(e => e.KayitTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Sehir).HasMaxLength(100);
            entity.Property(e => e.SehirKodu).HasMaxLength(10);
            entity.Property(e => e.Silindi).HasDefaultValue(false);
            entity.Property(e => e.SilmeNedeni).HasMaxLength(500);
        });

        modelBuilder.Entity<VergiDairesi>(entity =>
        {
            entity.HasKey(e => e.VergiDairesiId).HasName("PK__VergiDai__F204775A481D22EF");

            entity.ToTable("VergiDairesi");

            entity.Property(e => e.VergiDairesiId).HasColumnName("VergiDairesiID");
            entity.Property(e => e.Degistiren).HasMaxLength(50);
            entity.Property(e => e.DegistirmeTarihi).HasColumnType("datetime");
            entity.Property(e => e.Kaydeden).HasMaxLength(50);
            entity.Property(e => e.KayitTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SehirKodu).HasMaxLength(10);
            entity.Property(e => e.Silindi).HasDefaultValue(false);
            entity.Property(e => e.SilmeNedeni).HasMaxLength(500);
            entity.Property(e => e.VergiDairesiAdi).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
