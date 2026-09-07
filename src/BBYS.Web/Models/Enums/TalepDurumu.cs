namespace BBYS.Web.Models.Enums;

/// <summary>
/// Kaydın yaşam döngüsü. İzinli geçişler <see cref="BBYS.Web.Services.DurumGecisKurali"/> içinde kontrol edilir.
/// </summary>
public enum TalepDurumu
{
    Yeni = 1,
    KontrolEdiliyor = 2,
    UzerindeCalisiliyor = 3,
    Beklemede = 4,
    Cozuldu = 5,
    Kapatildi = 6
}
