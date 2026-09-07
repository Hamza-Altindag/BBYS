using BBYS.Web.Data;
using BBYS.Web.Models.Enums;
using BBYS.Web.Models.ViewModels.Panel;
using Microsoft.EntityFrameworkCore;

namespace BBYS.Web.Services;

public class DashboardService : IDashboardService
{
    private readonly BbysDbContext _context;

    public DashboardService(BbysDbContext context)
    {
        _context = context;
    }

    public async Task<PanelOzetVM> OzetGetirAsync()
    {
        var durumSayilari = await _context.Talepler
            .GroupBy(t => t.Durum)
            .Select(g => new { Durum = g.Key, Sayi = g.Count() })
            .ToListAsync();

        int Say(TalepDurumu durum) => durumSayilari.FirstOrDefault(g => g.Durum == durum)?.Sayi ?? 0;

        var acikYuksekKritik = await _context.Talepler.CountAsync(t =>
            (t.Oncelik == Oncelik.Yuksek || t.Oncelik == Oncelik.Kritik) && t.Durum != TalepDurumu.Kapatildi);

        return new PanelOzetVM
        {
            Toplam = durumSayilari.Sum(g => g.Sayi),
            Yeni = Say(TalepDurumu.Yeni),
            KontrolEdiliyor = Say(TalepDurumu.KontrolEdiliyor),
            UzerindeCalisiliyor = Say(TalepDurumu.UzerindeCalisiliyor),
            Beklemede = Say(TalepDurumu.Beklemede),
            Cozuldu = Say(TalepDurumu.Cozuldu),
            Kapatildi = Say(TalepDurumu.Kapatildi),
            AcikYuksekKritikSayisi = acikYuksekKritik
        };
    }
}
