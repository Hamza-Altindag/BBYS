# Data

Veritabanı erişim katmanı (Entity Framework Core).

Planlanan içerik:

| Dosya | Aşama | Görevi |
|-------|-------|--------|
| `BbysDbContext.cs` | ✅ AŞAMA 2-3 | `IdentityDbContext<Kullanici>`, tüm `DbSet`'ler, ilişki/index yapılandırması (`OnModelCreating`) |
| `Migrations/` | ✅ AŞAMA 2-3 | `IlkKurulum` (boş), `VeritabaniModelleri` (tüm tablolar) — uygulandı |
| `SeedData.cs` | ✅ AŞAMA 4 | Roller (Personel, BilgiIslem, Admin), 5 departman, 10 kategori, 3 test kullanıcısı (bkz. `docs/GELISTIRME-ORTAMI.md`) |

Bağlantı cümlesi (`ConnectionStrings:BbysDb`) repoda tutulmaz: geliştirmede
`dotnet user-secrets`, üretimde `ConnectionStrings__BbysDb` ortam değişkeni ile verilir. Geliştirme ortamı WSL2 (Ubuntu) içinde
çalışan bir SQL Server 2022 örneğini kullanır (bkz. [../../../docs/GELISTIRME-ORTAMI.md](../../../docs/GELISTIRME-ORTAMI.md)).

Komutlar (Windows'tan, proje artık `~/BBYS` WSL yolunda):
```bash
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && dotnet ef migrations add <Ad> --project src/BBYS.Web --startup-project src/BBYS.Web -o Data/Migrations'
wsl -d Ubuntu -- bash -lc 'cd ~/BBYS && dotnet ef database update --project src/BBYS.Web --startup-project src/BBYS.Web'
```
