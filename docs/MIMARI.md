# Mimari

## Genel Yaklaşım

Tek bir ASP.NET Core MVC web projesi (`BBYS.Web`) içinde, sorumlulukları klasörlerle
ayrılmış katmanlı yapı. Küçük/orta ölçekli kurumsal uygulama için ayrı Class Library'lere
bölmek gereksiz karmaşa oluşturacağından tercih edilmemiştir.

```
İstek → Controller → Service → DbContext (EF Core) → SQL Server
                ↓
             ViewModel → Razor View → HTML
```

## Katmanlar

| Katman | Klasör | Görevi |
|--------|--------|--------|
| Sunum | `Controllers/`, `Views/`, `wwwroot/` | HTTP istekleri, arayüz üretimi |
| Taşıma | `Models/ViewModels/` | View ↔ Controller arası veri + form doğrulama |
| İş kuralı | `Services/` | Talep yaşam döngüsü, durum geçişleri, dashboard hesapları |
| Domain | `Models/Entities/`, `Models/Enums/` | Veritabanı varlıkları ve sabit kümeler |
| Veri erişimi | `Data/` | `BbysDbContext`, migration'lar, seed verisi |

## Temel Kararlar

- **Durum ve Öncelik enum** olarak tutulur (ayrı tablo değil): sabit kümeler, geçiş
  kuralları kodda kontrol edilir; tabloya taşımak gereksiz JOIN ve yönetim ekranı demektir.
- **Kategori ve Departman tablo** olarak tutulur: kurum zamanla ekleme/çıkarma yapabilmeli.
- **Tek `TalepHareketleri` tablosu**: hem not ekleme hem durum geçmişi aynı kronolojik akışta.
- **Silme davranışı `Restrict`**: kullanıcı/kategori silinse bile talep geçmişi korunur;
  kayıtlar silinmez, pasife çekilir (`AktifMi = false`).
- **Yetki kontrolü çift katmanlı**: hem `[Authorize(Roles = ...)]` hem servis içinde
  sahiplik doğrulaması (personel yalnızca kendi kaydına erişir).
- **Kültür `tr-TR`**: tarih/sayı biçimi ve doğrulama mesajları Türkçe.

## Kimlik Doğrulama ve Yetkilendirme

- ASP.NET Core Identity, EF Core ile `AspNet*` tablolarını kullanır.
- Cookie tabanlı oturum. Şifreler Identity tarafından hash'lenir (asla düz metin).
- Roller: `Personel`, `BilgiIslem`, `Admin`.
- Controller/action düzeyinde rol bazlı erişim; giriş yapmamış kullanıcı giriş sayfasına yönlenir.

## Güvenlik Önlemleri (AŞAMA 10'da tamamlanır)

- Tüm POST formlarında Anti-Forgery Token (CSRF).
- Model + input validation (Data Annotations, sunucu + istemci).
- EF Core parametreli sorgular → SQL Injection'a kapalı.
- Üretimde ham hata / stack trace gösterilmez; özel hata sayfaları.
- Development / Production ayarları ayrıdır.
