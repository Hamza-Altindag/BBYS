using BBYS.Web.Models.Enums;
using BBYS.Web.Models.ViewModels.Talep;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BBYS.Web.Models.ViewModels.Destek;

/// <summary>Destek panelindeki talep detay sayfası — personel görünümünden farklı olarak
/// oluşturan/atanan kişi bilgisi ve durum/atama/çözüm işlemleri içerir.</summary>
public class DestekDetayVM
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
    public required string OlusturanAdSoyad { get; set; }
    public string? AtananAdSoyad { get; set; }
    public string? AtananKullaniciId { get; set; }
    public DateTime OlusturulmaTarihi { get; set; }
    public DateTime GuncellenmeTarihi { get; set; }
    public DateTime? TamamlanmaTarihi { get; set; }
    public string? CozumAciklamasi { get; set; }
    public IList<TalepHareketiVM> Hareketler { get; set; } = [];

    /// <summary>Mevcut duruma göre geçilebilecek durumlar (DurumGecisKurali'ndan).</summary>
    public IEnumerable<SelectListItem> DurumSecenekleri { get; set; } = [];

    public bool CozulebilirMi { get; set; }
}
