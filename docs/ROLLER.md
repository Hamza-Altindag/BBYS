# Kullanıcı Rolleri ve Yetkiler

Her personel kendi e-posta ve şifresiyle giriş yapar. Yetkiler role göre belirlenir.

## Roller

| Rol | Kimler | Amaç |
|-----|--------|------|
| `Personel` | Belediye memurları / tüm personel | Arıza/talep açmak ve takip etmek |
| `BilgiIslem` | Bilgi İşlem birimi personeli | Kayıtları yönetmek ve sonuçlandırmak |
| `Admin` | Bilgi İşlem yöneticisi | Kullanıcı, departman ve kategori yönetimi |

## Yetki Matrisi

| İşlem | Personel | BilgiIslem | Admin |
|-------|:--:|:--:|:--:|
| Giriş / çıkış / kendi profili | ✔ | ✔ | ✔ |
| Yeni talep oluşturma | ✔ | ✔ | ✔ |
| **Sadece kendi** taleplerini listeleme / görüntüleme | ✔ | – | – |
| Tüm talepleri listeleme + arama / filtre | – | ✔ | ✔ |
| Talep detayı, durum, çözüm görme | kendi | tümü | tümü |
| Kendi açık talebine not ekleme | ✔ | ✔ | ✔ |
| Talebi üzerine alma (kendine atama) | – | ✔ | ✔ |
| Başka Bilgi İşlem personeline atama | – | ✔ | ✔ |
| Durum değiştirme (kurallı geçiş) | – | ✔ | ✔ |
| Çözüm açıklaması girme | – | ✔ | ✔ |
| "Çözüldü" kaydı Kapatma / Yeniden Açma | kendi talebi | ✔ | ✔ |
| Bilgi İşlem paneli (dashboard) | – | ✔ | ✔ |
| Kullanıcı ekleme, rol atama, aktif/pasif | – | – | ✔ |
| Departman / Kategori ekle-düzenle | – | – | ✔ |

## Uygulama Notları

- Erişim, controller/action üzerinde `[Authorize(Roles = "...")]` ile kısıtlanır.
- Ek olarak servis katmanında **sahiplik kontrolü** yapılır: bir personel
  `OlusturanKullaniciId` kendi id'si olmayan bir kaydı açamaz — sadece menüyü gizlemek yeterli değildir.
- Giriş yapmamış kullanıcı korumalı bir sayfaya giderse giriş ekranına yönlendirilir.
- Pasif (`AktifMi = false`) kullanıcı giriş yapamaz.
