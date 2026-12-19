using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace OgrenciYasamAsistani
{
    public partial class FrmTakvim : Form
    {
        private CancellationTokenSource? yukleme;

        public FrmTakvim()
        {
            InitializeComponent();
            lstSecilenGunGorevleri.DisplayMember = nameof(HaftalikGorevSatiri.GunlukOzet);
            takvim.SetSelection(DateTime.Today);
            takvim.SelectionChanged += async (_, _) => await SecilenGunGorevleriniYukleAsync();
            takvim.DateTimeChanged += async (_, _) => await SecilenGunGorevleriniYukleAsync();
            btnYenile.Click += async (_, _) => await SecilenGunGorevleriniYukleAsync();
            btnGorevEkle.Click += GorevEkle_Click;
            VisibleChanged += async (_, _) =>
            {
                // Diğer ekranlarda değiştirilen görevleri takvime dönünce tekrar okur.
                if (Visible)
                    await SecilenGunGorevleriniYukleAsync();
                else
                    yukleme?.Cancel();
            };
            Disposed += (_, _) => yukleme?.Cancel();
        }

        private SortedSet<DateOnly> SeciliTarihleriAl()
        {
            var tarihler = new SortedSet<DateOnly>();
            foreach (var aralik in takvim.SelectedRanges)
            {
                // DevExpress'te bitiş günü aralığa dahil değildir.
                for (var gun = aralik.StartDate.Date; gun < aralik.EndDate; gun = gun.AddDays(1))
                    tarihler.Add(DateOnly.FromDateTime(gun));
            }
            return tarihler;
        }

        private async Task SecilenGunGorevleriniYukleAsync()
        {
            if (IsDisposed || !Visible) return;

            // Hızlı tarih değişikliklerinde önceki isteğin sonucunu göstermeyiz.
            yukleme?.Cancel();
            using var istek = new CancellationTokenSource();
            yukleme = istek;
            lstSecilenGunGorevleri.DataSource = null;
            lblGorevDurumu.Text = "Görevler yükleniyor…";
            btnYenile.Enabled = false;

            try
            {
                // Aynı tıklamanın seçim ve tarih olaylarını tek bir API isteğinde birleştirir.
                await Task.Delay(120, istek.Token);
                var tarihler = SeciliTarihleriAl();
                lblGorevBasligi.Text = $"Görev başlığı · {tarihler.Count} gün seçili";
                if (tarihler.Count == 0)
                {
                    lblSecilenTarih.Text = "Günün görevleri";
                    lblGorevDurumu.Text = "Görevleri görmek için bir gün seç.";
                    return;
                }

                // Çoklu seçimde liste tek günü gösterir. Görev eklerken tüm seçim korunur.
                var tarih = DateOnly.FromDateTime(takvim.DateTime);
                if (!tarihler.Contains(tarih)) tarih = tarihler.Min;
                lblSecilenTarih.Text = tarih.ToString("d MMMM yyyy dddd", CultureInfo.GetCultureInfo("tr-TR"));

                string gun = tarih.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                var gorevler = await ApiBaglantisi.Istemci.GetFromJsonAsync<List<HaftalikGorevSatiri>>(
                    $"api/gorevler/gunluk?tarih={gun}", istek.Token);

                if (IsDisposed || istek.IsCancellationRequested) return;
                if (gorevler is null) throw new JsonException("Görev listesi alınamadı.");

                lstSecilenGunGorevleri.DataSource = gorevler;
                lblGorevDurumu.Text = gorevler.Count == 0
                    ? "Bu gün için görev yok."
                    : $"{gorevler.Count} görevden {gorevler.Count(g => g.TamamlandiMi)} tanesi tamamlandı.";
            }
            catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
            {
                if (!IsDisposed && !istek.IsCancellationRequested)
                    lblGorevDurumu.Text = "Görevler yüklenemedi. API'yi kontrol edip Yenile'ye bas.";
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

        private async void GorevEkle_Click(object? sender, EventArgs e)
        {
            string baslik = txtGorevBasligi.Text.Trim();
            if (baslik.Length == 0 || baslik.Length > 150)
            {
                lblSecimBilgisi.Text = "Görev başlığı 1 ile 150 karakter arasında olmalı.";
                txtGorevBasligi.Focus();
                return;
            }

            var tarihler = SeciliTarihleriAl();
            if (tarihler.Count == 0)
            {
                lblSecimBilgisi.Text = "Takvimden en az bir gün seç.";
                takvim.Focus();
                return;
            }

            // İstek bitene kadar seçimi ve ikinci bir tıklamayı engeller.
            pnlGorev.Enabled = false;
            takvim.Enabled = false;
            lblSecimBilgisi.Text = "Görev kaydediliyor…";
            try
            {
                using var yanit = await ApiBaglantisi.Istemci.PostAsJsonAsync(
                    "api/gorevler", new { baslik, tarihler });
                if (IsDisposed) return;

                if (!yanit.IsSuccessStatusCode)
                {
                    lblSecimBilgisi.Text = $"Kayıt doğrulanamadı (HTTP {(int)yanit.StatusCode}).";
                    return;
                }

                txtGorevBasligi.Text = string.Empty;
                lblSecimBilgisi.Text = $"Görev {tarihler.Count} gün için kaydedildi.";
            }
            catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException)
            {
                if (!IsDisposed)
                    lblSecimBilgisi.Text = "Kayıt doğrulanamadı. API bağlantısını kontrol et.";
                return;
            }
            finally
            {
                if (!IsDisposed)
                {
                    takvim.Enabled = true;
                    pnlGorev.Enabled = true;
                    txtGorevBasligi.Focus();
                }
            }

            // Kayıt başarılıysa açık günün listesini API'den tekrar alır.
            await SecilenGunGorevleriniYukleAsync();
        }
    }
}
