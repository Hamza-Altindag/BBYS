using BBYS.Web.Models.Enums;

namespace BBYS.Web.Models.Entities;

/// <summary>Bir talebin not ve durum geçmişi — kronolojik olay akışı.</summary>
public class TalepHareketi
{
    public int Id { get; set; }

    public int TalepId { get; set; }
    public required string IslemYapanKullaniciId { get; set; }

    public HareketTuru HareketTuru { get; set; }

    /// <summary>Not metni veya işlemle ilgili açıklama.</summary>
    public string? Aciklama { get; set; }

    public TalepDurumu? EskiDurum { get; set; }
    public TalepDurumu? YeniDurum { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;

    public Talep? Talep { get; set; }
    public Kullanici? IslemYapanKullanici { get; set; }
}
