# Models/Enums

Sabit değer kümeleri. Bunlar veritabanında ayrı tablo değil, `int` olarak saklanır;
geçerli değerler ve geçiş kuralları kod tarafında kontrol edilir.

**AŞAMA 3**'te eklendi:

| Enum | Değerler |
|------|----------|
| `TalepTuru` | Ariza = 1, TalepIhtiyac = 2, Sikayet = 3 |
| `Oncelik` | Dusuk = 1, Normal = 2, Yuksek = 3, Kritik = 4 |
| `TalepDurumu` | Yeni = 1, KontrolEdiliyor = 2, UzerindeCalisiliyor = 3, Beklemede = 4, Cozuldu = 5, Kapatildi = 6 |
| `HareketTuru` | NotEklendi, DurumDegisti, Atandi, CozumGirildi, Kapatildi, YenidenAcildi |

Not: Kategori ve Departman kurum tarafından yönetilebildiği için enum değil, tablo olarak tutulur.
