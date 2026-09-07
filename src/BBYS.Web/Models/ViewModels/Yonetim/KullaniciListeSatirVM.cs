namespace BBYS.Web.Models.ViewModels.Yonetim;

/// <summary>Yönetim panelindeki kullanıcı listesinde gösterilen tek bir satır.</summary>
public class KullaniciListeSatirVM
{
    public required string Id { get; set; }
    public required string AdSoyad { get; set; }
    public required string Email { get; set; }
    public string? SicilNo { get; set; }
    public string? DepartmanAdi { get; set; }
    public required string Rol { get; set; }
    public bool AktifMi { get; set; }
}
