using BBYS.Web.Models.Enums;
using Xunit;

namespace BBYS.Tests;

/// <summary>
/// Etiket() metotları bilinmeyen bir değer için ToString()'e düşer (fallback).
/// Beklenen tam Türkçe metni doğrudan kontrol ediyoruz — bazı enum adları zaten
/// Türkçe kelimeyle birebir aynı olduğundan (Yeni, Beklemede, Normal, Kritik)
/// sadece "ham isimden farklı olsun" kontrolü yanıltıcı olurdu.
/// </summary>
public class EnumGorunumUzantilariTests
{
    [Theory]
    [InlineData(TalepDurumu.Yeni, "Yeni")]
    [InlineData(TalepDurumu.KontrolEdiliyor, "Kontrol Ediliyor")]
    [InlineData(TalepDurumu.UzerindeCalisiliyor, "Üzerinde Çalışılıyor")]
    [InlineData(TalepDurumu.Beklemede, "Beklemede")]
    [InlineData(TalepDurumu.Cozuldu, "Çözüldü")]
    [InlineData(TalepDurumu.Kapatildi, "Kapatıldı")]
    public void TalepDurumu_BeklenenTurkceEtiketiVerir(TalepDurumu durum, string beklenen)
    {
        Assert.Equal(beklenen, durum.Etiket());
    }

    [Theory]
    [InlineData(Oncelik.Dusuk, "Düşük")]
    [InlineData(Oncelik.Normal, "Normal")]
    [InlineData(Oncelik.Yuksek, "Yüksek")]
    [InlineData(Oncelik.Kritik, "Kritik")]
    public void Oncelik_BeklenenTurkceEtiketiVerir(Oncelik oncelik, string beklenen)
    {
        Assert.Equal(beklenen, oncelik.Etiket());
    }

    [Theory]
    [InlineData(HareketTuru.Olusturuldu, "Talep oluşturuldu")]
    [InlineData(HareketTuru.NotEklendi, "Not eklendi")]
    [InlineData(HareketTuru.DurumDegisti, "Durum değişti")]
    [InlineData(HareketTuru.Atandi, "Bilgi İşlem personeline atandı")]
    [InlineData(HareketTuru.CozumGirildi, "Çözüm girildi")]
    [InlineData(HareketTuru.Kapatildi, "Kayıt kapatıldı")]
    [InlineData(HareketTuru.YenidenAcildi, "Kayıt yeniden açıldı")]
    public void HareketTuru_BeklenenTurkceEtiketiVerir(HareketTuru hareket, string beklenen)
    {
        Assert.Equal(beklenen, hareket.Etiket());
    }
}
