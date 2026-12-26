using DevExpress.XtraEditors;
using static OgrenciYasamAsistani.FinansAlanlari;

namespace OgrenciYasamAsistani;

public class FrmButceler : Form
{
    private readonly DateTimePicker donem = new()
    {
        Format = DateTimePickerFormat.Custom, CustomFormat = "MMMM yyyy", ShowUpDown = true,
        Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
    };
    private readonly LookUpEdit kapsam = Secim(nameof(KategoriSatiri.GelirGiderKategoriId),
        nameof(KategoriSatiri.KategoriAdi), "Kapsam seç");
    private readonly SpinEdit limit = Para();

    public FrmButceler()
    {
        var liste = new FinansListesi<ButceSatiri>(this, "api/finans/butceler", b => b.ButceId,
            b => $"{b.Ay:00}/{b.Yil} · {b.Kapsam} · {TL(b.LimitTutar)}")
        {
            SecenekleriYukle = KapsamlariYukle,
            Filtre = () => $"?yil={donem.Value.Year}&ay={donem.Value.Month}",
            Ozet = satirlar =>
            {
                var genel = satirlar.FirstOrDefault(b => b.GelirGiderKategoriId == null);
                int uyari = satirlar.Count(b => b.Yuzde >= 80);
                return (genel?.Ozet ?? "Bu ay için genel bütçe belirlenmedi.") +
                    (uyari == 0 ? "" : $"    ·    {uyari} limitte kullanım %80 veya üstü");
            },
            Veri = () =>
            {
                if (kapsam.EditValue is not int secim) throw new ArgumentException("Bir bütçe kapsamı seç.");
                if (limit.Value <= 0) throw new ArgumentException("Sıfırdan büyük bir limit gir.");
                // Genel bütçenin ekrandaki 0 değeri API'ye boş kategori olarak gönderilir.
                int? kategoriId = secim == 0 ? null : secim;
                return new { GelirGiderKategoriId = kategoriId, Yil = donem.Value.Year,
                    Ay = donem.Value.Month, LimitTutar = limit.Value };
            },
            Duzenle = b =>
            {
                donem.Enabled = false;
                kapsam.EditValue = b.GelirGiderKategoriId ?? 0;
                limit.Value = b.LimitTutar;
            },
            Temizle = () => { donem.Enabled = true; kapsam.EditValue = 0; limit.Value = 0; }
        };
        liste.Sutun(nameof(ButceSatiri.Kapsam), "Kapsam", 145);
        liste.Sutun(nameof(ButceSatiri.LimitTutar), "Limit", 108);
        liste.Sutun(nameof(ButceSatiri.Harcanan), "Harcanan", 108);
        liste.Sutun(nameof(ButceSatiri.Kalan), "Kalan", 108);
        liste.IlerlemeSutunu("Kullanım", butce: true);
        liste.Sutun(nameof(ButceSatiri.Durum), "Durum", 105);
        liste.Kur("Bütçeler", [FinansPaneli.Satir(("Ay ve yıl", donem, 27),
            ("Genel bütçe veya gider kategorisi", kapsam, 45), ("Harcama limiti (TL)", limit, 28))]);
        donem.ValueChanged += async (_, _) => { if (Visible && Enabled) await liste.Yenile(); };
    }

    private async Task KapsamlariYukle()
    {
        var kategoriler = await OkulApi.Liste<KategoriSatiri>("api/finans/kategoriler");
        if (IsDisposed) return;
        var giderler = kategoriler.Where(k => k.IslemTuru == "Gider").ToList();
        giderler.Insert(0, new KategoriSatiri(0, "Genel bütçe", "Gider"));
        bool ilkAcilis = kapsam.Properties.DataSource == null;
        Doldur(kapsam, giderler, k => k.GelirGiderKategoriId);
        if (ilkAcilis) kapsam.EditValue = 0;
    }
}
