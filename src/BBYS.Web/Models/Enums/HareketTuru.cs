namespace BBYS.Web.Models.Enums;

/// <summary>Bir TalepHareketi kaydının türü — talep geçmişinde neyin yaşandığını belirtir.</summary>
public enum HareketTuru
{
    NotEklendi = 1,
    DurumDegisti = 2,
    Atandi = 3,
    CozumGirildi = 4,
    Kapatildi = 5,
    YenidenAcildi = 6,
    Olusturuldu = 7
}
