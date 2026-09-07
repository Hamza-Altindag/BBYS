using BBYS.Web.Models.Enums;

namespace BBYS.Web.Models.ViewModels.Talep;

/// <summary>Talep geçmişinde (timeline) gösterilen tek bir olay.</summary>
public class TalepHareketiVM
{
    public DateTime Tarih { get; set; }
    public required string KullaniciAdSoyad { get; set; }
    public HareketTuru HareketTuru { get; set; }
    public string? Aciklama { get; set; }
}
