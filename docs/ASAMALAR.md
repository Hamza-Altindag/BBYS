# Geliştirme Aşamaları ve İlerleme

Proje sırayla ilerler. Bir aşama bitmeden ve onaylanmadan sonrakine geçilmez.

| # | Aşama | Durum | Notlar |
|---|-------|-------|--------|
| 0 | Gereksinim analizi ve mimari plan | ✅ Tamam | `MIMARI.md`, `VERITABANI.md`, `ROLLER.md` |
| 1 | ASP.NET Core MVC proje kurulumu | ✅ Tamam | Solution, klasör iskeleti, Türkçe layout + menü, Bootstrap, tr-TR kültür |
| 2 | SQL Server + EF Core | ✅ Tamam | `BbysDbContext`, bağlantı cümlesi, ilk migration, LocalDB'de `BbysDb` oluşturuldu |
| 3 | Veritabanı modelleri ve ilişkiler | ✅ Tamam | Entity'ler, enum'lar, Fluent API; migration üretildi, WSL'deki SQL Server'a uygulandı, uygulama çalıştırılıp doğrulandı |
| 4 | Authentication ve Authorization | ✅ Tamam | Identity, giriş/çıkış, rol bazlı `[Authorize]`, seed roller/kullanıcılar |
| 5 | Belediye personeli sistemi | ✅ Tamam | Profil, "taleplerim" listesi + detay, sorgu seviyesinde sahiplik kontrolü |
| 6 | Arıza/talep oluşturma ve yönetme | ✅ Tamam | Oluşturma formu, `TalepNo`, detay, not ekleme, `TalepService` |
| 7 | Bilgi İşlem yönetim paneli | ✅ Tamam | Tüm talepler, üzerine alma, durum değiştirme (kurallı), çözüm girme, not ekleme |
| 8 | Arama, filtreleme ve durum yönetimi | ✅ Tamam | Arama/filtre (Destek), dashboard sayaçları (`PanelController`) — `DurumGecisKurali` AŞAMA 7'de yapıldı |
| 9 | Arayüz ve responsive tasarım | ✅ Tamam | Tutarlı kart teması, mobilde tablo→kart dönüşümü, grid düzeltmeleri |
| 10 | Validation, güvenlik ve hata yönetimi | ✅ Tamam | CSRF, model validation, global hata, prod/dev ayrımı, güvenlik başlıkları |
| 11 | Test ve hata düzeltmeleri | ✅ Tamam | xUnit (durum geçişleri, `TalepNo`, sahiplik, etiketler) — 45 test, hepsi geçiyor |
| 12 | Son temizlik, dokümantasyon, çalışır sürüm | ✅ Tamam | Kod temizliği, README güncelleme, son derleme |

## Her Aşama Sonunda

1. Yapılanların özeti
2. Oluşturulan / değiştirilen dosya listesi
3. Önemli teknik kararlar
4. Nasıl test edileceği
5. Varsa hata düzeltmesi
6. Çalıştığının doğrulanması

Sonra **DUR** ve "DEVAM" komutu beklenir.

## AŞAMA 1 — Yapılanlar

- `BBYS.slnx` ve `src/BBYS.Web` MVC projesi (.NET 10) oluşturuldu.
- Klasör iskeleti kuruldu: `Models/Entities`, `Models/Enums`, `Models/ViewModels`,
  `Data`, `Services` — her biri açıklayıcı `README.md` içeriyor.
- `_Layout.cshtml` Türkçeleştirildi; BBYS markası ve üst menü (Anasayfa) eklendi.
  Giriş/çıkış ve role göre menü için yer bırakıldı.
