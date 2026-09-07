# Services

İş kuralı (business logic) katmanı. Controller'lar ince kalır; asıl mantık burada.

Planlanan servisler:

| Servis | Aşama | Sorumluluğu |
|--------|-------|-------------|
| `ITalepService` / `TalepService` | ✅ AŞAMA 6-7 | Talep oluşturma, `TalepNo` üretimi, durum değiştirme, atama, not/çözüm ekleme, hareket kaydı |
| `DurumGecisKurali` | ✅ AŞAMA 7 (plandan öne alındı) | Hangi durumdan hangi duruma geçilebileceğini kontrol eder |
| `IDashboardService` / `DashboardService` | ✅ AŞAMA 8 | Bilgi İşlem paneli sayaçları ve özet veriler |

Kurallar:
- Servisler DI ile kaydedilir (`Program.cs`).
- Yetki/sahiplik kontrolü (personel sadece kendi kaydına erişir) burada da doğrulanır — sadece arayüzde gizlemek yeterli değildir.
- Aşırı katman ve gereksiz soyutlamadan kaçınılır.
