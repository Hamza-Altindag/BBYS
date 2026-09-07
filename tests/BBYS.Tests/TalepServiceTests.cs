using BBYS.Web.Data;
using BBYS.Web.Models.Enums;
using BBYS.Web.Models.ViewModels.Talep;
using BBYS.Web.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BBYS.Tests;

/// <summary>
/// TalepService, her testte taze (izole) bir EF Core InMemory veritabanı kullanır —
/// gerçek SQL Server'a bağlanmaz, hızlı ve tekrarlanabilir birim testleridir.
/// </summary>
public class TalepServiceTests
{
    private static BbysDbContext YeniContext()
    {
        var options = new DbContextOptionsBuilder<BbysDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new BbysDbContext(options);
    }

    private static TalepOlusturVM OrnekTalep() => new()
    {
        Baslik = "Test başlık",
        Aciklama = "Test açıklama",
        TalepTuru = TalepTuru.Ariza,
        KategoriId = 1,
        Oncelik = Oncelik.Normal,
        Konum = "Test konum"
    };

    [Fact]
    public async Task OlusturAsync_TalepNoDogruFormatUretir()
    {
        await using var context = YeniContext();
        var servis = new TalepService(context);

        var id = await servis.OlusturAsync("kullanici-1", 1, OrnekTalep());
        var talep = await context.Talepler.FindAsync(id);

        Assert.NotNull(talep);
        Assert.Matches($@"^BBYS-{DateTime.Now.Year}-\d{{6}}$", talep!.TalepNo);
        Assert.Equal(TalepDurumu.Yeni, talep.Durum);
    }

    [Fact]
    public async Task OlusturAsync_ArdisikKayitlarFarkliNumaraAlir()
    {
        await using var context = YeniContext();
        var servis = new TalepService(context);

        var id1 = await servis.OlusturAsync("kullanici-1", 1, OrnekTalep());
        var id2 = await servis.OlusturAsync("kullanici-1", 1, OrnekTalep());

        var talep1 = await context.Talepler.FindAsync(id1);
        var talep2 = await context.Talepler.FindAsync(id2);

        Assert.NotEqual(talep1!.TalepNo, talep2!.TalepNo);
    }

    [Fact]
    public async Task OlusturAsync_OlusturulduHareketiKaydeder()
    {
        await using var context = YeniContext();
        var servis = new TalepService(context);

        var id = await servis.OlusturAsync("kullanici-1", 1, OrnekTalep());
        var hareket = await context.TalepHareketleri.SingleAsync(h => h.TalepId == id);

        Assert.Equal(HareketTuru.Olusturuldu, hareket.HareketTuru);
    }

    [Fact]
    public async Task NotEkleAsync_BaskasininKaydinaNotEklenemez()
    {
        await using var context = YeniContext();
        var servis = new TalepService(context);
        var id = await servis.OlusturAsync("sahibi", 1, OrnekTalep());

        var sonuc = await servis.NotEkleAsync(id, "baska-kullanici", "not");

        Assert.False(sonuc.Basarili);
    }

    [Fact]
    public async Task NotEkleAsync_KapatilmisKaydaNotEklenemez()
    {
        await using var context = YeniContext();
        var servis = new TalepService(context);
        var id = await servis.OlusturAsync("sahibi", 1, OrnekTalep());
        var talep = await context.Talepler.FindAsync(id);
        talep!.Durum = TalepDurumu.Kapatildi;
        await context.SaveChangesAsync();

        var sonuc = await servis.NotEkleAsync(id, "sahibi", "not");

        Assert.False(sonuc.Basarili);
    }

    [Fact]
    public async Task NotEkleAsync_SahibiAcikKaydaNotEkleyebilir()
    {
        await using var context = YeniContext();
        var servis = new TalepService(context);
        var id = await servis.OlusturAsync("sahibi", 1, OrnekTalep());

        var sonuc = await servis.NotEkleAsync(id, "sahibi", "ek bilgi");

        Assert.True(sonuc.Basarili);
        Assert.Equal(2, await context.TalepHareketleri.CountAsync(h => h.TalepId == id));
    }

    [Fact]
    public async Task UzerineAlAsync_YeniKayitKontrolEdiliyoraGecerVeAtanir()
    {
        await using var context = YeniContext();
        var servis = new TalepService(context);
        var id = await servis.OlusturAsync("sahibi", 1, OrnekTalep());

        var sonuc = await servis.UzerineAlAsync(id, "destek-1");
        var talep = await context.Talepler.FindAsync(id);

        Assert.True(sonuc.Basarili);
        Assert.Equal(TalepDurumu.KontrolEdiliyor, talep!.Durum);
        Assert.Equal("destek-1", talep.AtananKullaniciId);
    }

    [Fact]
    public async Task DurumDegistirAsync_GecersizGecisReddedilir()
    {
        await using var context = YeniContext();
        var servis = new TalepService(context);
        var id = await servis.OlusturAsync("sahibi", 1, OrnekTalep()); // Durum: Yeni

        var sonuc = await servis.DurumDegistirAsync(id, "destek-1", TalepDurumu.Cozuldu, null);
        var talep = await context.Talepler.FindAsync(id);

        Assert.False(sonuc.Basarili);
        Assert.Equal(TalepDurumu.Yeni, talep!.Durum); // durum değişmemiş olmalı
    }

    [Fact]
    public async Task CozumGirAsync_DurumuCozulduYaparVeTamamlanmaTarihiDolar()
    {
        await using var context = YeniContext();
        var servis = new TalepService(context);
        var id = await servis.OlusturAsync("sahibi", 1, OrnekTalep());
        await servis.UzerineAlAsync(id, "destek-1"); // Yeni -> KontrolEdiliyor

        var sonuc = await servis.CozumGirAsync(id, "destek-1", "Sorun giderildi.");
        var talep = await context.Talepler.FindAsync(id);

        Assert.True(sonuc.Basarili);
        Assert.Equal(TalepDurumu.Cozuldu, talep!.Durum);
        Assert.NotNull(talep.TamamlanmaTarihi);
        Assert.Equal("Sorun giderildi.", talep.CozumAciklamasi);
    }

    [Fact]
    public async Task DurumDegistirAsync_KapatmaTamamlanmaTarihiniKorur()
    {
        await using var context = YeniContext();
        var servis = new TalepService(context);
        var id = await servis.OlusturAsync("sahibi", 1, OrnekTalep());
        await servis.UzerineAlAsync(id, "destek-1");
        await servis.CozumGirAsync(id, "destek-1", "Çözüldü.");

        var sonuc = await servis.DurumDegistirAsync(id, "destek-1", TalepDurumu.Kapatildi, null);
        var talep = await context.Talepler.FindAsync(id);

        Assert.True(sonuc.Basarili);
        Assert.Equal(TalepDurumu.Kapatildi, talep!.Durum);
        Assert.NotNull(talep.TamamlanmaTarihi);
    }
}
