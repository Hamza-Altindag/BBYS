using BBYS.Web.Models.Enums;

namespace BBYS.Web.Models.ViewModels.Talep;

/// <summary>Bir talebin personel tarafından görülebilecek tüm bilgileri.</summary>
public class TalepDetayVM
{
    public int Id { get; set; }
    public required string TalepNo { get; set; }
    public required string Baslik { get; set; }
    public required string Aciklama { get; set; }
    public TalepTuru TalepTuru { get; set; }
    public required string KategoriAdi { get; set; }
    public Oncelik Oncelik { get; set; }
    public TalepDurumu Durum { get; set; }
    public required string Konum { get; set; }
    public required string DepartmanAdi { get; set; }
    public string? AtananAdSoyad { get; set; }
    public DateTime OlusturulmaTarihi { get; set; }
    public DateTime GuncellenmeTarihi { get; set; }
    public DateTime? TamamlanmaTarihi { get; set; }
    public string? CozumAciklamasi { get; set; }
    public IList<TalepHareketiVM> Hareketler { get; set; } = [];
}
