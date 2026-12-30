using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace OgrenciYasamAsistani
{
    public partial class FrmAnaSayfa : Form
    {
        private CancellationTokenSource? yukleme;

        public FrmAnaSayfa()
        {
            InitializeComponent();
            YerlesimiHazirla();
            DersTablosunuHazirla();
            lstBugunkuGorevler.DisplayMember = nameof(HaftalikGorevSatiri.GunlukOzet);
            GorevDugmeleri.Bagla(lstBugunkuGorevler, btnGorevDurumu, btnDuzenle, btnSil,
                lblGorevOzeti, BugunkuGorevleriYukleAsync);
            btnYenile.Click += async (_, _) => await GunuYenileAsync();
            saat.Tick += async (_, _) =>
            {
                // Gece yarısında hem görevler hem de haftanın günü değişir.
                if (gosterilenGun != DateTime.Today) await GunuYenileAsync();
                else SaatleriGuncelle(TimeOnly.FromDateTime(DateTime.Now));
            };
            VisibleChanged += async (_, _) =>
            {
                // Sayfaya her dönüşte takvimdeki son değişiklikleri alır.
                saat.Enabled = Visible;
                if (Visible) await GunuYenileAsync();
                else YuklemeleriDurdur();
            };
            Disposed += (_, _) =>
            {
                saat.Dispose();
                YuklemeleriDurdur();
            };
        }

        private async Task BugunkuGorevleriYukleAsync()
        {
            yukleme?.Cancel();
            using var istek = new CancellationTokenSource();
            yukleme = istek;

            // Aynı tarihi ekranda Türkçe, API isteğinde yıl-ay-gün biçiminde kullanır.
            var bugun = DateTime.Today;
            lblTarih.Text = bugun.ToString("d MMMM yyyy dddd", CultureInfo.GetCultureInfo("tr-TR"));
            string tarih = bugun.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            lstBugunkuGorevler.DataSource = null;
            lblGorevOzeti.Text = "Görevler yükleniyor…";
            gorevSayisi.Text = "—";
            gorevDetay.Text = "";
            gorevCubugu.Goster(0, 0);

            try
            {
                var gorevler = await ApiBaglantisi.Istemci.GetFromJsonAsync<List<HaftalikGorevSatiri>>(
                    $"api/gorevler/gunluk?tarih={tarih}", istek.Token);

                // Eski bir istek geç dönerse yeni listeyi değiştirmesin.
                if (IsDisposed || istek.IsCancellationRequested) return;
                if (gorevler is null) throw new JsonException("Görev listesi alınamadı.");

                lstBugunkuGorevler.DataSource = gorevler;
                int tamamlanan = gorevler.Count(g => g.TamamlandiMi);
                gorevSayisi.Text = $"{tamamlanan} / {gorevler.Count}";
                gorevDetay.Text = gorevler.Count == 0 ? "Bugün görev yok" : "Tamamlanan / toplam";
                gorevCubugu.Goster(tamamlanan, gorevler.Count);
                lblGorevOzeti.Text = gorevler.Count == 0
                    ? "Bugün için görevin yok."
                    : $"{gorevler.Count - tamamlanan} bekleyen   ·   {tamamlanan} tamamlanan görev";
            }
            catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
            {
                if (!IsDisposed && !istek.IsCancellationRequested)
                    lblGorevOzeti.Text = "Görevler yüklenemedi. Tekrar denemek için Ana Sayfa’yı yeniden aç.";
            }
            finally
            {
                if (yukleme == istek)
                    yukleme = null;
            }
        }
    }
}
