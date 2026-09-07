namespace BBYS.Web.Models.Entities;

/// <summary>Arıza/talep kategorisi (Bilgisayar, Yazıcı, Ağ, ...). Yönetim tarafından güncellenebilir.</summary>
public class Kategori
{
    public int Id { get; set; }
    public required string Ad { get; set; }
    public int SiraNo { get; set; }
    public bool AktifMi { get; set; } = true;

    public ICollection<Talep> Talepler { get; set; } = new List<Talep>();
}
