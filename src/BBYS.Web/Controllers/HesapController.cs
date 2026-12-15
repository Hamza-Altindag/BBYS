using BBYS.Web.Data;
using BBYS.Web.Models.Entities;
using BBYS.Web.Models.ViewModels.Hesap;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BBYS.Web.Controllers;

public class HesapController : Controller
{
    private readonly SignInManager<Kullanici> _signInManager;
    private readonly UserManager<Kullanici> _userManager;
    private readonly BbysDbContext _context;

    public HesapController(SignInManager<Kullanici> signInManager, UserManager<Kullanici> userManager, BbysDbContext context)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _context = context;
    }

    [HttpGet]
    public IActionResult Giris(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(new GirisVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(GirisVM model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Önce parola doğrulanır, "hesap pasif" bilgisi ancak doğru parolayla verilir:
        // aksi halde parola bilinmeden bir e-postanın kayıtlı/pasif olduğu öğrenilebilirdi.
        var kullanici = await _userManager.FindByEmailAsync(model.Email);
        if (kullanici is null)
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(model);
        }

        var sonuc = await _signInManager.CheckPasswordSignInAsync(kullanici, model.Sifre, lockoutOnFailure: true);

        if (sonuc.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Çok fazla hatalı giriş denemesi yapıldı. Lütfen birkaç dakika sonra tekrar deneyin.");
            return View(model);
        }

        if (!sonuc.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(model);
        }

        if (!kullanici.AktifMi)
        {
            ModelState.AddModelError(string.Empty, "Hesabınız pasif duruma alınmış. Lütfen Bilgi İşlem birimiyle iletişime geçin.");
            return View(model);
        }

        await _signInManager.SignInAsync(kullanici, model.BeniHatirla);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult ErisimEngellendi()
    {
        return View();
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profil()
    {
        var kullanici = await GirisYapanKullaniciyiGetirAsync();
        if (kullanici is null)
        {
            return NotFound();
        }

        var roller = await _userManager.GetRolesAsync(kullanici);

        var model = new ProfilVM
        {
            AdSoyad = $"{kullanici.Ad} {kullanici.Soyad}",
            Email = kullanici.Email ?? string.Empty,
            SicilNo = kullanici.SicilNo,
            Telefon = kullanici.PhoneNumber,
            DepartmanAdi = kullanici.Departman?.Ad,
            Roller = roller
        };

        return View(model);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> ProfilDuzenle()
    {
        var kullanici = await GirisYapanKullaniciyiGetirAsync();
        if (kullanici is null)
        {
            return NotFound();
        }

        var model = new ProfilDuzenleVM
        {
            Ad = kullanici.Ad,
            Soyad = kullanici.Soyad,
            Telefon = kullanici.PhoneNumber
        };

        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProfilDuzenle(ProfilDuzenleVM model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var kullanici = await _userManager.GetUserAsync(User);
        if (kullanici is null)
        {
            return NotFound();
        }

        kullanici.Ad = model.Ad.Trim();
        kullanici.Soyad = model.Soyad.Trim();
        kullanici.PhoneNumber = string.IsNullOrWhiteSpace(model.Telefon) ? null : model.Telefon.Trim();

        var sonuc = await _userManager.UpdateAsync(kullanici);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
            {
                ModelState.AddModelError(string.Empty, hata.Description);
            }
            return View(model);
        }

        TempData["Basarili"] = "Profil bilgileriniz güncellendi.";
        return RedirectToAction(nameof(Profil));
    }

    private async Task<Kullanici?> GirisYapanKullaniciyiGetirAsync()
    {
        return await _context.Users
            .Include(k => k.Departman)
            .FirstOrDefaultAsync(k => k.Id == _userManager.GetUserId(User));
    }
}