- Anasayfa (`Home/Index`) bilgilendirici Türkçe içerikle yeniden yazıldı.
- Şablondan gelen `Privacy` sayfası ve action'ı kaldırıldı.
- `Error` sayfası Türkçeleştirildi (detaylı hata yönetimi AŞAMA 10'da).
- `Program.cs` içinde uygulama geneli `tr-TR` kültürü ayarlandı.
- `site.css` kurumsal renk paleti ile güncellendi.
- `.gitignore` ve `docs/` klasörü eklendi.

## AŞAMA 2 — Yapılanlar

- EF Core paketleri eklendi: `Microsoft.EntityFrameworkCore.SqlServer`, `.Design`, `.Tools` (10.0.11).
- `Data/BbysDbContext.cs` oluşturuldu (henüz `DbSet` yok — entity'ler AŞAMA 3'te).
- Bağlantı cümlesi `ConnectionStrings:BbysDb` — `appsettings.Development.json` içinde
  LocalDB (`(localdb)\MSSQLLocalDB`, veritabanı adı `BbysDb`); `appsettings.json`'da
  üretim için boş bırakıldı (ortam değişkeni veya `appsettings.Production.json` ile doldurulacak).
- `Program.cs`'e `AddDbContext<BbysDbContext>(UseSqlServer(...))` eklendi.
- LocalDB örneği (`MSSQLLocalDB`) oluşturulup başlatıldı.
- İlk migration `IlkKurulum` üretildi (`Data/Migrations/`) ve `dotnet ef database update`
  ile `BbysDb` veritabanı LocalDB üzerinde oluşturuldu.

## AŞAMA 3 — Yapılanlar

- `Models/Enums/`: `TalepTuru`, `Oncelik`, `TalepDurumu`, `HareketTuru`.
- `Models/Entities/`: `Departman`, `Kategori`, `Kullanici` (IdentityUser'dan türer),
  `Talep`, `TalepHareketi` — navigasyon property'leriyle birlikte.
- Paket eklendi: `Microsoft.AspNetCore.Identity.EntityFrameworkCore` (10.0.11).
- `BbysDbContext` → `IdentityDbContext<Kullanici>`'ye çevrildi; `OnModelCreating`
  içinde tüm ilişkiler, benzersiz index'ler (`TalepNo`, `SicilNo`, kategori/departman adı)
  ve silme davranışları (`Restrict` / `Cascade`) tanımlandı.
- `dotnet build` **başarılı** (0 uyarı, 0 hata).
- Migration `VeritabaniModelleri` üretildi ve `dotnet ef database update` ile
  veritabanına uygulandı: tüm Identity tabloları (AspNetUsers/Roles/...) ve
  Departmanlar/Kategoriler/Talepler/TalepHareketleri tabloları, FK'ler ve index'ler
  hatasız oluşturuldu (cascade-path çakışması yok).
- Uygulama çalıştırılıp `GET /` → 200 ve doğru içerik ile doğrulandı.

### ⚠️ Önemli: Geliştirme ortamı artık WSL2 (Ubuntu) üzerinden çalışıyor

Bu makinede Windows **Smart App Control** özelliği, yeni derlenen `BBYS.Web.dll`'i
çalıştırmayı engelliyordu (`0x800711C7`) — kod hatası değil, işletim sistemi güvenlik
ayarı. Kullanıcıyla konuşulup **WSL2 (Ubuntu)** kurulumuna karar verildi. Yapılanlar:

- WSL2 + Ubuntu 26.04 kuruldu (`wsl --install`), Sanal Makine Platformu etkinleştirildi (yeniden başlatma gerekti).
- Ubuntu içine **.NET 10 SDK** ve **dotnet-ef** kuruldu (`~/.dotnet`, PATH `~/.profile` içinde).
- Proje derlemesi Windows dosya sisteminde (`/mnt/c/...`) DrvFs izin hataları verdiği için
  **projenin çalışma kopyası WSL'in kendi Linux dosya sistemine taşındı**: `~/BBYS`
  (Windows'tan `\\wsl.localhost\Ubuntu\home\hamo_21\BBYS` yolu ile erişilebilir/düzenlenebilir).
- Ubuntu içine **SQL Server 2022** kuruldu (`mssql-server`, Developer sürümü) — LocalDB'ye
  WSL'den ağ üzerinden bağlanmak yerine veritabanı da WSL içinde çalışıyor.
- `appsettings.Development.json` bağlantı cümlesi buna göre güncellendi (SQL auth, `sa`).

**Buradan sonraki geliştirme akışı — `\\wsl.localhost\Ubuntu\home\hamo_21\BBYS` kanonik
proje klasörüdür** (Windows'taki eski `C:\Users\Hamza Altındağ\BBYS` kopyası artık
güncellenmiyor, sadece ilk aşamaların tarihi kaydı olarak duruyor). Komutlar:

```bash
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && dotnet build'
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && dotnet ef database update --project src/BBYS.Web --startup-project src/BBYS.Web'
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && dotnet run --project src/BBYS.Web --urls http://0.0.0.0:5109'
```
Windows tarafında `http://localhost:5109` otomatik olarak yönlenir (WSL2 localhost forwarding).

Detaylar için bkz. [docs/GELISTIRME-ORTAMI.md](GELISTIRME-ORTAMI.md).

## AŞAMA 4 — Yapılanlar

- **ASP.NET Core Identity** devreye alındı: `AddIdentity<Kullanici, IdentityRole>`
  (parola politikası: min 8 karakter, büyük/küçük harf + rakam + özel karakter zorunlu;
  5 hatalı denemede 15 dk kilitleme), `AddEntityFrameworkStores<BbysDbContext>`.
  `ConfigureApplicationCookie`: giriş yolu `/Hesap/Giris`, erişim engeli yolu
  `/Hesap/ErisimEngellendi`, oturum 8 saat + sliding.
- `Program.cs`'e eksik olan `app.UseAuthentication()` eklendi (daha önce sadece
  `UseAuthorization()` vardı — bu haliyle kimlik doğrulama hiç çalışmazdı).
- `HesapController`: `Giris` (GET/POST), `Cikis` (POST), `ErisimEngellendi` (GET),
  `[Authorize] Profil` (GET) — kendi bilgilerini gösterir.
- `YonetimController`: `[Authorize(Roles = "Admin")]` — sadece Admin rolüne açık,
  ileride kullanıcı/departman/kategori yönetimi buraya eklenecek (AŞAMA 7-8).
- `Models/ViewModels/Hesap/`: `GirisVM`, `ProfilVM`.
- `Data/SeedData.cs`: rolleri (`Personel`, `BilgiIslem`, `Admin`), 5 örnek departmanı,
  10 kategoriyi ve 3 test kullanıcısını (bkz. `docs/GELISTIRME-ORTAMI.md`) idempotent
  şekilde oluşturur; `Program.cs` içinde uygulama açılışında çağrılır.
- `_Layout.cshtml`: giriş yapılmamışsa "Giriş Yap", yapılmışsa kullanıcı adı +
  "Çıkış Yap" + (Admin ise) "Yönetim" menü öğesi.

### Uçtan uca test edildi (HTTP session ile)

- Personel girişi → `/Hesap/Profil` doğru bilgileri gösterdi (Ad Soyad, e-posta,
  sicil no, departman, rol).
- Personel → `/Yonetim` erişiminde **doğru şekilde** `/Hesap/ErisimEngellendi`'ye
  yönlendirildi (rol yetkisi çalışıyor).
- Admin girişi → `/Yonetim` başarıyla açıldı.
- Yanlış şifreyle giriş denemesi → Türkçe hata mesajıyla reddedildi.

### Düzeltilen bir hata

`dotnet run --environment Development` bayrağı bu WSL ortamında güvenilir çalışmadı
(appsettings.Development.json okunmuyordu, uygulama DB bağlantısı kurarken çöktü).
Çözüm: ortamı **`ASPNETCORE_ENVIRONMENT=Development` ortam değişkeni** ile ayarlamak
(bkz. `docs/GELISTIRME-ORTAMI.md`).

## AŞAMA 5 — Yapılanlar

- `TalepController` (`[Authorize]` — herhangi bir giriş yapmış kullanıcı, role
  bakılmaksızın): `Index` ("Taleplerim" listesi) ve `Detay(int id)`.
- **Sahiplik kontrolü sorgu seviyesinde**: hem liste hem detay sorgusu
  `OlusturanKullaniciId == mevcut kullanıcı` filtresiyle yazıldı — sadece
  `[Authorize]` yeterli değil, başka bir personelin kaydı hiç sorguya girmiyor.
  Detay'da "kayıt yok" ile "başkasına ait" ayrımı yapılmadan ikisinde de aynı
  `404` dönülüyor (kaydın var olup olmadığını dahi sızdırmamak için, `403`
  yerine bilinçli tercih).
- `Models/Enums/EnumGorunumUzantilari.cs`: `TalepDurumu`/`Oncelik`/`TalepTuru`
  için Türkçe etiket + Bootstrap rozet sınıfı — Personel, Destek (AŞAMA 7) ve
  Panel (AŞAMA 8) view'ları aynı eşlemeyi kullanacak.
- `Models/ViewModels/Talep/`: `TalepListeSatirVM`, `TalepDetayVM`.
- `Views/Talep/Index.cshtml`, `Detay.cshtml` — durum/öncelik rozetleri, boş durum mesajı.
- `_Layout.cshtml`'e "Taleplerim" menü öğesi eklendi (giriş yapan herkes için).
- `SeedData.cs`'e AŞAMA 5'i test edilebilir kılmak için **tek bir örnek talep**
  eklendi (`personel@bbys.local` adına, "Bilgisayar açılmıyor"). Gerçek oluşturma
  formu ve `TalepNo` üretimi kasıtlı olarak AŞAMA 6'ya bırakıldı.

### Uçtan uca test edildi

- Personel girişi → `/Talep` kendi kaydını gösterdi, `/Talep/Detay/1` doğru içerikle açıldı.
- BilgiIslem girişi → `/Talep` **boş** liste gösterdi (kayıt var ama kendisine ait değil).
- BilgiIslem, personelin talebinin id'siyle `/Talep/Detay/1`'e gitmeye çalıştı → **404**.

## AŞAMA 6 — Yapılanlar

- `Services/ITalepService.cs` / `TalepService.cs`: `OlusturAsync` (yeni kayıt +
  `TalepNo` üretimi + "Oluşturuldu" hareketi tek işlemde) ve `NotEkleAsync`
  (sahiplik + "kapatılmış kayda not eklenemez" kuralını kendi içinde denetler).
- **`TalepNo` üretimi**: `BBYS-{yıl}-{6 haneli sıra no}` biçiminde, o yıl içindeki
  kayıt sayısına göre; benzersizlik index'i ihlal edilirse (eşzamanlı oluşturma)
  3 deneme ile yeniden üretilip tekrar dener.
- `Models/Enums/HareketTuru`'na `Olusturuldu` değeri eklendi (mevcut değerlerin
  sıralaması bozulmadığı için migration gerekmedi — enum int olarak saklanıyor).
- `TalepController`: `Olustur` (GET/POST), `NotEkle` (POST) eklendi.
- `Models/ViewModels/Talep/`: `TalepOlusturVM`, `NotEkleVM`, `TalepHareketiVM` eklendi;
  `TalepDetayVM`'e `Id` ve kronolojik `Hareketler` listesi eklendi.
- `Views/Talep/Olustur.cshtml` (form), `Detay.cshtml`'e geçmiş (timeline) ve
  "Not Ekle" formu eklendi (kayıt Kapatıldı değilse gösterilir), `Index.cshtml`'e
  "Yeni Talep" butonu eklendi.
- `Program.cs`'e `ITalepService` DI kaydı eklendi.

### Uçtan uca test edildi

- Personel yeni bir talep oluşturdu → `TalepNo` doğru üretildi (`BBYS-2026-000002`,
  seed kayıttan sonraki sıra), "Taleplerim" listesinde iki kayıt da göründü.
- Detay sayfasında geçmiş bölümünde "Talep oluşturuldu" hareketi otomatik oluştu.
- Personel notu gönderdi → geçmişte kronolojik sırayla göründü.
- Boş formla gönderim denendi → Türkçe "zorunludur" validasyon mesajları doğru gösterildi.

## AŞAMA 7 — Yapılanlar

- **`DurumGecisKurali`** (planda AŞAMA 8'e ayrılmıştı, panelin kullanılabilir olması
  için buraya alındı): her durumdan hangi durumlara geçilebileceğini tek bir
  sözlükte tanımlar; hem `TalepService` geçiş doğrulaması hem Destek panelindeki
  durum seçim listesi bunu kullanır.
- `TalepService`'e eklenenler: `UzerineAlAsync` (atama + Yeni→KontrolEdiliyor),
  `DurumDegistirAsync` (izinsiz geçişi reddeder, kapanış/yeniden açılışta
  `TamamlanmaTarihi`'ni günceller), `CozumGirAsync` (çözüm açıklaması + Çözüldü'ye
  geçiş), `DestekNotEkleAsync` (sahiplik aranmadan, rol yetkisiyle not ekleme).
- **`DestekController`** (`[Authorize(Roles = "BilgiIslem,Admin")]`): `Index`
  (tüm talepler, önceliğe göre sıralı), `Detay`, `UzerineAl`, `DurumDegistir`,
  `CozumGir`, `NotEkle`.
- `Models/ViewModels/Destek/`: `DestekListeSatirVM`, `DestekDetayVM` (durum
  seçenekleri ve "çözülebilir mi" bilgisiyle).
- `Views/Destek/Index.cshtml`, `Detay.cshtml` — atama/durum/çözüm/not formları
  duruma göre koşullu gösteriliyor (örn. kapatılmış kayıtta hiçbir işlem formu yok).
- `_Layout.cshtml`'e BilgiIslem/Admin için "Destek Paneli" menü öğesi eklendi.

### Uçtan uca test edildi

- Personel `/Destek`'e erişemedi (rol engeli çalışıyor), BilgiIslem tüm kayıtları gördü.
- "Üzerime Al" → durum Yeni'den Kontrol Ediliyor'a geçti, atanan kişi göründü.
- Durum Değiştir (Kontrol Ediliyor → Üzerinde Çalışılıyor) → geçmişe işlendi.
- Çözüm Gir → durum Çözüldü'ye geçti, Tamamlanma Tarihi dolduruldu.
- Personel kendi görünümünde çözüm açıklamasını ve tam geçmişi gördü.
- Çözüldü durumunda "Üzerime Al" ve "Çözüm Gir" formları doğru şekilde gizlendi;
  durum seçenekleri yalnızca izinli hedefleri (Kapatıldı, Üzerinde Çalışılıyor) gösterdi.

## AŞAMA 8 — Yapılanlar

- `DestekController.Index` bir `DestekFiltreVM` (GET formu) kabul edecek şekilde
  genişletildi: metin arama (Başlık/TalepNo), Durum, Kategori, Öncelik ve tarih
  aralığı (Oluşturulma Tarihi) filtreleri — hepsi isteğe bağlı, birlikte kullanılabilir.
- **`IDashboardService` / `DashboardService`**: durum bazında sayaç (Toplam, Yeni,
  Kontrol Ediliyor, Üzerinde Çalışılıyor, Beklemede, Çözüldü, Kapatıldı) ve
  "açık + öncelik Yüksek/Kritik" özel sayacı tek sorguyla (GroupBy) hesaplar.
- **`PanelController`** (`[Authorize(Roles="BilgiIslem,Admin")]`): `Index` — özet
  kartları gösterir; her kart Destek listesine ilgili duruma filtrelenmiş şekilde
  bağlanır (`asp-route-durum`), böylece dashboard ile liste aynı filtre mekanizmasını
  paylaşır, ayrı bir sorgu/kod tekrarı oluşmaz.
- `_Layout.cshtml`'e BilgiIslem/Admin için "Panel" menü öğesi eklendi (Destek
  Paneli'nden önce).
- `docs/`: planda `DurumGecisKurali` bu aşamaya, arama/filtre/dashboard da bu
  aşamaya yazılmıştı; `DurumGecisKurali` AŞAMA 7'de tamamlandığı için burada sadece
  arama/filtre/dashboard kaldı.

### Uçtan uca test edildi

- Panel sayaçları doğru: 2 toplam kayıttan 1'i Yeni, 1'i Çözüldü; "açık
  Yüksek/Kritik" sayacı 1 (Çözüldü ama henüz Kapatılmamış, önceliği Yüksek olan kayıt).
- Destek listesinde: filtresiz 2 kayıt; `Durum=Yeni` → 1 kayıt; metin arama
  ("Yazıcı") → yalnızca ilgili kayıt; `KategoriId` filtresi → doğru kayıt;
  gelecekteki bir tarih aralığı → 0 kayıt (boş durum mesajı doğru göründü).
- Panel'deki "Çözüldü" kartına tıklanan link (`?durum=5`) Destek listesini doğru filtreledi.

## AŞAMA 9 — Yapılanlar

- **Tutarlı kart teması**: `site.css`'e global `.card` kuralı eklendi (ince kenarlık +
  hafif gölge) — artık her sayfada kart görünümü tek yerden yönetiliyor, tekil
  `shadow-sm` sınıfı tekrarına gerek kalmadı.
