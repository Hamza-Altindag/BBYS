using System.ComponentModel.DataAnnotations;
using BBYS.Web.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BBYS.Web.Models.ViewModels.Destek;

/// <summary>Destek panelindeki arama/filtre kriterleri + sonuç listesi tek modelde (GET formu).</summary>
public class DestekFiltreVM
{
    [Display(Name = "Ara (başlık / talep no)")]
    public string? Arama { get; set; }

    [Display(Name = "Durum")]
    public TalepDurumu? Durum { get; set; }

    [Display(Name = "Kategori")]
    public int? KategoriId { get; set; }

    [Display(Name = "Öncelik")]
    public Oncelik? Oncelik { get; set; }

    [Display(Name = "Başlangıç Tarihi")]
    [DataType(DataType.Date)]
    public DateTime? BaslangicTarihi { get; set; }

    [Display(Name = "Bitiş Tarihi")]
    [DataType(DataType.Date)]
    public DateTime? BitisTarihi { get; set; }

    public IEnumerable<SelectListItem> DurumSecenekleri { get; set; } = [];
    public IEnumerable<SelectListItem> KategoriSecenekleri { get; set; } = [];
    public IEnumerable<SelectListItem> OncelikSecenekleri { get; set; } = [];

    public IList<DestekListeSatirVM> Sonuclar { get; set; } = [];
}
