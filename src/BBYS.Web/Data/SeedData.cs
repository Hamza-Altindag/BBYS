using BBYS.Web.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BBYS.Web.Data;

/// <summary>
/// Uygulama ilk kez ayağa kalktığında temel verileri oluşturur. Var olan veriyi
/// tekrar eklemez (idempotent). Roller/departmanlar/kategoriler her ortamda
/// gereklidir; test kullanıcıları ve örnek talep ise <b>sadece Development'ta</b>
/// oluşturulur — üretim veritabanına bilinen şifrelerle demo hesap eklenmemesi için.
/// </summary>
public static class SeedData
{
    public const string RolPersonel = "Personel";
    public const string RolBilgiIslem = "BilgiIslem";
    public const string RolAdmin = "Admin";

    public static async Task SeedAsync(IServiceProvider services, bool gelistirmeOrtamiMi)
    {
        var context = services.GetRequiredService<BbysDbContext>();
        var userManager = services.GetRequiredService<UserManager<Kullanici>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        await context.Database.MigrateAsync();

        // Her ortamda gereken temel veriler.
        await SeedRollerAsync(roleManager);
        var departmanlar = await SeedDepartmanlarAsync(context);
        await SeedKategorilerAsync(context);

        // Sadece geliştirme ortamında: test kullanıcıları ve örnek bir talep.
        if (gelistirmeOrtamiMi)
        {
            await SeedKullanicilarAsync(userManager, departmanlar);
            await SeedOrnekTalepAsync(context, userManager);
        }
    }

    private static async Task SeedRollerAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var rol in new[] { RolPersonel, RolBilgiIslem, RolAdmin })
        {
            if (!await roleManager.RoleExistsAsync(rol))
            {
                await roleManager.CreateAsync(new IdentityRole(rol));
            }
        }
    }

    private static async Task<Dictionary<string, Departman>> SeedDepartmanlarAsync(BbysDbContext context)
    {
        if (!await context.Departmanlar.AnyAsync())
        {
            context.Departmanlar.AddRange(
                new Departman { Ad = "Bilgi İşlem Daire Başkanlığı" },
                new Departman { Ad = "Fen İşleri Daire Başkanlığı" },
                new Departman { Ad = "Yazı İşleri Müdürlüğü" },
                new Departman { Ad = "İnsan Kaynakları ve Eğitim Dairesi Başkanlığı" },
                new Departman { Ad = "Mali Hizmetler Dairesi Başkanlığı" }
            );
            await context.SaveChangesAsync();
        }

        return await context.Departmanlar.ToDictionaryAsync(d => d.Ad);
    }

    private static async Task SeedKategorilerAsync(BbysDbContext context)
    {
        if (await context.Kategoriler.AnyAsync())
        {
            return;
        }

        var kategoriler = new[]
        {
            "Bilgisayar", "Yazıcı", "Ethernet / Ağ", "Telefon", "Kartlı Geçiş Sistemi",
            "Kamera / Güvenlik Kamerası", "İnternet / Ağ Bağlantısı", "Yazılım", "Donanım", "Diğer"
        };

        for (var i = 0; i < kategoriler.Length; i++)
        {
            context.Kategoriler.Add(new Kategori { Ad = kategoriler[i], SiraNo = i + 1 });
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedKullanicilarAsync(UserManager<Kullanici> userManager, Dictionary<string, Departman> departmanlar)
    {
        var bi = departmanlar["Bilgi İşlem Daire Başkanlığı"].Id;
        var fen = departmanlar["Fen İşleri Daire Başkanlığı"].Id;
        var yazi = departmanlar["Yazı İşleri Müdürlüğü"].Id;
        var ik = departmanlar["İnsan Kaynakları ve Eğitim Dairesi Başkanlığı"].Id;
        var mali = departmanlar["Mali Hizmetler Dairesi Başkanlığı"].Id;

        // Admin — 1 kişi
        await SeedKullaniciAsync(userManager, "admin@bbys.local", "Admin123!", "Sistem", "Yöneticisi", "1001", bi, RolAdmin);

        // Bilgi İşlem — 3 kişi
        await SeedKullaniciAsync(userManager, "bilgiislem@bbys.local", "BilgiIslem123!", "Emre", "Şahin", "1002", bi, RolBilgiIslem);
        await SeedKullaniciAsync(userManager, "zeynep.arslan@bbys.local", "BilgiIslem123!", "Zeynep", "Arslan", "1004", bi, RolBilgiIslem);
        await SeedKullaniciAsync(userManager, "can.ozturk@bbys.local", "BilgiIslem123!", "Can", "Öztürk", "1005", bi, RolBilgiIslem);

        // Personel — 5 kişi
        await SeedKullaniciAsync(userManager, "personel@bbys.local", "Personel123!", "Hakan", "Yıldız", "1003", fen, RolPersonel);
        await SeedKullaniciAsync(userManager, "ayse.yilmaz@bbys.local", "Personel123!", "Ayşe", "Yılmaz", "1006", yazi, RolPersonel);
        await SeedKullaniciAsync(userManager, "mehmet.kaya@bbys.local", "Personel123!", "Mehmet", "Kaya", "1007", mali, RolPersonel);
        await SeedKullaniciAsync(userManager, "fatma.demir@bbys.local", "Personel123!", "Fatma", "Demir", "1008", ik, RolPersonel);
        await SeedKullaniciAsync(userManager, "ali.celik@bbys.local", "Personel123!", "Ali", "Çelik", "1009", fen, RolPersonel);
    }

    private static async Task SeedKullaniciAsync(
        UserManager<Kullanici> userManager, string email, string sifre,
        string ad, string soyad, string sicilNo, int departmanId, string rol)
    {
        if (await userManager.FindByEmailAsync(email) is not null)
        {
            return;
        }

        var kullanici = new Kullanici
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            Ad = ad,
            Soyad = soyad,
            SicilNo = sicilNo,
            DepartmanId = departmanId,
            AktifMi = true
        };

        var sonuc = await userManager.CreateAsync(kullanici, sifre);
        if (sonuc.Succeeded)
        {
            await userManager.AddToRoleAsync(kullanici, rol);
        }
    }

    /// <summary>
    /// Geliştirmede "Taleplerim" ekranını baştan boş görmemek için tek bir örnek kayıt.
    /// </summary>
    private static async Task SeedOrnekTalepAsync(BbysDbContext context, UserManager<Kullanici> userManager)
    {
        if (await context.Talepler.AnyAsync())
        {
            return;
        }

        var personel = await userManager.FindByEmailAsync("personel@bbys.local");
        var kategori = await context.Kategoriler.FirstAsync(k => k.Ad == "Bilgisayar");

        if (personel is null || personel.DepartmanId is null)
        {
            return;
        }

        context.Talepler.Add(new Models.Entities.Talep
        {
            TalepNo = "BBYS-2026-000001",
            Baslik = "Bilgisayar açılmıyor",
            Aciklama = "Masaüstü bilgisayarım sabah açılışta güç vermiyor, fan bile dönmüyor.",
            TalepTuru = Models.Enums.TalepTuru.Ariza,
            KategoriId = kategori.Id,
            Oncelik = Models.Enums.Oncelik.Yuksek,
            Durum = Models.Enums.TalepDurumu.Yeni,
            Konum = "Hizmet Binası, 2. Kat, Oda 204",
            OlusturanKullaniciId = personel.Id,
            DepartmanId = personel.DepartmanId.Value
        });

        await context.SaveChangesAsync();
    }
}
