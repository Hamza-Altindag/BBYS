namespace BBYS.Web.Models.ViewModels.Panel;

/// <summary>Bilgi İşlem panelinin özet sayaçları.</summary>
public class PanelOzetVM
{
    public int Toplam { get; set; }
    public int Yeni { get; set; }
    public int KontrolEdiliyor { get; set; }
    public int UzerindeCalisiliyor { get; set; }
    public int Beklemede { get; set; }
    public int Cozuldu { get; set; }
    public int Kapatildi { get; set; }

    /// <summary>Öncelik Yüksek veya Kritik olan, henüz kapatılmamış kayıt sayısı.</summary>
    public int AcikYuksekKritikSayisi { get; set; }
}
