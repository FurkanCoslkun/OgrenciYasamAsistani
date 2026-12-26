using DevExpress.XtraEditors;
using static OgrenciYasamAsistani.FinansAlanlari;

namespace OgrenciYasamAsistani;

public class FrmFinansHesaplari : Form
{
    private readonly TextEdit ad = Metin(80);
    private readonly ComboBoxEdit tur = Tur("Nakit", "Banka");
    private readonly SpinEdit acilis = Para(bakiye: true);

    public FrmFinansHesaplari()
    {
        var liste = new FinansListesi<HesapSatiri>(this, "api/finans/hesaplar", h => h.FinansHesabiId, h => h.HesapAdi)
        {
            Ozet = hesaplar => $"Toplam bakiye    {TL(hesaplar.Sum(h => h.Bakiye))}      ·      {hesaplar.Count} hesap",
            Veri = () =>
            {
                if (string.IsNullOrWhiteSpace(ad.Text)) throw new ArgumentException("Hesap adını gir.");
                return new { HesapAdi = ad.Text.Trim(), HesapTuru = tur.Text, BaslangicBakiyesi = acilis.Value };
            },
            Duzenle = h => { ad.Text = h.HesapAdi; tur.SelectedItem = h.HesapTuru; acilis.Value = h.BaslangicBakiyesi; },
            Temizle = () => { ad.Text = ""; tur.SelectedIndex = 0; acilis.Value = 0; }
        };
        liste.Sutun(nameof(HesapSatiri.HesapAdi), "Hesap", 145);
        liste.Sutun(nameof(HesapSatiri.HesapTuru), "Tür", 64);
        liste.Sutun(nameof(HesapSatiri.BaslangicBakiyesi), "Açılış", 103);
        liste.Sutun(nameof(HesapSatiri.Gelir), "Gelir", 95);
        liste.Sutun(nameof(HesapSatiri.Gider), "Gider", 95);
        liste.Sutun(nameof(HesapSatiri.GelenTransfer), "Gelen", 95);
        liste.Sutun(nameof(HesapSatiri.GidenTransfer), "Giden", 95);
        liste.Sutun(nameof(HesapSatiri.Bakiye), "Bakiye", 118);
        liste.Kur("Hesaplarım", [FinansPaneli.Satir(("Hesap adı", ad, 43), ("Tür", tur, 25),
            ("Başlangıç bakiyesi (TL)", acilis, 32))]);
    }
}
