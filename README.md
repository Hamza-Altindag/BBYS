# BBYS — Belediye Bilgi Yönetim Sistemi

Adana Büyükşehir Belediyesi Bilgi İşlem Daire Başkanlığı için geliştirilen
**Arıza ve Talep Yönetim Sistemi**.

Belediye personeli karşılaştığı teknik arıza ve ihtiyaçları sistem üzerinden Bilgi İşlem
birimine bildirir; Bilgi İşlem personeli bu kayıtları yönetir, takip eder ve sonuçlandırır.

> **Geliştirme ortamı WSL2 (Ubuntu) içindedir.** Bu klasörün kanonik konumu
> `\\wsl.localhost\Ubuntu\home\hamo_21\BBYS`'dir. Nedeni, kurulumu ve komutlar için
> bkz. **[docs/GELISTIRME-ORTAMI.md](docs/GELISTIRME-ORTAMI.md)**.
>
> **Projeyi nasıl çalıştırıp kullanacağını adım adım öğrenmek için:
> [docs/KULLANIM-KILAVUZU.md](docs/KULLANIM-KILAVUZU.md)**

---

## Teknolojiler

| Katman | Teknoloji |
|--------|-----------|
| Backend | C#, ASP.NET Core MVC (.NET 10) |
| Veritabanı | Microsoft SQL Server + Entity Framework Core (Code First) |
| Kimlik doğrulama | ASP.NET Core Identity (cookie tabanlı, rol bazlı yetki) |
| Frontend | Razor Views, HTML, CSS, JavaScript, Bootstrap 5 |
| Test | xUnit |

Gereksiz frontend framework'ü (React/Angular/Vue) veya gereksiz NuGet paketi kullanılmaz.

---

## Proje Yapısı

```
BBYS/
├── BBYS.slnx                  → solution dosyası
├── README.md                  → bu dosya
├── docs/
│   ├── MIMARI.md              → mimari ve katmanlar
│   ├── VERITABANI.md          → tablolar, ilişkiler, enum'lar
│   ├── ROLLER.md              → kullanıcı rolleri ve yetki matrisi
│   ├── ASAMALAR.md            → geliştirme aşamaları ve ilerleme durumu
│   ├── GELISTIRME-ORTAMI.md   → WSL2 kurulumu, konum, komutlar
│   └── KULLANIM-KILAVUZU.md   → adım adım: nasıl çalıştırılır, ne yapılabilir
├── src/
│   └── BBYS.Web/              → ASP.NET Core MVC uygulaması
│       ├── Controllers/       → istek akışı
│       ├── Models/
│       │   ├── Entities/      → veritabanı sınıfları
│       │   ├── Enums/         → sabit kümeler (durum, öncelik...)
│       │   └── ViewModels/    → View ↔ Controller veri taşıma
│       ├── Data/              → BbysDbContext, migration'lar, seed
│       ├── Services/          → iş kuralları
│       ├── Views/             → Razor arayüzleri
│       └── wwwroot/           → statik dosyalar (css, js, bootstrap)
└── tests/
    └── BBYS.Tests/            → birim testleri
```

Her klasörde ne olduğunu açıklayan bir `README.md` bulunur.

---

## Kurulum ve Çalıştırma

Gereksinimler: **.NET 10 SDK**, **SQL Server** — bu proje WSL2 (Ubuntu) içinde
geliştiriliyor, ikisi de orada kurulu. Detay ve komutlar için
**[docs/GELISTIRME-ORTAMI.md](docs/GELISTIRME-ORTAMI.md)**.

```bash
# Windows'tan WSL içindeki projeyi derleyip çalıştırma
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && dotnet ef database update --project src/BBYS.Web --startup-project src/BBYS.Web'
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/BBYS.Web --urls http://0.0.0.0:5109'

# Birim testlerini çalıştırma
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && dotnet test tests/BBYS.Tests/BBYS.Tests.csproj'
```

Development ortamında ilk çalıştırmada roller/departmanlar/kategoriler ve test
kullanıcıları otomatik oluşturulur (giriş bilgileri için
[docs/GELISTIRME-ORTAMI.md](docs/GELISTIRME-ORTAMI.md)). **Test kullanıcıları
sadece Development'ta seed edilir** — üretim veritabanına eklenmez.

Uygulama çalışırken Windows tarayıcısından `http://localhost:5109` ile erişilir
(WSL2 localhost forwarding). Bağlantı cümlesi repoda tutulmaz: geliştirmede
`dotnet user-secrets` ile, üretimde `ConnectionStrings__BbysDb` ortam değişkeni ile verilir
(bkz. [docs/GELISTIRME-ORTAMI.md](docs/GELISTIRME-ORTAMI.md)).

---

## Geliştirme Durumu

Proje aşamalı olarak geliştirilmektedir. Güncel durum için **[docs/ASAMALAR.md](docs/ASAMALAR.md)**.

| Aşama | Konu | Durum |
|-------|------|-------|
| 0 | Gereksinim analizi ve mimari plan | ✅ Tamam |
| 1 | ASP.NET Core MVC proje kurulumu | ✅ Tamam |
| 2 | SQL Server + EF Core | ✅ Tamam |
| 3 | Veritabanı modelleri ve ilişkiler | ✅ Tamam |
| 4 | Authentication ve Authorization | ✅ Tamam |
| 5 | Belediye personeli sistemi | ✅ Tamam |
| 6 | Arıza/talep oluşturma ve yönetme | ✅ Tamam |
| 7 | Bilgi İşlem yönetim paneli | ✅ Tamam |
| 8 | Arama, filtreleme ve durum yönetimi | ✅ Tamam |
| 9 | Arayüz ve responsive tasarım | ✅ Tamam |
| 10 | Validation, güvenlik ve hata yönetimi | ✅ Tamam |
| 11 | Test ve hata düzeltmeleri | ✅ Tamam |
| 12 | Son temizlik, dokümantasyon, çalışır sürüm | ✅ Tamam |

**Planın tamamı (AŞAMA 0-12) tamamlandı — sistem uçtan uca çalışır durumda.**

---

## Bilinen Sınırlamalar / Sonraki Adımlar

Aşağıdakiler bilinçli olarak kapsam dışı bırakıldı (gereksiz karmaşadan kaçınmak için);
gerçek bir üretime alım öncesi değerlendirilmesi önerilir:

- **Yönetim (Admin) CRUD ekranları yok**: `YonetimController` rol korumasıyla var,
  ama kullanıcı ekleme/departman/kategori düzenleme ekranları henüz yazılmadı.
  Şu an bu veriler `SeedData.cs` ile sabit; değişiklik gerekirse doğrudan
  veritabanından ya da ileride eklenecek bir CRUD ekranından yapılmalı.
  (`Roller.md`'de bu yetkiler planlanmıştı ama şu anki 12 aşamalık kapsamda
  önceliklendirilmedi.)
- **Şifre sıfırlama / e-posta doğrulama akışı yok**: personel hesapları Admin
  tarafından (şu an SeedData ile) açılıyor; "şifremi unuttum" veya e-posta
  doğrulama e-postası gönderimi (SMTP entegrasyonu) eklenmedi.
- **Dosya/ekran görüntüsü eki yok**: talep oluştururken resim/dosya ekleme
  desteklenmiyor (plan dışı tutuldu, spesifikasyonda da istenmemişti).
- **Tek sunucu/tek SQL Server örneği**: yük dengeleme, çoklu ortam (staging)
  gibi kurumsal ölçek konuları bu projenin kapsamında değil.
