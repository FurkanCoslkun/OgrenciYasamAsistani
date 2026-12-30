using DevExpress.XtraEditors;
using static OgrenciYasamAsistani.FinansAlanlari;

namespace OgrenciYasamAsistani;

public class FrmGelirGider : Form
{
    private readonly LookUpEdit hesap = Hesap();
    private readonly LookUpEdit kategori = Kategori();
    private readonly DateTimePicker tarih = new() { Format = DateTimePickerFormat.Short };
    private readonly SpinEdit tutar = Para();
    private readonly TextEdit aciklama = Metin(250);
    private readonly HareketFiltresi filtre = new();

    public FrmGelirGider()
    {
        var liste = new FinansListesi<IslemSatiri>(this, "api/finans/islemler", i => i.GelirGiderIslemiId,
            i => $"{i.Tarih:dd.MM.yyyy} · {i.HesapAdi} · {i.KategoriAdi} · {TL(i.Tutar)}")
        {
            Filtre = filtre.Sorgu,
            SecenekleriYukle = Secenekler,
            Ozet = satirlar =>
            {
                decimal gelir = satirlar.Where(i => i.IslemTuru == "Gelir").Sum(i => i.Tutar);
                decimal gider = satirlar.Where(i => i.IslemTuru == "Gider").Sum(i => i.Tutar);
                return $"Listede   ·   Gelir   {TL(gelir)}      Gider   {TL(gider)}      Net   {TL(gelir - gider)}";
            },
            Veri = () =>
            {
                if (hesap.EditValue is not int h) throw new ArgumentException("Hesap seç. Henüz hesabın yoksa Hesaplarım'dan ekle.");
                if (kategori.EditValue is not int k) throw new ArgumentException("Gelir veya gider kategorisi seç.");
                if (tutar.Value <= 0) throw new ArgumentException("Sıfırdan büyük bir tutar gir.");
                if (tarih.Value.Date > DateTime.Today) throw new ArgumentException("İşlem için bugünü veya geçmiş bir tarihi seç.");
                return new { FinansHesabiId = h, GelirGiderKategoriId = k, Tarih = DateOnly.FromDateTime(tarih.Value),
                    Tutar = tutar.Value, Aciklama = aciklama.Text.Trim() };
            },
            Duzenle = i =>
            {
                hesap.EditValue = i.FinansHesabiId;
                kategori.EditValue = i.GelirGiderKategoriId;
                tarih.Value = i.Tarih.ToDateTime(TimeOnly.MinValue);
                tutar.Value = i.Tutar;
                aciklama.Text = i.Aciklama ?? "";
            },
            Temizle = () => { tarih.Value = DateTime.Today; tutar.Value = 0; aciklama.Text = ""; }
        };
        liste.Sutun(nameof(IslemSatiri.Tarih), "Tarih", 99);
        liste.Sutun(nameof(IslemSatiri.HesapAdi), "Hesap", 130);
        liste.Sutun(nameof(IslemSatiri.IslemTuru), "Tür", 75);
        liste.Sutun(nameof(IslemSatiri.KategoriAdi), "Kategori", 132);
        liste.Sutun(nameof(IslemSatiri.Tutar), "Tutar", 112);
        liste.Sutun(nameof(IslemSatiri.Aciklama), "Açıklama", 198);
        liste.Kur("Gelir ve Gider", [
            FinansPaneli.Satir(("Hesap", hesap, 26), ("Tür ve kategori", kategori, 34), ("Tarih", tarih, 19), ("Tutar (TL)", tutar, 21)),
            FinansPaneli.Satir(("Açıklama (isteğe bağlı)", aciklama, 100))
        ], filtre.Satir(liste.Yenile, true));
    }

    private async Task Secenekler()
    {
        var hesaplar = await OkulApi.Liste<HesapSatiri>("api/finans/hesaplar");
        var kategoriler = await OkulApi.Liste<KategoriSatiri>("api/finans/kategoriler");
        if (IsDisposed) return;
        Doldur(hesap, hesaplar, h => h.FinansHesabiId);
        Doldur(kategori, kategoriler, k => k.GelirGiderKategoriId);
        filtre.Doldur(hesaplar, kategoriler);
    }
}
