# Geliştirme Ortamı (WSL2)

Bu makinede Windows **Smart App Control** güvenlik özelliği, yeni derlenen/imzasız
`.dll` dosyalarının çalıştırılmasını engellediği için (AŞAMA 3'te tespit edildi),
geliştirme **WSL2 (Windows Subsystem for Linux) — Ubuntu** içine taşındı. Bu sayfa
bu ortamın nasıl kurulduğunu ve nasıl kullanılacağını anlatır.

## Proje nerede?

**Kanonik (güncel) proje klasörü artık WSL'in Linux dosya sistemindedir:**

- WSL içinden: `~/BBYS` (yani `/home/hamo_21/BBYS`)
- Windows'tan (Gezgin, VS Code, Claude Code): `\\wsl.localhost\Ubuntu\home\hamo_21\BBYS`

Windows tarafındaki eski kopya (`C:\Users\Hamza Altındağ\BBYS`, AŞAMA 0-3'ün ilk
hali) kafa karıştırdığı için silindi (AŞAMA 12 sonrası temizlik). Proje üzerinde
çalışmaya devam etmek için her zaman `\\wsl.localhost\Ubuntu\home\hamo_21\BBYS`
yolunu kullan — bu, VS Code'da da açman gereken tek klasördür.

**Neden?** .NET projelerini Windows dosya sisteminde (`/mnt/c/...`) tutup WSL
içinden derlemek, dosya izin/zaman damgası hataları veriyor (DrvFs sınırlaması).
Projeyi doğrudan Linux dosya sisteminde tutmak hem bu sorunu ortadan kaldırıyor
hem de Microsoft'un resmi önerisiyle örtüşüyor (VS Code + WSL geliştirme modeli).

## VS Code ile açmak

1. VS Code'da **"WSL" uzantısını** kur (Remote Development paketinin parçası).
2. `Ctrl+Shift+P` → **"WSL: Reopen Folder in WSL"** ya da doğrudan bir WSL terminalinde:
   ```bash
   cd ~/BBYS && code .
   ```
   Bu şekilde açılan pencere doğrudan Linux dosya sistemi üzerinde çalışır (en performanslı yol).
   Alternatif olarak Windows Gezgin'den `\\wsl.localhost\Ubuntu\home\hamo_21\BBYS` yolunu açıp
   normal bir Windows klasörü gibi de düzenleyebilirsin.

## Kurulu bileşenler (WSL Ubuntu içinde)

| Bileşen | Detay |
|---|---|
| Ubuntu | 26.04 LTS (WSL2) |
| .NET SDK | 10.0.400 — `~/.dotnet` (PATH `~/.profile` içinde tanımlı) |
| dotnet-ef | 10.0.11 (global tool) |
| SQL Server | 2022 Developer Edition, `mssql-server` paketi, systemd servisi |

> Not: Ubuntu 26.04 çok yeni bir sürüm olduğu için `mssql-server` paketinin bağımlı
> olduğu eski bir OpenLDAP kütüphanesi (`liblber-2.5.so.0`) depoda yoktu; Ubuntu 22.04
> deposundan indirilip `/usr/lib/x86_64-linux-gnu/`'a manuel kopyalandı. İleride
> `apt upgrade` bu dosyaları silerse aynı adım tekrarlanmalı (bkz. bu dosyanın sonu).

## Veritabanı bağlantı bilgileri (sadece geliştirme)

```
Sunucu   : localhost (WSL içinden)
Veritabanı: BbysDb
Kullanıcı: sa
Parola   : (repoda tutulmaz — kendi SQL Server kurulumundaki sa parolası)
```

Bağlantı cümlesi **repoya yazılmaz**. Geliştirmede .NET **user-secrets** içinde tutulur
(`BBYS.Web.csproj` içinde `UserSecretsId` tanımlı; değer `~/.microsoft/usersecrets/`
altında, repo dışında saklanır ve sadece Development ortamında okunur). İlk kurulumda bir kez:

```bash
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && dotnet user-secrets set "ConnectionStrings:BbysDb" "Server=localhost;Database=BbysDb;User Id=sa;Password=<SA_PAROLASI>;MultipleActiveResultSets=true;TrustServerCertificate=True" --project src/BBYS.Web'

# Kontrol:
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && dotnet user-secrets list --project src/BBYS.Web'
```

Bağlantı cümlesi tanımlı değilse uygulama açılışta bunu söyleyen bir hatayla durur.
Üretimde `ConnectionStrings__BbysDb` ortam değişkeni kullanılır
(`appsettings.json` boş bağlantı cümlesi bırakır — bkz. `docs/MIMARI.md`).

## Test kullanıcıları (AŞAMA 4'te seed edildi)

Uygulama ilk çalıştığında `Data/SeedData.cs` şu hesapları otomatik oluşturur
(idempotent — tekrar çalıştırmak yeni kayıt eklemez):

| E-posta | Şifre | Rol |
|---|---|---|
| admin@bbys.local | Admin123! | Admin |
| bilgiislem@bbys.local | BilgiIslem123! | BilgiIslem |
| personel@bbys.local | Personel123! | Personel |

**Sadece yerel geliştirme içindir.** Giriş sayfası: `/Hesap/Giris`.

## Sık kullanılan komutlar

Windows tarafından (PowerShell/terminal) çalıştırılabilir:

```bash
# Derleme
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && dotnet build'

# Yeni migration ekleme
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && dotnet ef migrations add <Ad> --project src/BBYS.Web --startup-project src/BBYS.Web -o Data/Migrations'

# Migration'ı veritabanına uygulama
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && dotnet ef database update --project src/BBYS.Web --startup-project src/BBYS.Web'

# Uygulamayı çalıştırma (Development ortamı için ASPNETCORE_ENVIRONMENT şart!)
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/BBYS.Web --urls http://0.0.0.0:5109'

# Birim testlerini çalıştırma (SQL Server gerekmez, InMemory kullanır)
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && dotnet test tests/BBYS.Tests/BBYS.Tests.csproj'
```

> **Dikkat:** `dotnet run --environment Development` bayrağı bu ortamda güvenilir
> çalışmıyor (argüman `dotnet run`'a değil uygulamaya iletilmiyor gibi görünüyor).
> Ortamı **`ASPNETCORE_ENVIRONMENT=Development` ortam değişkeni** ile ayarla —
> aksi halde `appsettings.Development.json` ve user-secrets (bağlantı cümlesi dahil) okunmaz ve
> uygulama veritabanına bağlanmaya çalıştığında çöker.

Uygulama çalışırken Windows tarayıcısından **`http://localhost:5109`** adresine
girmek yeterlidir — WSL2, dinlenen portları Windows'a otomatik yönlendirir
(localhost forwarding).

SQL Server servisini kontrol etmek için:
```bash
wsl -d Ubuntu -u root -- bash -lc "systemctl status mssql-server --no-pager"
wsl -d Ubuntu -u root -- bash -lc "systemctl restart mssql-server"
```

## "EPERM: operation not permitted" hatası dosya düzenlerken (sorun giderme)

`wsl -d Ubuntu -u root -- ...` ile bir komut çalıştırdıktan sonra, `\\wsl.localhost\Ubuntu\...`
üzerinden **yeni oluşturulan** dosyalar bazen yanlışlıkla `root` kullanıcısına ait
kalabiliyor (Windows'un WSL paylaşımı ile ilgili bir tuhaflık). Bu durumda o dosyaları
normal kullanıcıyla düzenlemek "EPERM" hatası verir. Çözüm:
```bash
wsl -d Ubuntu -u root -- bash -lc "chown -R hamo_21:hamo_21 /home/hamo_21/BBYS"
```
Bunu önlemek için: `-u root` sadece gerçekten root gerektiren komutlar için
kullanılmalı (apt, systemctl, sqlservr kurulumu gibi); günlük dosya düzenleme ve
`dotnet` komutları için her zaman `-d Ubuntu` (root olmadan) kullanılmalı.

## liblber kütüphanesi eksilirse (sorun giderme)

Eğer bir `apt upgrade` sonrası SQL Server şu hatayla başlamazsa:
```
error while loading shared libraries: liblber-2.5.so.0: cannot open shared object file
```
şu adımlarla düzeltilir (Ubuntu 22.04 deposundan uyumlu sürüm indirilir):
```bash
wsl -d Ubuntu -u root -- bash -lc '
cd /tmp
curl -fsSL -o libldap-2.5-0.deb "http://security.ubuntu.com/ubuntu/pool/main/o/openldap/libldap-2.5-0_2.5.16+dfsg-0ubuntu0.22.04.2_amd64.deb"
dpkg-deb -x libldap-2.5-0.deb extracted
cp extracted/usr/lib/x86_64-linux-gnu/liblber-2.5.so.0.1.11 /usr/lib/x86_64-linux-gnu/
cp extracted/usr/lib/x86_64-linux-gnu/libldap-2.5.so.0.1.11 /usr/lib/x86_64-linux-gnu/
ln -sf liblber-2.5.so.0.1.11 /usr/lib/x86_64-linux-gnu/liblber-2.5.so.0
ln -sf libldap-2.5.so.0.1.11 /usr/lib/x86_64-linux-gnu/libldap-2.5.so.0
ldconfig
systemctl restart mssql-server
'
```
