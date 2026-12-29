using DevExpress.XtraEditors;
using static OgrenciYasamAsistani.FinansAlanlari;

namespace OgrenciYasamAsistani;

public class FrmKategoriler : Form
{
    private readonly TextEdit ad = Metin(60);
    private readonly ComboBoxEdit tur = Tur("Gelir", "Gider");

    public FrmKategoriler()
    {
        var liste = new FinansListesi<KategoriSatiri>(this, "api/finans/kategoriler", k => k.GelirGiderKategoriId, k => k.Secenek)
        {
            Ozet = satirlar => $"{satirlar.Count(k => k.IslemTuru == "Gelir")} gelir kategorisi    ·    " +
                $"{satirlar.Count(k => k.IslemTuru == "Gider")} gider kategorisi",
            Veri = () =>
            {
                if (string.IsNullOrWhiteSpace(ad.Text)) throw new ArgumentException("Kategori adını gir.");
                return new { KategoriAdi = ad.Text.Trim(), IslemTuru = tur.Text };
            },
            Degistirilebilir = k => !k.Hazir,
            Duzenle = k => { ad.Text = k.KategoriAdi; tur.SelectedItem = k.IslemTuru; },
            Temizle = () => ad.Text = ""
        };
        liste.Sutun(nameof(KategoriSatiri.KategoriAdi), "Kategori", 320);
        liste.Sutun(nameof(KategoriSatiri.IslemTuru), "İşlem türü", 180);
        liste.Sutun(nameof(KategoriSatiri.Kapsam), "Kapsam", 180);
        liste.Kur("Kategoriler", [FinansPaneli.Satir(("Kategori adı", ad, 65), ("İşlem türü", tur, 35))]);
    }
}