- **Mobilde tablo → kart dönüşümü**: yeni `.tablo-kart` CSS sınıfı, 768px altında
  tablo başlığını gizleyip her satırı bağımsız bir karta çeviriyor (`data-label`
  öznitelikleriyle). "Taleplerim" ve "Destek Paneli" listelerine uygulandı.
- **Bootstrap grid hatası düzeltildi**: birçok sayfada (`Home/Index`, `Hesap/Giris`,
  `Hesap/Profil`, `Talep/Olustur`, `Talep/Detay`, `Destek/Index`, `Destek/Detay`)
  grid sütunları yalnızca `col-md-*`/`col-lg-*`/`col-sm-*` ile tanımlanmıştı — bu,
  belirtilen kırılma noktasının **altındaki** ekranlarda (ör. mobil telefon) o
  `<div>`'in hiçbir grid genişlik kuralına sahip olmaması ve içeriğine göre
  düzensiz boyutlanması anlamına geliyordu. Her yere temel bir `col-12` (veya
  `col-6`) eklenerek mobilde düzgün alt alta dizilme garanti edildi.
- Destek panelindeki filtre formu da aynı şekilde mobilde tek sütun, masaüstünde
  çok sütunlu düzene geçecek şekilde düzeltildi.

### Doğrulama

Görsel bir tarayıcı/ekran görüntüsü aracı bu ortamda yok; bu yüzden değişiklikler
(a) CSS/HTML mantığı satır satır incelenerek, (b) tüm ana sayfaların HTTP üzerinden
hâlâ 200 döndüğü ve yeni `tablo-kart`/`data-label` işaretlemesinin gerçekten
render edildiği doğrulanarak kontrol edildi. Sayfalar: Anasayfa, Profil,
Taleplerim, Yeni Talep, Talep Detayı, Destek Paneli, Destek Detayı, Panel — hepsi
sorunsuz yükleniyor.

