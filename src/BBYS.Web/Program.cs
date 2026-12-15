using System.Globalization;
using BBYS.Web.Data;
using BBYS.Web.Models.Entities;
using BBYS.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC (Controller + Razor View) altyapısı.
builder.Services.AddControllersWithViews(options =>
{
    // Tüm POST/PUT/DELETE action'larında CSRF token'ı otomatik doğrulanır;
    // action üzerindeki [ValidateAntiForgeryToken] artık ek güvence/dokümantasyon amaçlıdır.
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
});

// Veritabanı bağlantısı (SQL Server + EF Core).
// Bağlantı cümlesi repoda tutulmaz: geliştirmede user-secrets, üretimde
// ConnectionStrings__BbysDb ortam değişkeni ile verilir.
var baglantiCumlesi = builder.Configuration.GetConnectionString("BbysDb");
if (string.IsNullOrWhiteSpace(baglantiCumlesi))
{
    throw new InvalidOperationException(
        "ConnectionStrings:BbysDb tanımlı değil. Geliştirmede 'dotnet user-secrets set \"ConnectionStrings:BbysDb\" \"...\" --project src/BBYS.Web' ile, " +
        "üretimde ConnectionStrings__BbysDb ortam değişkeni ile verin (bkz. docs/GELISTIRME-ORTAMI.md).");
}

builder.Services.AddDbContext<BbysDbContext>(options =>
    options.UseSqlServer(baglantiCumlesi));

// ASP.NET Core Identity: kullanıcı/rol yönetimi, şifre hash'leme, oturum.
builder.Services.AddIdentity<Kullanici, IdentityRole>(options =>
    {
        // Belediye içi kurumsal kullanım — makul ama sıkı bir parola politikası.
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireDigit = true;

        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<BbysDbContext>()
    .AddDefaultTokenProviders();

// İş kuralı servisleri.
builder.Services.AddScoped<ITalepService, TalepService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Hesap/Giris";
    options.AccessDeniedPath = "/Hesap/ErisimEngellendi";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

var app = builder.Build();

// Development'ta ayrıntılı (stack trace'li) hata sayfası; üretimde kullanıcıya
// ham hata/stack trace asla gösterilmez, genel bir Türkçe hata sayfasına yönlenir.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 404 / 403 gibi durum kodlarında da HataController üzerinden Türkçe sayfa gösterilir.
app.UseStatusCodePagesWithReExecute("/Hata/{0}");

// Temel güvenlik başlıkları.
app.Use(async (context, next) =>
{
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Append("X-Frame-Options", "DENY");
    await next();
});

// Tüm uygulama için Türkçe kültür (tarih, sayı ve doğrulama mesajları).
var kultur = new CultureInfo("tr-TR");
CultureInfo.DefaultThreadCurrentCulture = kultur;
CultureInfo.DefaultThreadCurrentUICulture = kultur;
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(kultur),
    SupportedCultures = [kultur],
    SupportedUICultures = [kultur]
});

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Roller/departman/kategori her ortamda; test kullanıcıları + örnek talep sadece
// Development'ta oluşturulur (idempotent — var olan veriyi tekrar eklemez).
using (var scope = app.Services.CreateScope())
{
    await SeedData.SeedAsync(scope.ServiceProvider, app.Environment.IsDevelopment());
}

app.Run();
