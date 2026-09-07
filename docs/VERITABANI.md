# Veritabanı Modeli

Microsoft SQL Server + Entity Framework Core (Code First).
Şema **AŞAMA 3**'te migration ile oluşturulacaktır.

## Tablolar

### Kullanicilar  (Identity `AspNetUsers` genişletilmiş)
| Alan | Tip | Not |
|------|-----|-----|
| Id | string (GUID) | PK |
| Email / UserName | string | giriş için, benzersiz |
| PasswordHash | string | Identity hash'ler — asla düz metin |
| Ad, Soyad | string(100) | zorunlu |
| SicilNo | string(20) | benzersiz index, nullable |
| Telefon | string(20) | nullable |
| DepartmanId | int? | FK → Departmanlar |
| AktifMi | bool | pasif kullanıcı giriş yapamaz |
| OlusturulmaTarihi | datetime2 | |

### Roller  (`AspNetRoles`)
Seed ile: `Personel`, `BilgiIslem`, `Admin`.

### Departmanlar
| Id (PK) | Ad (benzersiz, 150) | AktifMi (bool) |

### Kategoriler
| Id (PK) | Ad (benzersiz, 100) | SiraNo (int) | AktifMi (bool) |

Seed: Bilgisayar, Yazıcı, Ethernet/Ağ, Telefon, Kartlı Geçiş Sistemi,
Kamera/Güvenlik, İnternet Bağlantısı, Yazılım, Donanım, Diğer.

### Talepler
| Alan | Tip | Not |
|------|-----|-----|
| Id | int | PK |
| TalepNo | string(20) | benzersiz index, `BBYS-2026-000123` biçimi, serviste üretilir |
| Baslik | string(150) | zorunlu |
| Aciklama | string(2000) | zorunlu |
| TalepTuru | int (enum) | Arıza / Talep-İhtiyaç / Şikayet |
| KategoriId | int | FK → Kategoriler (Restrict) |
| Oncelik | int (enum) | Düşük / Normal / Yüksek / Kritik |
| Durum | int (enum) | Yeni / Kontrol Ediliyor / Üzerinde Çalışılıyor / Beklemede / Çözüldü / Kapatıldı |
| Konum | string(200) | bina / kat / oda |
| OlusturanKullaniciId | string | FK → Kullanicilar (Restrict) |
| DepartmanId | int | FK → Departmanlar (Restrict) |
| AtananKullaniciId | string? | FK → Kullanicilar (Restrict), nullable |
| CozumAciklamasi | string(2000)? | nullable |
| OlusturulmaTarihi | datetime2 | |
| GuncellenmeTarihi | datetime2 | her değişiklikte güncellenir |
| TamamlanmaTarihi | datetime2? | Çözüldü/Kapatıldı olunca dolar |

Index: `TalepNo` (benzersiz), `Durum`, `Oncelik`, `KategoriId`,
`OlusturanKullaniciId`, `AtananKullaniciId`, `OlusturulmaTarihi`.

### TalepHareketleri  (not + durum geçmişi)
| Alan | Tip | Not |
|------|-----|-----|
| Id | int | PK |
| TalepId | int | FK → Talepler (Cascade) |
| IslemYapanKullaniciId | string | FK → Kullanicilar (Restrict) |
| HareketTuru | int (enum) | NotEklendi / DurumDegisti / Atandi / CozumGirildi / Kapatildi / YenidenAcildi |
| Aciklama | string(1000)? | not metni veya açıklama |
| EskiDurum | int? | durum değişiminde |
| YeniDurum | int? | durum değişiminde |
| Tarih | datetime2 | |

Index: `TalepId`.

## İlişkiler

```
Departman 1 ──< Kullanici          (SET NULL / Restrict)
Departman 1 ──< Talep               (Restrict)
Kategori  1 ──< Talep               (Restrict)
Kullanici 1 ──< Talep   (Olusturan) (Restrict)
Kullanici 0..1 ──< Talep (Atanan)   (Restrict, nullable)
Talep     1 ──< TalepHareketi       (Cascade)
Kullanici 1 ──< TalepHareketi       (Restrict)
```

## Enum'lar

| Enum | Değerler |
|------|----------|
| `TalepTuru` | Ariza = 1, TalepIhtiyac = 2, Sikayet = 3 |
| `Oncelik` | Dusuk = 1, Normal = 2, Yuksek = 3, Kritik = 4 |
| `TalepDurumu` | Yeni = 1, KontrolEdiliyor = 2, UzerindeCalisiliyor = 3, Beklemede = 4, Cozuldu = 5, Kapatildi = 6 |
| `HareketTuru` | NotEklendi = 1, DurumDegisti = 2, Atandi = 3, CozumGirildi = 4, Kapatildi = 5, YenidenAcildi = 6 |

## Durum Geçiş Kuralları

```
Yeni                 → Kontrol Ediliyor
Kontrol Ediliyor     → Üzerinde Çalışılıyor | Beklemede | Çözüldü
Üzerinde Çalışılıyor → Beklemede | Çözüldü
Beklemede            → Üzerinde Çalışılıyor | Çözüldü
Çözüldü              → Kapatıldı | Üzerinde Çalışılıyor (yeniden açma)
Kapatıldı            → (son durum, değişmez)
```

Geçersiz geçiş denemesi Türkçe hata mesajıyla reddedilir; her geçerli geçiş
`TalepHareketleri` tablosuna yazılır.