## AŞAMA 10 — Yapılanlar

- **Eksik bulundu ve düzeltildi**: `Program.cs`'te Development ortamı için hiçbir
  exception-handling middleware'i yoktu (`UseDeveloperExceptionPage()` hiç
  çağrılmıyordu — sadece üretim dalı vardı). Artık Development'ta ayrıntılı hata
  sayfası, üretimde `/Home/Error` ile genel Türkçe sayfa gösteriliyor.
- **Global CSRF koruması**: `AutoValidateAntiforgeryTokenAttribute` tüm
  controller'lara filtre olarak eklendi — artık her POST/PUT/DELETE action'ı,
  üzerinde `[ValidateAntiForgeryToken]` unutulmuş olsa bile otomatik korunuyor.
  Mevcut `[ValidateAntiForgeryToken]` öznitelikleri dokümantasyon amaçlı kaldı.
- **404/403 için Türkçe sayfalar**: `HataController` + `Views/Hata/Kod.cshtml`,
  `app.UseStatusCodePagesWithReExecute("/Hata/{0}")` ile devreye alındı. Artık
  `NotFound()` dönen controller action'ları (ör. başkasının talebine erişim
  denemesi) veya var olmayan bir URL, boş/çıplak bir yanıt yerine kurumsal
  tasarımlı bir Türkçe sayfa gösteriyor.
