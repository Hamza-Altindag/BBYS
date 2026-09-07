namespace BBYS.Web.Models.ViewModels.Hesap;

/// <summary>Giriş yapmış kullanıcının salt-okunur temel bilgileri.</summary>
public class ProfilVM
{
    public required string AdSoyad { get; set; }
    public required string Email { get; set; }
    public string? SicilNo { get; set; }
    public string? Telefon { get; set; }
    public string? DepartmanAdi { get; set; }
    public required IList<string> Roller { get; set; }
}
