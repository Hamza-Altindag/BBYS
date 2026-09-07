using BBYS.Web.Models.Enums;

namespace BBYS.Web.Services;

/// <summary>
/// Bir talebin hangi durumdan hangi duruma geçebileceğini tek yerde tanımlar.
/// Hem TalepService'in geçiş isteklerini reddetmesi hem de Destek panelindeki
/// durum seçim listesinin doldurulması bunu kullanır.
/// </summary>
public static class DurumGecisKurali
{
    private static readonly Dictionary<TalepDurumu, TalepDurumu[]> Gecisler = new()
    {
        [TalepDurumu.Yeni] = [TalepDurumu.KontrolEdiliyor],
        [TalepDurumu.KontrolEdiliyor] = [TalepDurumu.UzerindeCalisiliyor, TalepDurumu.Beklemede, TalepDurumu.Cozuldu],
        [TalepDurumu.UzerindeCalisiliyor] = [TalepDurumu.Beklemede, TalepDurumu.Cozuldu],
        [TalepDurumu.Beklemede] = [TalepDurumu.UzerindeCalisiliyor, TalepDurumu.Cozuldu],
        [TalepDurumu.Cozuldu] = [TalepDurumu.Kapatildi, TalepDurumu.UzerindeCalisiliyor],
        [TalepDurumu.Kapatildi] = []
    };

    public static bool GecisIzinliMi(TalepDurumu eskiDurum, TalepDurumu yeniDurum) =>
        eskiDurum != yeniDurum && Gecisler.TryGetValue(eskiDurum, out var izinliler) && izinliler.Contains(yeniDurum);

    public static IEnumerable<TalepDurumu> IzinliHedefler(TalepDurumu eskiDurum) =>
        Gecisler.TryGetValue(eskiDurum, out var izinliler) ? izinliler : [];
}
