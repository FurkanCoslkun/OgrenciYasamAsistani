using DevExpress.XtraEditors;
using static OgrenciYasamAsistani.FinansAlanlari;

namespace OgrenciYasamAsistani;

public class FrmHesapTransferleri : Form
{
    private readonly LookUpEdit kaynak = Hesap();
    private readonly LookUpEdit hedef = Hesap();
    private readonly DateTimePicker tarih = new() { Format = DateTimePickerFormat.Short };
    private readonly SpinEdit tutar = Para();
    private readonly TextEdit aciklama = Metin(250);
    private readonly HareketFiltresi filtre = new();

    public FrmHesapTransferleri()
    {
        var liste = new FinansListesi<TransferSatiri>(this, "api/finans/transferler", t => t.HesapTransferiId,
            t => $"{t.Tarih:dd.MM.yyyy} · {t.Kaynak} → {t.Hedef} · {TL(t.Tutar)}")
        {
            Filtre = filtre.Sorgu,
            SecenekleriYukle = Secenekler,
            Ozet = satirlar => $"Listelenen transferler   {TL(satirlar.Sum(t => t.Tutar))}     ·     Toplam bakiyen değişmez.",
            Veri = () =>
            {
                if (kaynak.EditValue is not int k || hedef.EditValue is not int h || k == h)
                    throw new ArgumentException("İki farklı hesap seç. Hesapları Hesaplarım ekranından ekleyebilirsin.");
                if (tutar.Value <= 0) throw new ArgumentException("Sıfırdan büyük bir tutar gir.");
                if (tarih.Value.Date > DateTime.Today) throw new ArgumentException("Transfer için bugünü veya geçmiş bir tarihi seç.");
                return new { KaynakHesapId = k, HedefHesapId = h, Tarih = DateOnly.FromDateTime(tarih.Value),
                    Tutar = tutar.Value, Aciklama = aciklama.Text.Trim() };
            },
            Duzenle = t =>
            {
                kaynak.EditValue = t.KaynakHesapId;
                hedef.EditValue = t.HedefHesapId;
                tarih.Value = t.Tarih.ToDateTime(TimeOnly.MinValue);
                tutar.Value = t.Tutar;
                aciklama.Text = t.Aciklama ?? "";
            },
            Temizle = () => { tarih.Value = DateTime.Today; tutar.Value = 0; aciklama.Text = ""; }
        };
        liste.Sutun(nameof(TransferSatiri.Tarih), "Tarih", 104);
        liste.Sutun(nameof(TransferSatiri.Kaynak), "Kaynak hesap", 150);
        liste.Sutun(nameof(TransferSatiri.Hedef), "Hedef hesap", 150);
        liste.Sutun(nameof(TransferSatiri.Tutar), "Tutar", 124);
        liste.Sutun(nameof(TransferSatiri.Aciklama), "Açıklama", 222);
        liste.Kur("Hesaplar Arası Transfer", [
            FinansPaneli.Satir(("Kaynak hesap", kaynak, 30), ("Hedef hesap", hedef, 30), ("Tarih", tarih, 19), ("Tutar (TL)", tutar, 21)),
            FinansPaneli.Satir(("Açıklama (isteğe bağlı)", aciklama, 100))
        ], filtre.Satir(liste.Yenile, false));
    }

    private async Task Secenekler()
    {
        var hesaplar = await OkulApi.Liste<HesapSatiri>("api/finans/hesaplar");
        if (IsDisposed) return;
        Doldur(kaynak, hesaplar, h => h.FinansHesabiId);
        Doldur(hedef, hesaplar, h => h.FinansHesabiId);
        filtre.Doldur(hesaplar);
    }
}
