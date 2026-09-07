using BBYS.Web.Models.Enums;

namespace BBYS.Web.Models.Entities;

/// <summary>Ana kayıt: bir arıza, ihtiyaç talebi veya şikayet.</summary>
public class Talep
{
    public int Id { get; set; }

    /// <summary>Personele gösterilen takip numarası (örn. BBYS-2026-000123). AŞAMA 6'da TalepService üretir.</summary>
    public required string TalepNo { get; set; }

    public required string Baslik { get; set; }
    public required string Aciklama { get; set; }

    public TalepTuru TalepTuru { get; set; }
    public int KategoriId { get; set; }
    public Oncelik Oncelik { get; set; }
    public TalepDurumu Durum { get; set; } = TalepDurumu.Yeni;

    /// <summary>Bina / kat / oda gibi konum bilgisi.</summary>
    public required string Konum { get; set; }

    public required string OlusturanKullaniciId { get; set; }
    public int DepartmanId { get; set; }

    /// <summary>Kaydı üzerine alan Bilgi İşlem personeli. Atanana kadar null.</summary>
    public string? AtananKullaniciId { get; set; }

    public string? CozumAciklamasi { get; set; }

    public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;
    public DateTime GuncellenmeTarihi { get; set; } = DateTime.Now;
    public DateTime? TamamlanmaTarihi { get; set; }

    public Kategori? Kategori { get; set; }
    public Departman? Departman { get; set; }
    public Kullanici? OlusturanKullanici { get; set; }
    public Kullanici? AtananKullanici { get; set; }

    public ICollection<TalepHareketi> Hareketler { get; set; } = new List<TalepHareketi>();
}
