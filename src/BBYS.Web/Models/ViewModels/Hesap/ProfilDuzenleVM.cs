using System.ComponentModel.DataAnnotations;

namespace BBYS.Web.Models.ViewModels.Hesap;

/// <summary>
/// Kullanıcının kendi düzenleyebileceği alanlar. E-posta, sicil no ve departman
/// bilgisi burada yer almaz — bunlar Bilgi İşlem/Admin tarafından yönetilir.
/// </summary>
public class ProfilDuzenleVM
{
    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir.")]
    [Display(Name = "Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(100, ErrorMessage = "Soyad en fazla 100 karakter olabilir.")]
    [Display(Name = "Soyad")]
    public string Soyad { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Geçerli bir telefon numarası girin.")]
    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }
}
