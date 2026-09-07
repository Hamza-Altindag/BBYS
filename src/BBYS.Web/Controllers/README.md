# Controllers

İstek akışını yöneten sınıflar. Controller'lar ince tutulur: doğrulama sonucunu kontrol
eder, servisi çağırır, uygun View veya yönlendirmeyi döndürür. İş kuralı `Services/` içindedir.

| Controller | Aşama | Rol | Görevi |
|-----------|-------|-----|--------|
| `HomeController` | ✅ 1 | herkes | Anasayfa, hata sayfası |
| `HesapController` | ✅ 4 | herkes / giriş | Giriş, çıkış, profil, profil düzenleme |
| `TalepController` | ✅ 5-6 | herkes (kendi kaydı) | Talep oluşturma, kendi kayıtları, detay, not ekleme |
| `DestekController` | ✅ 7-8 | BilgiIslem, Admin | Tüm talepler + arama/filtre, üzerine alma, durum, çözüm, not |
| `PanelController` | ✅ 8 | BilgiIslem, Admin | Dashboard özet ve sayaçlar |
| `YonetimController` | ✅ 4 (rol koruması) | Admin | Şu an sadece iskelet — CRUD ekranları yok, bkz. README "Bilinen Sınırlamalar" |
| `HataController` | ✅ 10 | herkes | 404 / 403 gibi durum kodları için Türkçe sayfa (500 → `Home/Error`) |

Kurallar:
- Tüm POST/PUT/DELETE action'ları global `AutoValidateAntiforgeryTokenAttribute` filtresiyle
  otomatik CSRF korumasına sahiptir (AŞAMA 10); `[ValidateAntiForgeryToken]` öznitelikleri
  ek dokümantasyon amaçlı duruyor.
- Erişim `[Authorize(Roles = "...")]` ile kısıtlanır.
