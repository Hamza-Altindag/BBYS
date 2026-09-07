using BBYS.Web.Data;
using BBYS.Web.Models.Entities;
using BBYS.Web.Models.Enums;
using BBYS.Web.Models.ViewModels.Talep;
using Microsoft.EntityFrameworkCore;

namespace BBYS.Web.Services;

public class TalepService : ITalepService
{
    private readonly BbysDbContext _context;

    public TalepService(BbysDbContext context)
    {
        _context = context;
    }

    public async Task<int> OlusturAsync(string kullaniciId, int departmanId, TalepOlusturVM model)
    {
        var simdi = DateTime.Now;

        var talep = new Talep
        {
            TalepNo = await TalepNoUretAsync(),
            Baslik = model.Baslik.Trim(),
            Aciklama = model.Aciklama.Trim(),
            TalepTuru = model.TalepTuru,
            KategoriId = model.KategoriId,
            Oncelik = model.Oncelik,
            Durum = TalepDurumu.Yeni,
            Konum = model.Konum.Trim(),
            OlusturanKullaniciId = kullaniciId,
            DepartmanId = departmanId,
            OlusturulmaTarihi = simdi,
            GuncellenmeTarihi = simdi
        };

        talep.Hareketler.Add(new TalepHareketi
        {
            IslemYapanKullaniciId = kullaniciId,
            HareketTuru = HareketTuru.Olusturuldu,
            Aciklama = "Talep oluşturuldu.",
            YeniDurum = TalepDurumu.Yeni,
            Tarih = simdi
        });

        _context.Talepler.Add(talep);

        // TalepNo benzersizlik çakışması ihtimaline karşı birkaç deneme (eşzamanlı oluşturma).
        for (var deneme = 0; deneme < 3; deneme++)
        {
            try
            {
                await _context.SaveChangesAsync();
                return talep.Id;
            }
            catch (DbUpdateException) when (deneme < 2)
            {
                talep.TalepNo = await TalepNoUretAsync();
            }
        }

        throw new InvalidOperationException("Talep numarası üretilemedi, lütfen tekrar deneyin.");
    }

    public async Task<IslemSonucu> NotEkleAsync(int talepId, string kullaniciId, string not)
    {
        var talep = await _context.Talepler
            .FirstOrDefaultAsync(t => t.Id == talepId && t.OlusturanKullaniciId == kullaniciId);

        if (talep is null)
        {
            return IslemSonucu.Hata("Kayıt bulunamadı.");
        }

        if (talep.Durum == TalepDurumu.Kapatildi)
        {
            return IslemSonucu.Hata("Kapatılmış bir talebe not eklenemez.");
        }

        _context.TalepHareketleri.Add(new TalepHareketi
        {
            TalepId = talepId,
            IslemYapanKullaniciId = kullaniciId,
            HareketTuru = HareketTuru.NotEklendi,
            Aciklama = not.Trim(),
            Tarih = DateTime.Now
        });

        talep.GuncellenmeTarihi = DateTime.Now;
        await _context.SaveChangesAsync();

        return IslemSonucu.Basari();
    }

    public async Task<IslemSonucu> UzerineAlAsync(int talepId, string bilgiIslemKullaniciId)
    {
        var talep = await _context.Talepler.FindAsync(talepId);
        if (talep is null)
        {
            return IslemSonucu.Hata("Kayıt bulunamadı.");
        }

        if (talep.Durum == TalepDurumu.Kapatildi)
        {
            return IslemSonucu.Hata("Kapatılmış bir kayıt üzerine alınamaz.");
        }

        var eskiDurum = talep.Durum;
        talep.AtananKullaniciId = bilgiIslemKullaniciId;

        if (talep.Durum == TalepDurumu.Yeni)
        {
            talep.Durum = TalepDurumu.KontrolEdiliyor;
        }

        talep.GuncellenmeTarihi = DateTime.Now;

        _context.TalepHareketleri.Add(new TalepHareketi
        {
            TalepId = talepId,
            IslemYapanKullaniciId = bilgiIslemKullaniciId,
            HareketTuru = HareketTuru.Atandi,
            Aciklama = "Kayıt üzerine alındı.",
            EskiDurum = eskiDurum,
            YeniDurum = talep.Durum
        });

        await _context.SaveChangesAsync();
        return IslemSonucu.Basari();
    }

