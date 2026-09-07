using BBYS.Web.Models.Enums;
using BBYS.Web.Services;
using Xunit;

namespace BBYS.Tests;

public class DurumGecisKuraliTests
{
    [Theory]
    [InlineData(TalepDurumu.Yeni, TalepDurumu.KontrolEdiliyor, true)]
    [InlineData(TalepDurumu.Yeni, TalepDurumu.Cozuldu, false)]
    [InlineData(TalepDurumu.Yeni, TalepDurumu.Yeni, false)]
    [InlineData(TalepDurumu.KontrolEdiliyor, TalepDurumu.UzerindeCalisiliyor, true)]
    [InlineData(TalepDurumu.KontrolEdiliyor, TalepDurumu.Beklemede, true)]
    [InlineData(TalepDurumu.KontrolEdiliyor, TalepDurumu.Cozuldu, true)]
    [InlineData(TalepDurumu.KontrolEdiliyor, TalepDurumu.Yeni, false)]
    [InlineData(TalepDurumu.UzerindeCalisiliyor, TalepDurumu.Beklemede, true)]
    [InlineData(TalepDurumu.UzerindeCalisiliyor, TalepDurumu.Cozuldu, true)]
    [InlineData(TalepDurumu.Beklemede, TalepDurumu.UzerindeCalisiliyor, true)]
    [InlineData(TalepDurumu.Beklemede, TalepDurumu.Cozuldu, true)]
    [InlineData(TalepDurumu.Cozuldu, TalepDurumu.Kapatildi, true)]
    [InlineData(TalepDurumu.Cozuldu, TalepDurumu.UzerindeCalisiliyor, true)]
    [InlineData(TalepDurumu.Cozuldu, TalepDurumu.Yeni, false)]
    [InlineData(TalepDurumu.Kapatildi, TalepDurumu.Yeni, false)]
    [InlineData(TalepDurumu.Kapatildi, TalepDurumu.UzerindeCalisiliyor, false)]
    public void GecisIzinliMi_BeklenenSonucuVerir(TalepDurumu eski, TalepDurumu yeni, bool beklenen)
    {
        Assert.Equal(beklenen, DurumGecisKurali.GecisIzinliMi(eski, yeni));
    }

    [Fact]
    public void Kapatildi_HicbirDurumaGecemez()
    {
        Assert.Empty(DurumGecisKurali.IzinliHedefler(TalepDurumu.Kapatildi));
    }

    [Fact]
    public void Yeni_SadeceKontrolEdiliyoraGecebilir()
    {
        var hedefler = DurumGecisKurali.IzinliHedefler(TalepDurumu.Yeni);
        Assert.Equal([TalepDurumu.KontrolEdiliyor], hedefler);
    }
}
