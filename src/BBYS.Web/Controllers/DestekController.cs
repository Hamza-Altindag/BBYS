using BBYS.Web.Data;
using BBYS.Web.Models.Entities;
using BBYS.Web.Models.Enums;
using BBYS.Web.Models.ViewModels.Destek;
using BBYS.Web.Models.ViewModels.Talep;
using BBYS.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BBYS.Web.Controllers;

/// <summary>
/// Bilgi İşlem personelinin/yöneticinin tüm arıza-talep kayıtlarını görmesi
/// (arama/filtre ile) ve yönetmesi (üzerine alma, durum değiştirme, çözüm/not girme).
/// </summary>
[Authorize(Roles = $"{SeedData.RolBilgiIslem},{SeedData.RolAdmin}")]
public class DestekController : Controller
{
    private readonly BbysDbContext _context;
    private readonly UserManager<Kullanici> _userManager;
    private readonly ITalepService _talepService;

    public DestekController(BbysDbContext context, UserManager<Kullanici> userManager, ITalepService talepService)
    {
        _context = context;
        _userManager = userManager;
        _talepService = talepService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(DestekFiltreVM filtre)
    {
        var sorgu = _context.Talepler.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtre.Arama))
        {
            var arama = filtre.Arama.Trim();
            sorgu = sorgu.Where(t => t.Baslik.Contains(arama) || t.TalepNo.Contains(arama));
        }

        if (filtre.Durum.HasValue)
        {
            sorgu = sorgu.Where(t => t.Durum == filtre.Durum.Value);
        }

        if (filtre.KategoriId.HasValue)
        {
            sorgu = sorgu.Where(t => t.KategoriId == filtre.KategoriId.Value);
        }

        if (filtre.Oncelik.HasValue)
        {
            sorgu = sorgu.Where(t => t.Oncelik == filtre.Oncelik.Value);
        }

        if (filtre.BaslangicTarihi.HasValue)
        {
            sorgu = sorgu.Where(t => t.OlusturulmaTarihi >= filtre.BaslangicTarihi.Value.Date);
        }

        if (filtre.BitisTarihi.HasValue)
        {
            var bitisSonu = filtre.BitisTarihi.Value.Date.AddDays(1);
            sorgu = sorgu.Where(t => t.OlusturulmaTarihi < bitisSonu);
        }

        filtre.Sonuclar = await sorgu
            .OrderByDescending(t => t.Oncelik)
            .ThenByDescending(t => t.OlusturulmaTarihi)
            .Select(t => new DestekListeSatirVM
            {
                Id = t.Id,
                TalepNo = t.TalepNo,
                Baslik = t.Baslik,
                KategoriAdi = t.Kategori!.Ad,
                Oncelik = t.Oncelik,
                Durum = t.Durum,
                OlusturanAdSoyad = t.OlusturanKullanici!.Ad + " " + t.OlusturanKullanici!.Soyad,
                AtananAdSoyad = t.AtananKullanici == null ? null : t.AtananKullanici.Ad + " " + t.AtananKullanici.Soyad,
                OlusturulmaTarihi = t.OlusturulmaTarihi
            })
            .ToListAsync();

