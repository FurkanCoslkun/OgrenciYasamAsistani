using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using System.Globalization;

namespace OgrenciYasamAsistani;

internal record HesapSatiri(int FinansHesabiId, string HesapAdi, string HesapTuru,
    decimal BaslangicBakiyesi, decimal Gelir, decimal Gider, decimal GelenTransfer, decimal GidenTransfer, decimal Bakiye);
internal record KategoriSatiri(int GelirGiderKategoriId, string KategoriAdi, string IslemTuru, bool Hazir = false)
{
    public string Kapsam => Hazir ? "Hazır" : "Kişisel";
    public string Secenek => $"{IslemTuru} · {KategoriAdi}";
}
internal record IslemSatiri(int GelirGiderIslemiId, int FinansHesabiId, string HesapAdi, int GelirGiderKategoriId,
    string KategoriAdi, string IslemTuru, decimal Tutar, DateOnly Tarih, string? Aciklama);
internal record TransferSatiri(int HesapTransferiId, int KaynakHesapId, string Kaynak, int HedefHesapId,
    string Hedef, decimal Tutar, DateOnly Tarih, string? Aciklama);
internal record FinansOzeti(decimal ToplamBakiye, decimal GunlukGider, decimal AylikGelir, decimal AylikGider,
    List<ButceSatiri> Butceler, List<BirikimSatiri> Birikimler);

internal record ButceSatiri(int ButceId, int? GelirGiderKategoriId, string Kapsam, int Yil, int Ay,
    decimal LimitTutar, decimal Harcanan, decimal Kalan, decimal Yuzde)
{
    public string Durum => Kalan < 0 ? "Limit aşıldı" : Kalan == 0 ? "Limit doldu"
        : Yuzde >= 80 ? "Limite yakın" : "Limit içinde";
    public string Ozet => Kalan < 0 ? $"{Kapsam} · {FinansAlanlari.TL(-Kalan)} aşıldı (%{Yuzde:0.##})"
        : $"{Kapsam} · {FinansAlanlari.TL(Kalan)} kaldı (%{Yuzde:0.##} kullanıldı)";
}

internal record BirikimSatiri(int BirikimHedefiId, string HedefAdi, decimal HedefTutar, int FinansHesabiId,
    string HesapAdi, decimal Biriken, DateOnly? HedefTarihi, decimal Kalan, decimal Yuzde)
{
    public string Durum => Kalan == 0 ? "Tamamlandı" :
        HedefTarihi < DateOnly.FromDateTime(DateTime.Today) ? "Tarih geçti" : "Sürüyor";
    public string Ozet => $"Birikim · {HedefAdi} · %{Yuzde:0.##} · {Durum}";
}

internal static class FinansAlanlari
{
    public static string TL(decimal tutar) => tutar.ToString("N2", CultureInfo.GetCultureInfo("tr-TR")) + " TL";

    public static ComboBoxEdit Tur(params string[] secenekler)
    {
        var kutu = new ComboBoxEdit();
        kutu.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        kutu.Properties.Items.AddRange(secenekler);
        kutu.SelectedIndex = 0;
        return kutu;
    }

    public static TextEdit Metin(int uzunluk)
    {
        var kutu = new TextEdit();
        kutu.Properties.MaxLength = uzunluk;
        return kutu;
    }

    public static SpinEdit Para(bool bakiye = false)
    {
        var kutu = new SpinEdit();
        kutu.Properties.MaxValue = 9999999999999999.99m;
        kutu.Properties.MinValue = bakiye ? -kutu.Properties.MaxValue : 0;
        kutu.Properties.Mask.EditMask = "n2";
        kutu.Properties.Mask.UseMaskAsDisplayFormat = true;
        kutu.Value = 0;
        return kutu;
    }

    public static LookUpEdit Secim(string kimlik, string ad, string bosMetin)
    {
        var kutu = new LookUpEdit();
        kutu.Properties.ValueMember = kimlik;
        kutu.Properties.DisplayMember = ad;
        kutu.Properties.Columns.Add(new LookUpColumnInfo(ad, "Seçim"));
        kutu.Properties.ShowHeader = kutu.Properties.ShowFooter = false;
        kutu.Properties.NullText = bosMetin;
        return kutu;
    }

    public static LookUpEdit Hesap() => Secim(nameof(HesapSatiri.FinansHesabiId), nameof(HesapSatiri.HesapAdi), "Hesap seç");
    public static LookUpEdit Kategori() => Secim(nameof(KategoriSatiri.GelirGiderKategoriId), nameof(KategoriSatiri.Secenek), "Kategori seç");

    public static void Doldur<T>(LookUpEdit kutu, List<T> liste, Func<T, int> kimlik)
    {
        var onceki = kutu.EditValue;
        kutu.Properties.DataSource = liste;
        kutu.EditValue = liste.Any(x => Equals(kimlik(x), onceki)) ? onceki : null;
    }
}

// Listede filtrelenen hesap ile yeni işlemde seçilen hesap birbirinden bağımsızdır.
internal sealed class HareketFiltresi
{
    private readonly LookUpEdit hesap = FinansAlanlari.Hesap();
    private readonly LookUpEdit kategori = FinansAlanlari.Kategori();
    private readonly DateTimePicker ilk = new() { Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
    private readonly DateTimePicker son = new() { Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };

    public Control Satir(Func<Task> yenile, bool kategorili)
    {
        hesap.Properties.NullText = "Tümü";
        kategori.Properties.NullText = "Tümü";
        var uygula = new SimpleButton { Text = "Filtrele", Name = "btnFiltrele" };
        var temizle = new SimpleButton { Text = "Temizle", Name = "btnTemizle" };
        uygula.Click += async (_, _) => await yenile();
        temizle.Click += async (_, _) =>
        {
            hesap.EditValue = kategori.EditValue = null;
            ilk.Checked = son.Checked = false;
            await yenile();
        };
        var alanlar = new List<(string, Control, int)> { ("Hesap filtresi", hesap, 23) };
        if (kategorili) alanlar.Add(("Kategori filtresi", kategori, 24));
        alanlar.AddRange([("Başlangıç", ilk, 18), ("Bitiş", son, 18), ("", uygula, 11), ("", temizle, 12)]);
        return FinansPaneli.Satir(alanlar.ToArray());
    }

    public void Doldur(List<HesapSatiri> hesaplar, List<KategoriSatiri>? kategoriler = null)
    {
        FinansAlanlari.Doldur(hesap, hesaplar, h => h.FinansHesabiId);
        if (kategoriler != null) FinansAlanlari.Doldur(kategori, kategoriler, k => k.GelirGiderKategoriId);
    }

    public string Sorgu()
    {
        if (ilk.Checked && son.Checked && ilk.Value.Date > son.Value.Date)
            throw new ArgumentException("Başlangıç tarihi bitişten sonra olamaz.");
        var alanlar = new List<string>();
        if (hesap.EditValue is int h) alanlar.Add($"hesapId={h}");
        if (kategori.EditValue is int k) alanlar.Add($"kategoriId={k}");
        if (ilk.Checked) alanlar.Add($"baslangic={ilk.Value:yyyy-MM-dd}");
        if (son.Checked) alanlar.Add($"bitis={son.Value:yyyy-MM-dd}");
        return alanlar.Count == 0 ? "" : "?" + string.Join("&", alanlar);
    }
}
