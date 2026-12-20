using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using DevExpress.XtraEditors;

namespace OgrenciYasamAsistani
{
    public partial class FrmGorevlerim : Form
    {
        private CancellationTokenSource? yukleme;

        public FrmGorevlerim()
        {
            InitializeComponent();
            lstGorevler.DisplayMember = nameof(HaftalikGorevSatiri.Ozet);
            GorevDugmeleri.Bagla(lstGorevler, btnGorevDurumu, btnDuzenle, btnSil,
                lblDurum, GorevleriYukleAsync);

            btnGecikenler.CheckedChanged += FiltreDegisti;
            btnBugun.CheckedChanged += FiltreDegisti;
            btnYaklasanlar.CheckedChanged += FiltreDegisti;
            btnYenile.Click += async (_, _) => await GorevleriYukleAsync();
            VisibleChanged += async (_, _) =>
            {
                if (Visible)
                    await GorevleriYukleAsync();
                else
                    yukleme?.Cancel();
            };
            Disposed += (_, _) => yukleme?.Cancel();
        }

        private async void FiltreDegisti(object? sender, EventArgs e)
        {
            // Aynı grupta bir düğme kapanırken diğeri açılır. Sadece açılan için sorgu göndeririz.
            if (sender is CheckButton { Checked: true } && Visible)
                await GorevleriYukleAsync();
        }

        private async Task GorevleriYukleAsync()
        {
            // Kullanıcı filtre değiştirirse önceki isteğin geç gelen yanıtını göstermeyiz.
            yukleme?.Cancel();
            using var istek = new CancellationTokenSource();
            yukleme = istek;
            lstGorevler.DataSource = null;
            btnYenile.Enabled = false;
            lblDurum.Text = "Görevler yükleniyor…";

            string filtre = btnGecikenler.Checked ? "gecikenler" : btnYaklasanlar.Checked ? "yaklasanlar" : "bugun";
            lblAciklama.Text = filtre switch
            {
                "gecikenler" => "Bugünden önceki tamamlanmamış görevler",
                "yaklasanlar" => "Yarından itibaren 7 gün içinde bekleyen görevler",
                _ => "Bugünün görevleri"
            };

            try
            {
                var gorevler = await ApiBaglantisi.Istemci.GetFromJsonAsync<List<HaftalikGorevSatiri>>(
                    $"api/gorevler/liste?filtre={filtre}", istek.Token);
                if (IsDisposed || istek.IsCancellationRequested) return;
                if (gorevler is null) throw new JsonException("Görev listesi alınamadı.");

                lstGorevler.DataSource = gorevler;
                lblDurum.Text = gorevler.Count == 0 ? "Bu filtrede görev yok."
                    : filtre == "bugun" ? $"{gorevler.Count} görevden {gorevler.Count(g => g.TamamlandiMi)} tanesi tamamlandı."
                    : $"{gorevler.Count} görev bekliyor.";
            }
            catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
            {
                if (!IsDisposed && !istek.IsCancellationRequested)
                    lblDurum.Text = "Görevler yüklenemedi. API'yi kontrol edip Yenile'ye bas.";
            }
            finally
            {
                if (yukleme == istek)
                {
                    yukleme = null;
                    if (!IsDisposed) btnYenile.Enabled = true;
                }
            }
        }
    }
}
