# Models/Entities

Veritabanı tablolarını temsil eden sınıflar (EF Core entity'leri).

**AŞAMA 3**'te eklendi:

| Sınıf | Tablo | Açıklama |
|-------|-------|----------|
| `Kullanici` | `AspNetUsers` | `IdentityUser`'dan türer; Ad, Soyad, SicilNo, DepartmanId alanları eklenir |
| `Departman` | `Departmanlar` | Belediye birimleri |
| `Kategori` | `Kategoriler` | Arıza/talep kategorileri (Bilgisayar, Yazıcı, Ağ...) |
| `Talep` | `Talepler` | Ana kayıt: arıza / talep / şikayet |
| `TalepHareketi` | `TalepHareketleri` | Kaydın not ve durum geçmişi (kronolojik) |

Kurallar:
- Her entity'nin `Id` birincil anahtarı olur (Kullanici hariç — string GUID).
- İlişkiler ve index'ler `BbysDbContext.OnModelCreating` içinde Fluent API ile tanımlanır.
- İş kuralı içermez; sadece veri yapısı.
