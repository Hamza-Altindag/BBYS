using System.ComponentModel.DataAnnotations;

namespace BBYS.Web.Models.ViewModels.Talep;

public class NotEkleVM
{
    [Required]
    public int TalepId { get; set; }

    [Required(ErrorMessage = "Not boş olamaz.")]
    [StringLength(1000, ErrorMessage = "Not en fazla 1000 karakter olabilir.")]
    [Display(Name = "Not")]
    public string Not { get; set; } = string.Empty;
}
