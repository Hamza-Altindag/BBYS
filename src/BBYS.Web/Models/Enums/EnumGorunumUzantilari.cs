namespace BBYS.Web.Models.Enums;

/// <summary>
/// Enum değerlerinin Türkçe ekran etiketi ve Bootstrap rozet (badge) sınıfı.
/// Sadece görünüm amaçlıdır, iş kuralı içermez — birden fazla view (Personel, Destek,
/// Panel) aynı etiket/renk eşlemesini kullanabilsin diye burada tek yerde tutulur.
/// </summary>
public static class EnumGorunumUzantilari
{
    public static string Etiket(this TalepDurumu durum) => durum switch
    {
        TalepDurumu.Yeni => "Yeni",
        TalepDurumu.KontrolEdiliyor => "Kontrol Ediliyor",
        TalepDurumu.UzerindeCalisiliyor => "Üzerinde Çalışılıyor",
        TalepDurumu.Beklemede => "Beklemede",
        TalepDurumu.Cozuldu => "Çözüldü",
        TalepDurumu.Kapatildi => "Kapatıldı",
        _ => durum.ToString()
    };

    public static string RozetSinifi(this TalepDurumu durum) => durum switch
    {
        TalepDurumu.Yeni => "bg-secondary",
        TalepDurumu.KontrolEdiliyor => "bg-info text-dark",
        TalepDurumu.UzerindeCalisiliyor => "bg-primary",
        TalepDurumu.Beklemede => "bg-warning text-dark",
        TalepDurumu.Cozuldu => "bg-success",
        TalepDurumu.Kapatildi => "bg-dark",
        _ => "bg-secondary"
    };

    public static string Etiket(this Oncelik oncelik) => oncelik switch
    {
        Oncelik.Dusuk => "Düşük",
        Oncelik.Normal => "Normal",
        Oncelik.Yuksek => "Yüksek",
        Oncelik.Kritik => "Kritik",
        _ => oncelik.ToString()
    };

    public static string RozetSinifi(this Oncelik oncelik) => oncelik switch
    {
        Oncelik.Dusuk => "bg-secondary",
        Oncelik.Normal => "bg-info text-dark",
        Oncelik.Yuksek => "bg-warning text-dark",
        Oncelik.Kritik => "bg-danger",
        _ => "bg-secondary"
    };

    public static string Etiket(this TalepTuru tur) => tur switch
    {
        TalepTuru.Ariza => "Arıza",
        TalepTuru.TalepIhtiyac => "Talep / İhtiyaç",
        TalepTuru.Sikayet => "Şikayet",
        _ => tur.ToString()
    };

    public static string Etiket(this HareketTuru hareket) => hareket switch
    {
        HareketTuru.Olusturuldu => "Talep oluşturuldu",
        HareketTuru.NotEklendi => "Not eklendi",
        HareketTuru.DurumDegisti => "Durum değişti",
        HareketTuru.Atandi => "Bilgi İşlem personeline atandı",
        HareketTuru.CozumGirildi => "Çözüm girildi",
        HareketTuru.Kapatildi => "Kayıt kapatıldı",
        HareketTuru.YenidenAcildi => "Kayıt yeniden açıldı",
        _ => hareket.ToString()
    };
}
