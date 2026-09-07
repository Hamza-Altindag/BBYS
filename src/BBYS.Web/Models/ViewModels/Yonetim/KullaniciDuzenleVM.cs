using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BBYS.Web.Models.ViewModels.Yonetim;

public class KullaniciDuzenleVM
{
    public required string Id { get; set; }

    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir.")]
    [Display(Name = "Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(100, ErrorMessage = "Soyad en fazla 100 karakter olabilir.")]
    [Display(Name = "Soyad")]
    public string Soyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [Display(Name = "E-posta (kurumsal giriş adresi)")]
    public string Email { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "Sicil no en fazla 20 karakter olabilir.")]
    [Display(Name = "Sicil No")]
    public string? SicilNo { get; set; }

    [Phone(ErrorMessage = "Geçerli bir telefon numarası girin.")]
    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [Required(ErrorMessage = "Departman seçimi zorunludur.")]
    [Display(Name = "Departman")]
    public int DepartmanId { get; set; }

    [Required(ErrorMessage = "Rol seçimi zorunludur.")]
    [Display(Name = "Rol")]
    public string Rol { get; set; } = string.Empty;

    public IEnumerable<SelectListItem> DepartmanSecenekleri { get; set; } = [];
    public IEnumerable<SelectListItem> RolSecenekleri { get; set; } = [];
}
