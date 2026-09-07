using BBYS.Web.Models.Enums;
using BBYS.Web.Models.ViewModels.Talep;

namespace BBYS.Web.Services;

public interface ITalepService
{
    /// <summary>Yeni bir talep oluşturur, TalepNo üretir ve "Oluşturuldu" hareketini kaydeder. Yeni kaydın Id'sini döner.</summary>
    Task<int> OlusturAsync(string kullaniciId, int departmanId, TalepOlusturVM model);

    /// <summary>Kendi talebine not ekler. Kayıt başkasına aitse veya kapatılmışsa hata döner.</summary>
    Task<IslemSonucu> NotEkleAsync(int talepId, string kullaniciId, string not);

    /// <summary>Bilgi İşlem personeli kaydı kendi üzerine alır (Yeni ise Kontrol Ediliyor'a geçer).</summary>
    Task<IslemSonucu> UzerineAlAsync(int talepId, string bilgiIslemKullaniciId);

    /// <summary>Durumu, izinli geçiş kurallarına göre değiştirir. Geçersiz geçiş hata döner.</summary>
    Task<IslemSonucu> DurumDegistirAsync(int talepId, string kullaniciId, TalepDurumu yeniDurum, string? aciklama);

    /// <summary>Çözüm açıklamasını girer ve kaydı Çözüldü durumuna taşır.</summary>
    Task<IslemSonucu> CozumGirAsync(int talepId, string kullaniciId, string cozumAciklamasi);

    /// <summary>Bilgi İşlem personelinin (sahibi olmasa da) bir kayda genel not eklemesi.</summary>
    Task<IslemSonucu> DestekNotEkleAsync(int talepId, string kullaniciId, string not);
}
