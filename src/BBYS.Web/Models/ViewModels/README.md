# Models/ViewModels

Controller ile View arasında taşınan veri sınıfları. Entity'ler doğrudan View'a
gönderilmez; böylece sadece gereken alanlar taşınır ve güvenlik (over-posting) sağlanır.

Planlanan ViewModel'ler (ilgili aşamada eklenir):

- **Hesap/** — `GirisVM`, `ProfilVM` ✅ (AŞAMA 4), `ProfilDuzenleVM` ✅ (AŞAMA 12 sonrası)
- **Talep/** — `TalepListeSatirVM`, `TalepDetayVM`, `TalepHareketiVM`, `TalepOlusturVM`, `NotEkleVM` ✅ (AŞAMA 5-6)
- **Destek/** — `DestekListeSatirVM`, `DestekDetayVM`, `DestekFiltreVM` ✅ (AŞAMA 7-8).
  Durum güncelleme/atama gibi POST'lar VM yerine doğrudan basit parametre alır
  (`int id, TalepDurumu yeniDurum, string? aciklama` vb.) — 2-3 alan için ayrı bir
  sınıf gereksiz karmaşa olurdu.
- **Panel/** — `PanelOzetVM` ✅ (AŞAMA 8)

Kurallar:
- Doğrulama öznitelikleri (`[Required]`, `[StringLength]` ...) burada tanımlanır, Türkçe mesajlarla.
- İş mantığı içermez.
