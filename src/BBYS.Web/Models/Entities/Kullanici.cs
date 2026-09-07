using Microsoft.AspNetCore.Identity;

namespace BBYS.Web.Models.Entities;

/// <summary>
/// Sisteme giriş yapan personel. ASP.NET Core Identity'nin IdentityUser sınıfını genişletir;
/// Email, PasswordHash, giriş bilgileri Identity tarafından yönetilir (AŞAMA 4).
/// </summary>
public class Kullanici : IdentityUser
{
    public required string Ad { get; set; }
    public required string Soyad { get; set; }

    /// <summary>Personel sicil numarası. Opsiyonel, girildiğinde benzersizdir.</summary>
    public string? SicilNo { get; set; }

    public int? DepartmanId { get; set; }

    /// <summary>Pasif kullanıcı giriş yapamaz (personel ayrıldığında silmek yerine pasife çekilir).</summary>
    public bool AktifMi { get; set; } = true;

    public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

    public Departman? Departman { get; set; }

    public ICollection<Talep> OlusturduguTalepler { get; set; } = new List<Talep>();
    public ICollection<Talep> AtandigiTalepler { get; set; } = new List<Talep>();
    public ICollection<TalepHareketi> TalepHareketleri { get; set; } = new List<TalepHareketi>();
}
