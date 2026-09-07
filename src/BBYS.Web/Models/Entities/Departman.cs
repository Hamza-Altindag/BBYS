namespace BBYS.Web.Models.Entities;

/// <summary>Belediye birimi (örn. Fen İşleri, Yazı İşleri).</summary>
public class Departman
{
    public int Id { get; set; }
    public required string Ad { get; set; }
    public bool AktifMi { get; set; } = true;

    public ICollection<Kullanici> Kullanicilar { get; set; } = new List<Kullanici>();
    public ICollection<Talep> Talepler { get; set; } = new List<Talep>();
}
