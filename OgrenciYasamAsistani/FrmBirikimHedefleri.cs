using DevExpress.XtraEditors;
using static OgrenciYasamAsistani.FinansAlanlari;

namespace OgrenciYasamAsistani;

public class FrmBirikimHedefleri : Form
{
    private readonly TextEdit ad = Metin(100);
    private readonly LookUpEdit hesap = Hesap();
    private readonly SpinEdit tutar = Para();
    private readonly DateTimePicker tarih = new()
        { Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };

    public FrmBirikimHedefleri()
    {
        var liste = new FinansListesi<BirikimSatiri>(this, "api/finans/birikimler", h => h.BirikimHedefiId,
            h => $"{h.HedefAdi} birikim hedefi")
        {
            SecenekleriYukle = async () =>
            {
                var hesaplar = await OkulApi.Liste<HesapSatiri>("api/finans/hesaplar");
                if (!IsDisposed) Doldur(hesap, hesaplar, h => h.FinansHesabiId);
            },
            Ozet = hedefler => $"{hedefler.Count(h => h.Kalan == 0)}/{hedefler.Count} hedef tamamlandı" +
                "    ·    Seçilen hesabın tüm bakiyesi bu hedefe sayılır.",
            Veri = () =>
            {
                if (string.IsNullOrWhiteSpace(ad.Text)) throw new ArgumentException("Hedef adını gir.");
                if (hesap.EditValue is not int id) throw new ArgumentException("Hesap seç veya Hesaplarım sayfasından bir hesap ekle.");
                if (tutar.Value <= 0) throw new ArgumentException("Sıfırdan büyük bir hedef tutarı gir.");
                DateOnly? gun = tarih.Checked ? DateOnly.FromDateTime(tarih.Value) : null;
                return new { HedefAdi = ad.Text.Trim(), HedefTutar = tutar.Value, FinansHesabiId = id, HedefTarihi = gun };
            },
            Duzenle = h =>
            {
                ad.Text = h.HedefAdi;
                hesap.EditValue = h.FinansHesabiId;
                tutar.Value = h.HedefTutar;
                tarih.Value = h.HedefTarihi?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today;
                tarih.Checked = h.HedefTarihi.HasValue;
            },
            Temizle = () =>
            {
                ad.Text = "";
                hesap.EditValue = null;
                tutar.Value = 0;
                tarih.Value = DateTime.Today;
                tarih.Checked = false;
            }
        };
        liste.Sutun(nameof(BirikimSatiri.HedefAdi), "Hedef", 122);
        liste.Sutun(nameof(BirikimSatiri.HesapAdi), "Hesap", 110);
        liste.Sutun(nameof(BirikimSatiri.HedefTutar), "Hedef tutar", 105);
        liste.Sutun(nameof(BirikimSatiri.Biriken), "Biriken", 100);
        liste.Sutun(nameof(BirikimSatiri.Kalan), "Kalan", 100);
        liste.IlerlemeSutunu("İlerleme", butce: false);
        liste.Sutun(nameof(BirikimSatiri.HedefTarihi), "Hedef tarihi", 96);
        liste.Sutun(nameof(BirikimSatiri.Durum), "Durum", 95);
        liste.Kur("Birikim Hedefleri", [FinansPaneli.Satir(("Hedef adı", ad, 26), ("Birikim hesabı", hesap, 28),
            ("Hedef tutar (TL)", tutar, 22), ("Tarih (isteğe bağlı)", tarih, 24))]);
    }
}