- **Temel güvenlik başlıkları**: `X-Content-Type-Options: nosniff` ve
  `X-Frame-Options: DENY` tüm yanıtlara ekleniyor.

### Uçtan uca test edildi

- Var olmayan bir URL → 404, Türkçe "Sayfa Bulunamadı" sayfası (stack trace yok).
- Başkasının talebine erişim denemesi (`/Talep/Detay/999`) → aynı Türkçe 404 sayfası.
- Geçerli oturumda ama CSRF token'ı olmadan gönderilen POST → **400** ile reddedildi.
- Yanıt başlıklarında `X-Content-Type-Options` ve `X-Frame-Options` doğrulandı.

## AŞAMA 11 — Yapılanlar

- **`tests/BBYS.Tests`** xUnit test projesi oluşturuldu, solution'a eklendi,
  `BBYS.Web`'e proje referansı verildi. Test için `Microsoft.EntityFrameworkCore.InMemory`
  eklendi (yalnızca test projesinde — gerçek uygulama SQL Server'la çalışmaya devam
  ediyor; her test kendi izole, taze InMemory veritabanını kullanıyor, gerçek
  SQL Server'a hiç bağlanmıyor).
- **`DurumGecisKuraliTests`**: 15 durum çifti için izinli/izinsiz geçişleri,
  Kapatıldı'nın hiçbir yere geçemediğini, Yeni'nin sadece Kontrol Ediliyor'a
  geçebildiğini doğrular.
- **`TalepServiceTests`**: `TalepNo` formatı ve ardışık kayıtların farklı numara
  alması, "Oluşturuldu" hareketinin otomatik kaydı, sahiplik kontrolü (başkasının
  kaydına not eklenemez), kapatılmış kayda not eklenemez, üzerine alma ile
  atama+durum geçişi, geçersiz durum geçişinin reddi (ve durumun değişmediğinin
  doğrulanması), çözüm girme ile Tamamlanma Tarihi'nin dolması.
- **`EnumGorunumUzantilariTests`**: her enum değeri için beklenen tam Türkçe
  etiketi doğrudan kontrol eder.

### Bulunan ve düzeltilen bir hata — testin kendisinde

İlk yazımda `EnumGorunumUzantilariTests`, "Etiket() ham enum adından farklı olsun"
mantığıyla yazılmıştı. Bu, `TalepDurumu.Yeni` ("Yeni"), `Beklemede`, `Oncelik.Normal`
ve `Kritik` gibi Türkçe karşılığı zaten enum adıyla birebir aynı olan değerlerde
yanlış pozitif başarısızlık üretti (uygulama kodu doğruydu, test mantığı yanlıştı).
Test, her değer için beklenen tam Türkçe metni doğrudan doğrulayacak şekilde
yeniden yazıldı.

### Doğrulama

```bash
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && dotnet test tests/BBYS.Tests/BBYS.Tests.csproj'
```
**Sonuç: 45/45 test başarılı.** `dotnet build` tüm solution için (BBYS.Web + BBYS.Tests) 0 uyarı/0 hata ile geçti.

## AŞAMA 12 — Yapılanlar (son aşama)

Bulunan ve düzeltilen gerçek sorunlar:

- **Güvenlik açığı — test kullanıcıları her ortamda seed ediliyordu**: `SeedData.SeedAsync`
  ortam farkı gözetmeden roller kadar test kullanıcılarını (bilinen şifrelerle: `Admin123!`
  vb.) ve örnek talebi de her başlangıçta ekliyordu. Bu, gerçek bir üretim veritabanına
  bağlanıldığında demo hesapların da oluşacağı anlamına geliyordu. **Düzeltildi**: temel
  veriler (roller/departmanlar/kategoriler) her ortamda, test kullanıcıları ve örnek
  talep ise **sadece `IsDevelopment()` true iken** seed ediliyor.
- **Anasayfada unutulmuş metin**: "Sistem geliştirme aşamasındadır. Giriş ekranı ve talep
  modülleri sonraki aşamalarda eklenecektir." yazısı AŞAMA 1'den kalmıştı ve artık yanlıştı
  (o modüller AŞAMA 4-6'da tamamlanmıştı). Kaldırılıp yerine giriş yapılmamışsa bir
  "Giriş Yap" butonu eklendi.
- **Kod içi güncelliğini yitirmiş yorumlar**: `TalepDurumu.cs`, `YonetimController.cs`,
  `SeedData.cs` içinde artık geçersiz "AŞAMA X'te eklenecek" ifadeleri güncellendi/kaldırıldı.
- **Dosya sahipliği hatası**: proje ağacının büyük bölümü, SQL Server kurulumu sırasında
  yapılan `-u root` komutlarının yan etkisiyle yanlışlıkla `root` kullanıcısına ait kalmıştı
  (WSL paylaşım tuhaflığı). `chown -R hamo_21:hamo_21` ile düzeltildi; sorun giderme adımı
  `docs/GELISTIRME-ORTAMI.md`'ye eklendi.
- **README'ye "Bilinen Sınırlamalar" bölümü eklendi**: Yönetim (Admin) CRUD ekranlarının
  henüz yazılmadığı, şifre sıfırlama/e-posta doğrulama akışı ve dosya eki desteğinin
  bilinçli olarak kapsam dışı bırakıldığı açıkça belirtildi.

### Son doğrulama (çalışır son sürüm)

```bash
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && dotnet build'                              # 0 uyarı, 0 hata
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && dotnet test tests/BBYS.Tests/BBYS.Tests.csproj'  # 45/45 test başarılı
```
Uygulama çalıştırılıp: anasayfadaki eski metnin kaldırıldığı, Development seed'inin
(test kullanıcıları + örnek talep) hâlâ doğru çalıştığı, ve `/Yonetim`'in Admin için
erişilebilir kaldığı doğrulandı.

---

**Proje planının tamamı (AŞAMA 0-12) tamamlandı.** Sistem uçtan uca çalışır durumda:
kimlik doğrulama, talep oluşturma/takip, Bilgi İşlem yönetim paneli, arama/filtre,
dashboard, responsive arayüz, güvenlik sertleştirmesi ve otomatik testlerle.
Bilinen sınırlamalar için bkz. kök `README.md`.

---

## Ek Düzeltmeler (AŞAMA 12 sonrası — kullanıcı testi geri bildirimi)

Kullanıcı canlı uygulamayı test edip geri bildirim verdi; bulunan gerçek sorunlar
düzeltildi:

- **Footer hatası**: Sayfa altındaki telif hakkı yazısı her sayfada ekranın aynı
  noktasında sabit kalıp içeriğin üstüne biniyordu. **Kök neden**: varsayılan proje
  şablonundan kalma `Views/Shared/_Layout.cshtml.css` dosyası `.footer { position:
  absolute; bottom: 0; }` tanımlıyordu — AŞAMA 1'de layout flexbox tabanlı yeni bir
  footer'a geçirilirken bu eski dosya silinmemişti, ikisi çakışıyordu. Dosya (ve
  `_Layout.cshtml`'deki artık anlamsız `~/BBYS.Web.styles.css` bundle referansı)
  kaldırıldı.
- **Profil düzenleme eklendi**: `ProfilDuzenleVM`, `HesapController.ProfilDuzenle`
  (GET/POST), `Views/Hesap/ProfilDuzenle.cshtml`. Kullanıcı kendi Ad/Soyad/Telefon
  bilgisini güncelleyebiliyor; e-posta/sicil no/departman kasıtlı olarak
  düzenlenemez bırakıldı (bunlar Bilgi İşlem/Admin'in yönetim alanı).
- **Kullanılmayan statik kütüphane dosyaları temizlendi**: varsayılan şablonun
  getirdiği ama hiç referans edilmeyen Bootstrap varyantları (grid, reboot,
  utilities, rtl, esm, unminified) ve jQuery varyantları (unminified, slim,
  additional-methods) silindi. Yalnızca gerçekten kullanılan dosyalar kaldı
  (`bootstrap.min.css`, `bootstrap.bundle.min.js`, `jquery.min.js`,
  `jquery.validate.min.js`, `jquery.validate.unobtrusive.min.js` + lisans dosyaları).
- **Eski Windows kopyası silindi**: `C:\Users\Hamza Altındağ\BBYS` (AŞAMA 3'te
  WSL'e taşınırken geride bırakılan, artık güncellenmeyen kopya) kullanıcı onayıyla
  tamamen kaldırıldı — kafa karışıklığına neden oluyordu (kullanıcı yanlışlıkla bu
  eski kopyadaki `README.md`'yi açmıştı).
- **Kod içi güncelliğini yitirmiş yorumlar** (`TalepDurumu.cs`, `YonetimController.cs`,
  `SeedData.cs`, anasayfadaki eski "sonraki aşamalarda eklenecek" metni) güncellendi.

Doğrulama: `dotnet build` → 0/0, `dotnet test` → 45/45, uygulama çalıştırılıp
footer düzeltmesi ve profil düzenleme uçtan uca test edildi.
