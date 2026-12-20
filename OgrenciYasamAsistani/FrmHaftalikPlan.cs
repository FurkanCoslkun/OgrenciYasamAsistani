using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace OgrenciYasamAsistani
{
    public partial class FrmHaftalikPlan : Form
    {
        private DateOnly pazartesi;
        private CancellationTokenSource? yukleme;
        private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

        public FrmHaftalikPlan()
        {
            InitializeComponent(); // Tasarım dosyasındaki kontrolleri oluşturur.
            var bugun = DateOnly.FromDateTime(DateTime.Today);
            pazartesi = bugun.AddDays(-(((int)bugun.DayOfWeek + 6) % 7));
            lstHaftalikGorevler.DisplayMember = nameof(HaftalikGorevSatiri.Ozet);
            GorevDugmeleri.Bagla(lstHaftalikGorevler, btnGorevDurumu, btnDuzenle, btnSil,
                lblDurum, GorevleriYukleAsync);
            btnOncekiHafta.Click += async (_, _) => await HaftaDegistirAsync(-7);
            btnSonrakiHafta.Click += async (_, _) => await HaftaDegistirAsync(7);
            btnYenile.Click += async (_, _) => await GorevleriYukleAsync();
            VisibleChanged += async (_, _) =>
            {
                if (Visible)
                    await GorevleriYukleAsync(); // Takvimden dönünce güncel kayıtları getirir.
                else
                    yukleme?.Cancel();
            };
            Disposed += (_, _) => yukleme?.Cancel();
        }

        private async Task HaftaDegistirAsync(int gun)
        {
            pazartesi = pazartesi.AddDays(gun);
            await GorevleriYukleAsync();
        }

        private async Task GorevleriYukleAsync()
        {
            yukleme?.Cancel();
            using var istek = new CancellationTokenSource();
            yukleme = istek;
            lblHafta.Text = $"{pazartesi.ToString("d MMMM yyyy", Turkce)} – {pazartesi.AddDays(6).ToString("d MMMM yyyy", Turkce)}";
            lstHaftalikGorevler.DataSource = null; // Önceki haftanın kayıtları ekranda kalmasın.
            lblDurum.Text = "Görevler yükleniyor…";
            btnOncekiHafta.Enabled = btnSonrakiHafta.Enabled = btnYenile.Enabled = false;
            try
            {
                string tarih = pazartesi.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                var gorevler = await ApiBaglantisi.Istemci.GetFromJsonAsync<List<HaftalikGorevSatiri>>(
                    $"api/gorevler/haftalik?pazartesi={tarih}", istek.Token);
                if (IsDisposed || istek.IsCancellationRequested || yukleme != istek) return;
                if (gorevler is null) throw new JsonException("Görev listesi alınamadı.");
                lstHaftalikGorevler.DataSource = gorevler;
                lblDurum.Text = gorevler.Count == 0
                    ? "Bu hafta için görev yok. Takvimden görev ekleyebilirsin."
                    : $"Bu hafta {gorevler.Count} görev tarihi var.";
            }
            catch (OperationCanceledException) when (istek.IsCancellationRequested)
            {
                // Sayfa değiştiğinde eski isteğin sonucunu göstermeyiz.
            }
            catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
            {
                if (!IsDisposed && yukleme == istek)
                    lblDurum.Text = "Görevler yüklenemedi. API'yi kontrol edip Yenile'ye bas.";
            }
            finally
            {
                if (yukleme == istek)
                {
                    yukleme = null;
                    if (!IsDisposed)
                    {
                        btnOncekiHafta.Enabled = pazartesi.DayNumber >= 7;
                        btnSonrakiHafta.Enabled = pazartesi <= DateOnly.MaxValue.AddDays(-14);
                        btnYenile.Enabled = true;
                    }
                }
            }
        }
    }

    // API yanıtındaki her satır, bir görevin tek bir gündeki kaydıdır.
    public class HaftalikGorevSatiri
    {
        public int GorevTarihiId { get; set; }
        public int GorevId { get; set; }
        public string Baslik { get; set; } = "";
        public DateOnly Tarih { get; set; }
        public bool TamamlandiMi { get; set; }
        public int? DersId { get; set; }
        public string? DersAdi { get; set; }
        private string DersVeBaslik => $"{DersAdi ?? "Kişisel"} — {Baslik}";
        private string Durum => TamamlandiMi ? "Tamamlandı" : "Bekliyor";
        // Takvimde tarih zaten listenin başlığında yer alır.
        public string GunlukOzet => $"{Durum} — {DersVeBaslik}";
        public string Ozet => $"{Tarih.ToString("dd MMMM yyyy dddd", CultureInfo.GetCultureInfo("tr-TR"))} — {DersVeBaslik} — {Durum}";
    }
}
