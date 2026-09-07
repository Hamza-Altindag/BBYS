using BBYS.Web.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BBYS.Web.Data;

/// <summary>
/// BBYS veritabanına erişim noktası. IdentityDbContext'ten türer çünkü Kullanici,
/// ASP.NET Core Identity'nin IdentityUser sınıfını genişletir (AspNetUsers/AspNetRoles vb.
/// tabloları da bu sayede otomatik gelir).
/// </summary>
public class BbysDbContext : IdentityDbContext<Kullanici>
{
    public BbysDbContext(DbContextOptions<BbysDbContext> options) : base(options)
    {
    }

    public DbSet<Departman> Departmanlar => Set<Departman>();
    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Talep> Talepler => Set<Talep>();
    public DbSet<TalepHareketi> TalepHareketleri => Set<TalepHareketi>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ---- Kullanici (AspNetUsers'ı genişletir) ----
        builder.Entity<Kullanici>(e =>
        {
            e.Property(k => k.Ad).HasMaxLength(100).IsRequired();
            e.Property(k => k.Soyad).HasMaxLength(100).IsRequired();
            e.Property(k => k.SicilNo).HasMaxLength(20);

            // SicilNo girildiğinde benzersiz olmalı; boş (null) kullanıcılarda çakışma olmasın.
            e.HasIndex(k => k.SicilNo).IsUnique().HasFilter("[SicilNo] IS NOT NULL");

            e.HasOne(k => k.Departman)
                .WithMany(d => d.Kullanicilar)
                .HasForeignKey(k => k.DepartmanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ---- Departman ----
        builder.Entity<Departman>(e =>
        {
            e.Property(d => d.Ad).HasMaxLength(150).IsRequired();
            e.HasIndex(d => d.Ad).IsUnique();
        });

        // ---- Kategori ----
        builder.Entity<Kategori>(e =>
        {
            e.Property(k => k.Ad).HasMaxLength(100).IsRequired();
            e.HasIndex(k => k.Ad).IsUnique();
        });

        // ---- Talep ----
        builder.Entity<Talep>(e =>
        {
            e.Property(t => t.TalepNo).HasMaxLength(20).IsRequired();
            e.HasIndex(t => t.TalepNo).IsUnique();

            e.Property(t => t.Baslik).HasMaxLength(150).IsRequired();
            e.Property(t => t.Aciklama).HasMaxLength(2000).IsRequired();
            e.Property(t => t.Konum).HasMaxLength(200).IsRequired();
            e.Property(t => t.CozumAciklamasi).HasMaxLength(2000);

            // Filtreleme/dashboard sorgularında sık kullanılan alanlar.
            e.HasIndex(t => t.Durum);
            e.HasIndex(t => t.Oncelik);
            e.HasIndex(t => t.OlusturulmaTarihi);

            e.HasOne(t => t.Kategori)
                .WithMany(k => k.Talepler)
                .HasForeignKey(t => t.KategoriId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(t => t.Departman)
                .WithMany(d => d.Talepler)
                .HasForeignKey(t => t.DepartmanId)
                .OnDelete(DeleteBehavior.Restrict);

            // Kullanici'ya iki farklı FK (Olusturan / Atanan) — cascade döngüsü oluşmaması için
            // ikisi de Restrict (kullanıcı silinmez, pasife çekilir; bkz. Kullanici.AktifMi).
            e.HasOne(t => t.OlusturanKullanici)
                .WithMany(k => k.OlusturduguTalepler)
                .HasForeignKey(t => t.OlusturanKullaniciId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(t => t.AtananKullanici)
                .WithMany(k => k.AtandigiTalepler)
                .HasForeignKey(t => t.AtananKullaniciId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ---- TalepHareketi ----
        builder.Entity<TalepHareketi>(e =>
        {
            e.Property(h => h.Aciklama).HasMaxLength(1000);

            e.HasIndex(h => h.TalepId);

            // Bir talep silinirse (uygulamada yapılmaz, ama şema düzeyinde) geçmişi de silinir.
            e.HasOne(h => h.Talep)
                .WithMany(t => t.Hareketler)
                .HasForeignKey(h => h.TalepId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(h => h.IslemYapanKullanici)
                .WithMany(k => k.TalepHareketleri)
                .HasForeignKey(h => h.IslemYapanKullaniciId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