        await FiltreSecenekleriniDoldurAsync(filtre);
        return View(filtre);
    }

    public async Task<IActionResult> Detay(int id)
    {
        var talep = await _context.Talepler
            .Where(t => t.Id == id)
            .Select(t => new DestekDetayVM
            {
                Id = t.Id,
                TalepNo = t.TalepNo,
                Baslik = t.Baslik,
                Aciklama = t.Aciklama,
                TalepTuru = t.TalepTuru,
                KategoriAdi = t.Kategori!.Ad,
                Oncelik = t.Oncelik,
                Durum = t.Durum,
                Konum = t.Konum,
                DepartmanAdi = t.Departman!.Ad,
                OlusturanAdSoyad = t.OlusturanKullanici!.Ad + " " + t.OlusturanKullanici!.Soyad,
                AtananAdSoyad = t.AtananKullanici == null ? null : t.AtananKullanici.Ad + " " + t.AtananKullanici.Soyad,
                AtananKullaniciId = t.AtananKullaniciId,
                OlusturulmaTarihi = t.OlusturulmaTarihi,
                GuncellenmeTarihi = t.GuncellenmeTarihi,
                TamamlanmaTarihi = t.TamamlanmaTarihi,
                CozumAciklamasi = t.CozumAciklamasi,
                Hareketler = t.Hareketler
                    .OrderBy(h => h.Tarih)
                    .Select(h => new TalepHareketiVM
                    {
                        Tarih = h.Tarih,
                        KullaniciAdSoyad = h.IslemYapanKullanici!.Ad + " " + h.IslemYapanKullanici!.Soyad,
                        HareketTuru = h.HareketTuru,
                        Aciklama = h.Aciklama
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (talep is null)
        {
            return NotFound();
        }

        talep.DurumSecenekleri = DurumGecisKurali.IzinliHedefler(talep.Durum)
            .Select(d => new SelectListItem { Value = ((int)d).ToString(), Text = d.Etiket() });
        talep.CozulebilirMi = DurumGecisKurali.GecisIzinliMi(talep.Durum, TalepDurumu.Cozuldu);

        return View(talep);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UzerineAl(int id)
    {
        var kullaniciId = _userManager.GetUserId(User)!;
        var sonuc = await _talepService.UzerineAlAsync(id, kullaniciId);
        TempData[sonuc.Basarili ? "Basarili" : "Hata"] = sonuc.Basarili ? "Kayıt üzerinize alındı." : sonuc.HataMesaji;
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DurumDegistir(int id, TalepDurumu yeniDurum, string? aciklama)
    {
        var kullaniciId = _userManager.GetUserId(User)!;
        var sonuc = await _talepService.DurumDegistirAsync(id, kullaniciId, yeniDurum, aciklama);
        TempData[sonuc.Basarili ? "Basarili" : "Hata"] = sonuc.Basarili ? "Durum güncellendi." : sonuc.HataMesaji;
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CozumGir(int id, string cozumAciklamasi)
    {
        if (string.IsNullOrWhiteSpace(cozumAciklamasi))
        {
            TempData["Hata"] = "Çözüm açıklaması boş olamaz.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        var kullaniciId = _userManager.GetUserId(User)!;
        var sonuc = await _talepService.CozumGirAsync(id, kullaniciId, cozumAciklamasi);
        TempData[sonuc.Basarili ? "Basarili" : "Hata"] = sonuc.Basarili ? "Çözüm kaydedildi, talep çözüldü olarak işaretlendi." : sonuc.HataMesaji;
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NotEkle(int id, string not)
    {
        if (string.IsNullOrWhiteSpace(not))
        {
            TempData["Hata"] = "Not boş olamaz.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        var kullaniciId = _userManager.GetUserId(User)!;
        var sonuc = await _talepService.DestekNotEkleAsync(id, kullaniciId, not);
        TempData[sonuc.Basarili ? "Basarili" : "Hata"] = sonuc.Basarili ? "Not eklendi." : sonuc.HataMesaji;
        return RedirectToAction(nameof(Detay), new { id });
    }

    private async Task FiltreSecenekleriniDoldurAsync(DestekFiltreVM filtre)
    {
        filtre.DurumSecenekleri = Enum.GetValues<TalepDurumu>()
            .Select(d => new SelectListItem { Value = ((int)d).ToString(), Text = d.Etiket(), Selected = filtre.Durum == d });

        filtre.OncelikSecenekleri = Enum.GetValues<Oncelik>()
            .Select(o => new SelectListItem { Value = ((int)o).ToString(), Text = o.Etiket(), Selected = filtre.Oncelik == o });

        filtre.KategoriSecenekleri = await _context.Kategoriler
            .OrderBy(k => k.SiraNo)
            .Select(k => new SelectListItem { Value = k.Id.ToString(), Text = k.Ad, Selected = filtre.KategoriId == k.Id })
            .ToListAsync();
    }
}
