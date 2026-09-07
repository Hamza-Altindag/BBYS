using System.ComponentModel.DataAnnotations;
using BBYS.Web.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BBYS.Web.Models.ViewModels.Talep;

public class TalepOlusturVM
{
    [Required(ErrorMessage = "Başlık zorunludur.")]
    [StringLength(150, ErrorMessage = "Başlık en fazla 150 karakter olabilir.")]
    [Display(Name = "Başlık")]
    public string Baslik { get; set; } = string.Empty;

    [Required(ErrorMessage = "Açıklama zorunludur.")]
    [StringLength(2000, ErrorMessage = "Açıklama en fazla 2000 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string Aciklama { get; set; } = string.Empty;

    [Display(Name = "Talep Türü")]
    public TalepTuru TalepTuru { get; set; } = TalepTuru.Ariza;

    [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
    [Display(Name = "Kategori")]
    public int KategoriId { get; set; }

    [Display(Name = "Öncelik")]
    public Oncelik Oncelik { get; set; } = Oncelik.Normal;

    [Required(ErrorMessage = "Konum bilgisi zorunludur.")]
    [StringLength(200, ErrorMessage = "Konum en fazla 200 karakter olabilir.")]
    [Display(Name = "Konum (bina / kat / oda)")]
    public string Konum { get; set; } = string.Empty;

    // Formdaki seçim listeleri — controller tarafından doldurulur, model binding'e dahil değildir.
    public IEnumerable<SelectListItem> KategoriSecenekleri { get; set; } = [];
    public IEnumerable<SelectListItem> TurSecenekleri { get; set; } = [];
    public IEnumerable<SelectListItem> OncelikSecenekleri { get; set; } = [];
}
