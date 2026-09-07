using BBYS.Web.Data;
using BBYS.Web.Models.Entities;
using BBYS.Web.Models.ViewModels.Yonetim;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BBYS.Web.Controllers;

/// <summary>
/// Sadece Admin rolüne açık yönetim alanı: kullanıcı listesi, yeni kullanıcı (personel)
/// ekleme, mevcut kullanıcıyı düzenleme ve aktif/pasif durumu değiştirme. Departman/kategori
/// yönetimi kapsam dışıdır (bkz. README — Bilinen Sınırlamalar).
/// </summary>
[Authorize(Roles = SeedData.RolAdmin)]
public class YonetimController : Controller
{
    private readonly BbysDbContext _context;
    private readonly UserManager<Kullanici> _userManager;

    public YonetimController(BbysDbContext context, UserManager<Kullanici> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var kullanicilar = await _context.Users
            .Include(k => k.Departman)
            .OrderBy(k => k.Ad)
            .ThenBy(k => k.Soyad)
            .ToListAsync();

        var liste = new List<KullaniciListeSatirVM>();
        foreach (var k in kullanicilar)
        {
            var roller = await _userManager.GetRolesAsync(k);
            liste.Add(new KullaniciListeSatirVM
            {
                Id = k.Id,
                AdSoyad = $"{k.Ad} {k.Soyad}",
                Email = k.Email ?? string.Empty,
                SicilNo = k.SicilNo,
                DepartmanAdi = k.Departman?.Ad,
                Rol = roller.FirstOrDefault() ?? "-",
                AktifMi = k.AktifMi
            });
        }

        return View(liste);
    }

    [HttpGet]
    public async Task<IActionResult> KullaniciEkle()
    {
        var model = new KullaniciEkleVM();
        await SecenekleriDoldurAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> KullaniciEkle(KullaniciEkleVM model)
    {
        if (!ModelState.IsValid)
        {
            await SecenekleriDoldurAsync(model);
            return View(model);
        }

        var kullanici = new Kullanici
        {
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            EmailConfirmed = true,
            Ad = model.Ad.Trim(),
            Soyad = model.Soyad.Trim(),
            SicilNo = string.IsNullOrWhiteSpace(model.SicilNo) ? null : model.SicilNo.Trim(),
            PhoneNumber = string.IsNullOrWhiteSpace(model.Telefon) ? null : model.Telefon.Trim(),
            DepartmanId = model.DepartmanId,
            AktifMi = true
        };

        var sonuc = await _userManager.CreateAsync(kullanici, model.Sifre);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
            {
                ModelState.AddModelError(string.Empty, hata.Description);
            }
            await SecenekleriDoldurAsync(model);
            return View(model);
        }

        await _userManager.AddToRoleAsync(kullanici, model.Rol);

        TempData["Basarili"] = $"{kullanici.Ad} {kullanici.Soyad} için hesap oluşturuldu ({kullanici.Email}).";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> KullaniciDuzenle(string id)
    {
        var kullanici = await _userManager.FindByIdAsync(id);
        if (kullanici is null)
        {
            return NotFound();
        }

        var roller = await _userManager.GetRolesAsync(kullanici);

        var model = new KullaniciDuzenleVM
        {
            Id = kullanici.Id,
            Ad = kullanici.Ad,
            Soyad = kullanici.Soyad,
            Email = kullanici.Email ?? string.Empty,
            SicilNo = kullanici.SicilNo,
            Telefon = kullanici.PhoneNumber,
            DepartmanId = kullanici.DepartmanId ?? 0,
            Rol = roller.FirstOrDefault() ?? SeedData.RolPersonel
        };

        await SecenekleriDoldurAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> KullaniciDuzenle(KullaniciDuzenleVM model)
    {
        if (!ModelState.IsValid)
        {
            await SecenekleriDoldurAsync(model);
            return View(model);
        }

        var kullanici = await _userManager.FindByIdAsync(model.Id);
        if (kullanici is null)
        {
            return NotFound();
        }

        kullanici.Ad = model.Ad.Trim();
        kullanici.Soyad = model.Soyad.Trim();
        kullanici.SicilNo = string.IsNullOrWhiteSpace(model.SicilNo) ? null : model.SicilNo.Trim();
        kullanici.PhoneNumber = string.IsNullOrWhiteSpace(model.Telefon) ? null : model.Telefon.Trim();
        kullanici.DepartmanId = model.DepartmanId;

        var yeniEmail = model.Email.Trim();
        if (!string.Equals(kullanici.Email, yeniEmail, StringComparison.OrdinalIgnoreCase))
        {
            var emailSonuc = await _userManager.SetEmailAsync(kullanici, yeniEmail);
            if (!emailSonuc.Succeeded)
            {
                foreach (var hata in emailSonuc.Errors)
                {
                    ModelState.AddModelError(string.Empty, hata.Description);
                }
                await SecenekleriDoldurAsync(model);
                return View(model);
            }
            await _userManager.SetUserNameAsync(kullanici, yeniEmail);
        }

        var guncelleSonuc = await _userManager.UpdateAsync(kullanici);
        if (!guncelleSonuc.Succeeded)
        {
            foreach (var hata in guncelleSonuc.Errors)
            {
                ModelState.AddModelError(string.Empty, hata.Description);
            }
            await SecenekleriDoldurAsync(model);
            return View(model);
        }

        var mevcutRoller = await _userManager.GetRolesAsync(kullanici);
        if (!mevcutRoller.Contains(model.Rol))
        {
            await _userManager.RemoveFromRolesAsync(kullanici, mevcutRoller);
            await _userManager.AddToRoleAsync(kullanici, model.Rol);
        }

        TempData["Basarili"] = $"{kullanici.Ad} {kullanici.Soyad} güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DurumDegistir(string id)
    {
        if (id == _userManager.GetUserId(User))
        {
            TempData["Hata"] = "Kendi hesabınızı pasife alamazsınız.";
            return RedirectToAction(nameof(Index));
        }

        var kullanici = await _userManager.FindByIdAsync(id);
        if (kullanici is null)
        {
            return NotFound();
        }

        kullanici.AktifMi = !kullanici.AktifMi;
        await _userManager.UpdateAsync(kullanici);

        TempData["Basarili"] = $"{kullanici.Ad} {kullanici.Soyad} artık {(kullanici.AktifMi ? "aktif" : "pasif")}.";
        return RedirectToAction(nameof(Index));
    }

    private async Task SecenekleriDoldurAsync(KullaniciEkleVM model)
    {
        model.DepartmanSecenekleri = await DepartmanSecenekleriGetirAsync();
        model.RolSecenekleri = RolSecenekleriGetir();
    }

    private async Task SecenekleriDoldurAsync(KullaniciDuzenleVM model)
    {
        model.DepartmanSecenekleri = await DepartmanSecenekleriGetirAsync();
        model.RolSecenekleri = RolSecenekleriGetir();
    }

    private async Task<List<SelectListItem>> DepartmanSecenekleriGetirAsync()
    {
        return await _context.Departmanlar
            .Where(d => d.AktifMi)
            .OrderBy(d => d.Ad)
            .Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.Ad })
            .ToListAsync();
    }

    private static List<SelectListItem> RolSecenekleriGetir() =>
    [
        new SelectListItem { Value = SeedData.RolPersonel, Text = "Personel" },
        new SelectListItem { Value = SeedData.RolBilgiIslem, Text = "Bilgi İşlem" },
        new SelectListItem { Value = SeedData.RolAdmin, Text = "Admin" }
    ];
}
