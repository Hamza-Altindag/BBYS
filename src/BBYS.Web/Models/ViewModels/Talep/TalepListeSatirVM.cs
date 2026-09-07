using BBYS.Web.Models.Enums;

namespace BBYS.Web.Models.ViewModels.Talep;

/// <summary>"Taleplerim" listesinde gösterilen tek bir satır.</summary>
public class TalepListeSatirVM
{
    public int Id { get; set; }
    public required string TalepNo { get; set; }
    public required string Baslik { get; set; }
    public required string KategoriAdi { get; set; }
    public Oncelik Oncelik { get; set; }
    public TalepDurumu Durum { get; set; }
    public DateTime OlusturulmaTarihi { get; set; }
}
