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
            lstBugunkuGorevler.DisplayMember = nameof(HaftalikGorevSatiri.Ozet);
            GorevDugmeleri.Bagla(lstBugunkuGorevler, btnGorevDurumu, btnDuzenle, btnSil,
                lblGorevOzeti, BugunkuGorevleriYukleAsync);
            VisibleChanged += async (_, _) =>
            {
                // Sayfaya her dönüşte takvimdeki son değişiklikleri alır.
                if (Visible)
                    await BugunkuGorevleriYukleAsync();
                else
                    yukleme?.Cancel();
            };
            Disposed += (_, _) => yukleme?.Cancel();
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

            try
            {
                var gorevler = await ApiBaglantisi.Istemci.GetFromJsonAsync<List<HaftalikGorevSatiri>>(
                    $"api/gorevler/gunluk?tarih={tarih}", istek.Token);

                // Eski bir istek geç dönerse yeni listeyi değiştirmesin.
                if (IsDisposed || istek.IsCancellationRequested) return;
                if (gorevler is null) throw new JsonException("Görev listesi alınamadı.");

                lstBugunkuGorevler.DataSource = gorevler;
                int tamamlanan = gorevler.Count(g => g.TamamlandiMi);
                lblGorevOzeti.Text = gorevler.Count == 0
                    ? "Bugün için görevin yok."
                    : $"{gorevler.Count} görevden {tamamlanan} tanesi tamamlandı.";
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
