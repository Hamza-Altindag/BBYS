using BBYS.Web.Data;
using BBYS.Web.Models.Entities;
using BBYS.Web.Models.Enums;
using BBYS.Web.Models.ViewModels.Talep;
using BBYS.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BBYS.Web.Controllers;

/// <summary>
/// Belediye personelinin kendi arıza/talep kayıtlarını oluşturması ve görüntülemesi.
/// Herhangi bir personel (rol farketmeksizin) kendi taleplerine erişebilir; başkasının
/// kaydına asla erişemez — bu kontrol sorgu seviyesinde yapılır (sadece [Authorize] yetmez).
/// </summary>
[Authorize]
public class TalepController : Controller
{
    private readonly BbysDbContext _context;
    private readonly UserManager<Kullanici> _userManager;
    private readonly ITalepService _talepService;

    public TalepController(BbysDbContext context, UserManager<Kullanici> userManager, ITalepService talepService)
    {
        _context = context;
        _userManager = userManager;
        _talepService = talepService;
    }

    public async Task<IActionResult> Index()
    {
        var kullaniciId = _userManager.GetUserId(User)!;

        var talepler = await _context.Talepler
            .Where(t => t.OlusturanKullaniciId == kullaniciId)
            .OrderByDescending(t => t.OlusturulmaTarihi)
            .Select(t => new TalepListeSatirVM
            {
                Id = t.Id,
                TalepNo = t.TalepNo,
                Baslik = t.Baslik,
                KategoriAdi = t.Kategori!.Ad,
                Oncelik = t.Oncelik,
                Durum = t.Durum,
                OlusturulmaTarihi = t.OlusturulmaTarihi
            })
            .ToListAsync();

        return View(talepler);
    }

    public async Task<IActionResult> Detay(int id)
    {
        var kullaniciId = _userManager.GetUserId(User)!;

        var talep = await _context.Talepler
            .Where(t => t.Id == id && t.OlusturanKullaniciId == kullaniciId)
            .Select(t => new TalepDetayVM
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
                AtananAdSoyad = t.AtananKullanici == null ? null : t.AtananKullanici.Ad + " " + t.AtananKullanici.Soyad,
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

        // Kayıt yok VEYA başkasına ait — ikisinde de aynı 404 döner (kaydın var olup
        // olmadığını başkasına sızdırmamak için 403 yerine bilinçli olarak NotFound).
        if (talep is null)
        {
            return NotFound();
        }

        return View(talep);
    }

    [HttpGet]
    public async Task<IActionResult> Olustur()
    {
        var model = new TalepOlusturVM();
        await SecenekleriDoldurAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Olustur(TalepOlusturVM model)
    {
        var kullanici = await _userManager.GetUserAsync(User);

        if (kullanici?.DepartmanId is null)
        {
            ModelState.AddModelError(string.Empty, "Departman bilginiz tanımlı değil. Lütfen Bilgi İşlem birimiyle iletişime geçin.");
        }

        if (!ModelState.IsValid)
        {
            await SecenekleriDoldurAsync(model);
            return View(model);
        }

        var id = await _talepService.OlusturAsync(kullanici!.Id, kullanici.DepartmanId!.Value, model);
        TempData["Basarili"] = "Talebiniz başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NotEkle(NotEkleVM model)
    {
        if (!ModelState.IsValid)
        {
            TempData["NotHata"] = "Not boş olamaz.";
            return RedirectToAction(nameof(Detay), new { id = model.TalepId });
        }

        var kullaniciId = _userManager.GetUserId(User)!;
        var sonuc = await _talepService.NotEkleAsync(model.TalepId, kullaniciId, model.Not);

        if (!sonuc.Basarili)
        {
            TempData["NotHata"] = sonuc.HataMesaji;
        }

        return RedirectToAction(nameof(Detay), new { id = model.TalepId });
    }

    private async Task SecenekleriDoldurAsync(TalepOlusturVM model)
    {
        model.KategoriSecenekleri = await _context.Kategoriler
            .Where(k => k.AktifMi)
            .OrderBy(k => k.SiraNo)
            .Select(k => new SelectListItem { Value = k.Id.ToString(), Text = k.Ad })
            .ToListAsync();

        model.TurSecenekleri = Enum.GetValues<TalepTuru>()
            .Select(t => new SelectListItem { Value = ((int)t).ToString(), Text = t.Etiket() });

        model.OncelikSecenekleri = Enum.GetValues<Oncelik>()
            .Select(o => new SelectListItem { Value = ((int)o).ToString(), Text = o.Etiket() });
    }
}