    public async Task<IslemSonucu> DurumDegistirAsync(int talepId, string kullaniciId, TalepDurumu yeniDurum, string? aciklama)
    {
        var talep = await _context.Talepler.FindAsync(talepId);
        if (talep is null)
        {
            return IslemSonucu.Hata("Kayıt bulunamadı.");
        }

        if (!DurumGecisKurali.GecisIzinliMi(talep.Durum, yeniDurum))
        {
            return IslemSonucu.Hata($"'{talep.Durum.Etiket()}' durumundan '{yeniDurum.Etiket()}' durumuna geçilemez.");
        }

        var eskiDurum = talep.Durum;
        talep.Durum = yeniDurum;
        talep.GuncellenmeTarihi = DateTime.Now;

        if (yeniDurum is TalepDurumu.Cozuldu or TalepDurumu.Kapatildi)
        {
            talep.TamamlanmaTarihi ??= DateTime.Now;
        }
        else if (eskiDurum is TalepDurumu.Cozuldu or TalepDurumu.Kapatildi)
        {
            // Yeniden açılıyor — tamamlanma tarihi artık geçerli değil.
            talep.TamamlanmaTarihi = null;
        }

        var hareketTuru = yeniDurum == TalepDurumu.Kapatildi
            ? HareketTuru.Kapatildi
            : eskiDurum == TalepDurumu.Cozuldu
                ? HareketTuru.YenidenAcildi
                : HareketTuru.DurumDegisti;

        _context.TalepHareketleri.Add(new TalepHareketi
        {
            TalepId = talepId,
            IslemYapanKullaniciId = kullaniciId,
            HareketTuru = hareketTuru,
            Aciklama = string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim(),
            EskiDurum = eskiDurum,
            YeniDurum = yeniDurum
        });

        await _context.SaveChangesAsync();
        return IslemSonucu.Basari();
    }

    public async Task<IslemSonucu> CozumGirAsync(int talepId, string kullaniciId, string cozumAciklamasi)
    {
        var talep = await _context.Talepler.FindAsync(talepId);
        if (talep is null)
        {
            return IslemSonucu.Hata("Kayıt bulunamadı.");
        }

        if (!DurumGecisKurali.GecisIzinliMi(talep.Durum, TalepDurumu.Cozuldu))
        {
            return IslemSonucu.Hata($"'{talep.Durum.Etiket()}' durumundaki bir kayıt çözüldü olarak işaretlenemez.");
        }

        var eskiDurum = talep.Durum;
        talep.CozumAciklamasi = cozumAciklamasi.Trim();
        talep.Durum = TalepDurumu.Cozuldu;
        talep.TamamlanmaTarihi = DateTime.Now;
        talep.GuncellenmeTarihi = DateTime.Now;

        _context.TalepHareketleri.Add(new TalepHareketi
        {
            TalepId = talepId,
            IslemYapanKullaniciId = kullaniciId,
            HareketTuru = HareketTuru.CozumGirildi,
            Aciklama = talep.CozumAciklamasi,
            EskiDurum = eskiDurum,
            YeniDurum = TalepDurumu.Cozuldu
        });

        await _context.SaveChangesAsync();
        return IslemSonucu.Basari();
    }

    public async Task<IslemSonucu> DestekNotEkleAsync(int talepId, string kullaniciId, string not)
    {
        var talep = await _context.Talepler.FindAsync(talepId);
        if (talep is null)
        {
            return IslemSonucu.Hata("Kayıt bulunamadı.");
        }

        _context.TalepHareketleri.Add(new TalepHareketi
        {
            TalepId = talepId,
            IslemYapanKullaniciId = kullaniciId,
            HareketTuru = HareketTuru.NotEklendi,
            Aciklama = not.Trim(),
            Tarih = DateTime.Now
        });

        talep.GuncellenmeTarihi = DateTime.Now;
        await _context.SaveChangesAsync();

        return IslemSonucu.Basari();
    }

    private async Task<string> TalepNoUretAsync()
    {
        var yil = DateTime.Now.Year;
        var onEk = $"BBYS-{yil}-";
        var sayac = await _context.Talepler.CountAsync(t => t.TalepNo.StartsWith(onEk)) + 1;
        return $"{onEk}{sayac:D6}";
    }
}
