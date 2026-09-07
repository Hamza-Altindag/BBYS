namespace BBYS.Web.Services;

/// <summary>Servis katmanından controller'a başarı/hata bilgisini taşıyan basit sonuç tipi.</summary>
public record IslemSonucu(bool Basarili, string? HataMesaji = null)
{
    public static IslemSonucu Basari() => new(true);
    public static IslemSonucu Hata(string mesaj) => new(false, mesaj);
}
