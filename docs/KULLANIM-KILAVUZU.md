# BBYS Kullanım Kılavuzu

Bu kılavuz, projeyi nasıl çalıştıracağını ve sistemde neler yapabileceğini adım
adım anlatır. Teknik bir bilgi gerektirmez — komutları olduğu gibi kopyalayıp
çalıştırman yeterli.

---

## 1. Ön Koşul: WSL2 ve SQL Server çalışıyor olmalı

Bu proje Windows'ta değil, bilgisayarındaki **WSL2 (Ubuntu)** ortamında çalışıyor
(nedeni için bkz. `GELISTIRME-ORTAMI.md`). Bu ortam zaten kurulu; her seferinde
yeniden kurmana gerek yok, sadece **veritabanı servisinin açık olduğundan emin
olmalısın**.

PowerShell veya Windows Terminal aç, şu komutu çalıştır:

```bash
wsl -d Ubuntu -u root -- bash -lc "systemctl is-active mssql-server || systemctl start mssql-server"
```

`active` yazısını görürsen veritabanı hazır demektir.

---

## 2. Uygulamayı Başlatma

Aynı terminalde şu komutu çalıştır (tek satır, olduğu gibi kopyala):

```bash
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/BBYS.Web --urls http://0.0.0.0:5109'
```

Birkaç saniye sonra ekranda şuna benzer satırlar göreceksin:

```
Now listening on: http://0.0.0.0:5109
Application started. Press Ctrl+C to shut down.
```

**Bu terminali kapatma** — uygulama bu pencere açık kaldığı sürece çalışır.
Kapatırsan (veya `Ctrl+C` basarsan) uygulama durur.

> İlk çalıştırmada sistem otomatik olarak roller, örnek departman/kategori
> verileri ve test kullanıcılarını oluşturur — hiçbir ekstra adım gerekmez.

---

## 3. Tarayıcıda Açma

Herhangi bir tarayıcıda (Chrome, Edge...) şu adrese git:

### **http://localhost:5109**

Anasayfayı görmelisin. Görmüyorsan bkz. bu kılavuzun sonundaki "Sorun Giderme"
bölümü.

---

## 4. Giriş Yapma

Sağ üstteki **"Giriş Yap"** bağlantısına tıkla. Sistemde 3 hazır test kullanıcısı
var (gerçek kullanımda bunlar yerine Bilgi İşlem'in oluşturduğu gerçek personel
hesapları kullanılır):

| E-posta | Şifre | Rolü | Neyi temsil eder |
|---|---|---|---|
| `personel@bbys.local` | `Personel123!` | Personel | Sıradan bir belediye çalışanı |
| `bilgiislem@bbys.local` | `BilgiIslem123!` | Bilgi İşlem | Arıza/talepleri çözen destek personeli |
| `admin@bbys.local` | `Admin123!` | Admin | Yönetici (Bilgi İşlem yetkileri + fazlası) |

Her rol farklı menü öğeleri ve yetkiler görür.

---

## 5. Personel Olarak Neler Yapabilirsin

`personel@bbys.local` ile giriş yap.

1. **Üstteki "Taleplerim"** bağlantısına tıkla → daha önce oluşturulmuş örnek bir
   arıza kaydı ("Bilgisayar açılmıyor") göreceksin.
2. **"+ Yeni Talep"** butonuna tıkla → formu doldur (başlık, açıklama, kategori,
   öncelik, konum) → **"Talebi Gönder"**. Otomatik bir takip numarası
   (`BBYS-2026-xxxxxx`) alacaksın.
3. Listedeki bir kaydın **"Detay"** butonuna tıkla → kaydın tüm bilgilerini,
   geçmişini (kim ne zaman ne yaptı) ve varsa çözüm açıklamasını gör.
4. Kayıt henüz kapatılmadıysa, detay sayfasının altındaki **"Not Ekle"** kutusuna
   ek bilgi yazıp gönderebilirsin.
5. **Sağ üstteki e-posta adresine** (kendi adına) tıklayarak **profilini**
   görebilirsin.

> Personel yalnızca **kendi** kayıtlarını görebilir — başka bir personelin
> talebine asla erişemez (adres çubuğuna elle bir ID yazsa bile).

---

## 6. Bilgi İşlem Olarak Neler Yapabilirsin

Çıkış yapıp `bilgiislem@bbys.local` ile tekrar giriş yap.

1. **"Panel"** → toplam kayıt sayısı, duruma göre dağılım (Yeni, Kontrol Ediliyor,
   Üzerinde Çalışılıyor, Beklemede, Çözüldü, Kapatıldı) ve "öncelik Yüksek/Kritik"
   sayacını gör. Bir sayaca tıklarsan, listedeki ilgili kayıtlara filtrelenerek gidersin.
2. **"Destek Paneli"** → sistemdeki **tüm** talepleri gör (sadece kendi kayıtların değil).
   Üstteki formla **arama** (başlık/talep no), **durum**, **kategori**, **öncelik**
   ve **tarih aralığına** göre filtreleyebilirsin.
3. Bir kaydın **"İncele"** butonuna tıkla:
   - Kayıt kimseye atanmamışsa **"Üzerime Al"** butonuyla kendi üzerine alabilirsin
     (durum otomatik "Kontrol Ediliyor"a geçer).
   - **"Durum Değiştir"** kutusuyla kaydın durumunu ilerletebilirsin (sadece
     mantıklı geçişler sunulur — örn. "Yeni"den doğrudan "Çözüldü"ye atlanamaz).
   - **"Çözüm Gir"** kutusuna yapılan işlemi yazıp gönderirsen, kayıt otomatik
     "Çözüldü" durumuna geçer ve tamamlanma tarihi kaydedilir.
   - **"Not Ekle"** ile genel bir not bırakabilirsin.

---

## 7. Admin Olarak Neler Yapabilirsin

Çıkış yapıp `admin@bbys.local` ile giriş yap. Bilgi İşlem'in yaptığı her şeye ek
olarak üstte **"Yönetim"** menüsünü görürsün. **Not:** kullanıcı/departman/kategori
düzenleme ekranları henüz yazılmadı (bkz. kök `README.md` — "Bilinen
Sınırlamalar") — bu sayfa şu an sadece Admin rolünün doğru çalıştığını gösteren
bir yer tutucu.

---

## 8. Uygulamayı Durdurma

Uygulamayı çalıştırdığın terminal penceresine geri dön ve `Ctrl+C` bas. Ya da
pencereyi kapat.

---

## 9. Sorun Giderme

**Tarayıcı "bağlanılamıyor" diyor:**
- Uygulamayı başlattığın terminal hâlâ açık mı, "Application started" yazısı
  çıktı mı kontrol et.
- SQL Server servisinin çalıştığından emin ol (bkz. Adım 1).

**Uygulama açılışta hata verip kapanıyor:**
- `ASPNETCORE_ENVIRONMENT=Development` kısmını komuttan çıkarmadığından emin ol
  — bu olmadan bağlantı cümlesi doğru okunmuyor (bkz. `GELISTIRME-ORTAMI.md`).

**Bir dosyayı düzenlerken "EPERM" hatası alıyorsan:**
- Bkz. `GELISTIRME-ORTAMI.md` içindeki "EPERM" sorun giderme bölümü.

Daha fazla detay ve teknik komutlar için: **[GELISTIRME-ORTAMI.md](GELISTIRME-ORTAMI.md)**.
