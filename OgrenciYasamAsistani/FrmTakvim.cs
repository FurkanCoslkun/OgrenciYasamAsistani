using DevExpress.Utils;
using DevExpress.XtraEditors.Calendar;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace OgrenciYasamAsistani
{
    public partial class FrmTakvim : Form
    {
        private CancellationTokenSource? yukleme;
        private CancellationTokenSource? ozetYukleme;
        private CancellationTokenSource? dersYukleme;
        private (DateTime Baslangic, DateTime Bitis)? ozetAraligi;
        private Dictionary<DateOnly, TakvimGunOzeti> gunOzetleri = new();
        private static readonly Color BekleyenRengi = Color.FromArgb(198, 79, 0);
        private static readonly Color TamamlananRengi = Color.FromArgb(20, 122, 67);

        public FrmTakvim()
        {
            InitializeComponent();
            lstSecilenGunGorevleri.DisplayMember = nameof(HaftalikGorevSatiri.GunlukOzet);
            // İşlemler sağdaki seçili satıra uygulanır. Ardından hem liste hem gün renkleri yenilenir.
            GorevDugmeleri.Bagla(lstSecilenGunGorevleri, btnGorevDurumu, btnDuzenle, btnSil,
                lblGorevDurumu, TakvimiYenileAsync);
            takvim.SetSelection(DateTime.Today);
            takvim.CustomDrawDayNumberCell += GunuRenklendir;
            // Ay okları ve pencere boyutu değişiklikleri de görünen tarih aralığını değiştirebilir.
            takvim.PaintEx += async (_, _) => await TakvimOzetiniYukleAsync();
            takvim.SelectionChanged += async (_, _) => await SecilenGunGorevleriniYukleAsync();
            takvim.DateTimeChanged += async (_, _) => await SecilenGunGorevleriniYukleAsync();
            btnYenile.Click += async (_, _) => await Task.WhenAll(TakvimiYenileAsync(), DersleriYukleAsync());
            btnGorevEkle.Click += GorevEkle_Click;
            VisibleChanged += async (_, _) =>
            {
                // Diğer ekranlarda değiştirilen görevleri takvime dönünce tekrar okur.
                if (Visible)
                    await Task.WhenAll(TakvimiYenileAsync(), DersleriYukleAsync());
                else
                    YuklemeleriDurdur();
            };
            Disposed += (_, _) => YuklemeleriDurdur();
        }

        private void YuklemeleriDurdur()
        {
            yukleme?.Cancel();
            ozetYukleme?.Cancel();
            dersYukleme?.Cancel();
        }

        private async Task DersleriYukleAsync()
        {
            dersYukleme?.Cancel();
            using var istek = new CancellationTokenSource();
            dersYukleme = istek;
            cmbDers.Enabled = false;
            lblDers.Text = "Dersler yükleniyor…";
            try
            {
                var dersler = await ApiBaglantisi.Istemci.GetFromJsonAsync<List<DersListesiSatiri>>(
                    "api/dersler", istek.Token);
                if (IsDisposed || istek.IsCancellationRequested) return;
                if (dersler is null) throw new JsonException("Ders listesi alınamadı.");

                // 0 yalnızca seçim kutusundaki Kişisel seçeneğidir. API'ye null gönderilir.
                int secim = cmbDers.EditValue is int id ? id : 0;
                dersler.Insert(0, new DersListesiSatiri { DersId = 0, DersAdi = "Kişisel" });
                cmbDers.Properties.DataSource = dersler;
                cmbDers.EditValue = dersler.Any(d => d.DersId == secim) ? secim : 0;
                lblDers.Text = "Ders (isteğe bağlı)";
            }
            catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
            {
                if (!IsDisposed && !istek.IsCancellationRequested)
                    lblDers.Text = "Dersler yüklenemedi. Yenile'ye bas.";
            }
            finally
            {
                if (dersYukleme == istek)
                {
                    dersYukleme = null;
                    if (!IsDisposed) cmbDers.Enabled = true;
                }
            }
        }

        private Task TakvimiYenileAsync()
        {
            return Task.WhenAll(SecilenGunGorevleriniYukleAsync(), TakvimOzetiniYukleAsync(yenile: true));
        }

        private async Task TakvimOzetiniYukleAsync(bool yenile = false)
        {
            if (IsDisposed || !Visible) return;

            var baslangic = takvim.GetStartDate();
            var bitis = takvim.GetEndDate();
            // Takvim tekrar çizilse bile aynı aylar için yeniden istek göndermeyiz.
            if (!yenile && ozetAraligi == (baslangic, bitis)) return;
            ozetAraligi = (baslangic, bitis);

            ozetYukleme?.Cancel();
            using var istek = new CancellationTokenSource();
            ozetYukleme = istek;
            try
            {
                // Hızlı ay geçişlerinde yalnızca son görünen ayları sorgularız.
                await Task.Delay(150, istek.Token);
                string adres = FormattableString.Invariant(
                    $"api/gorevler/takvim-ozeti?baslangic={baslangic:yyyy-MM-dd}&bitis={bitis:yyyy-MM-dd}");
                var gunler = await ApiBaglantisi.Istemci.GetFromJsonAsync<List<TakvimGunOzeti>>(adres, istek.Token);
                if (IsDisposed || istek.IsCancellationRequested) return;
                if (gunler is null) throw new JsonException("Takvim özeti alınamadı.");

                gunOzetleri = gunler.ToDictionary(gun => gun.Tarih);
                lblRenkler.Text = $"<color={ColorTranslator.ToHtml(BekleyenRengi)}>● Bekleyen</color>   " +
                    $"<color={ColorTranslator.ToHtml(TamamlananRengi)}>● Tamamlandı</color>   " +
                    "<color=#3565A5>● Seçili gün</color>";
                takvim.Invalidate(); // Yeni sayılarla günleri tekrar çizdirir.
            }
            catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
            {
                if (IsDisposed || istek.IsCancellationRequested) return;
                gunOzetleri.Clear();
                lblRenkler.Text = "Renkler yüklenemedi. Yenile'ye bas.";
                takvim.Invalidate();
            }
            finally
            {
                if (ozetYukleme == istek) ozetYukleme = null;
            }
        }

        private void GunuRenklendir(object? sender, CustomDrawDayNumberCellEventArgs e)
        {
            // Seçili günlerin mavi vurgusunu ve görevsiz günlerin görünümünü korur.
            var tarih = DateOnly.FromDateTime(e.DateTime);
            if (e.Selected || !gunOzetleri.TryGetValue(tarih, out var gun)) return;

            // DevExpress aynı stili birden çok gün için kullanabilir. Sadece bu hücrenin kopyasını değiştiririz.
            using var stil = (AppearanceObject)e.Style.Clone();
            bool tamamlandi = gun.TamamlananGorev == gun.ToplamGorev;
            stil.ForeColor = tamamlandi ? TamamlananRengi : BekleyenRengi;
            stil.BackColor = tamamlandi ? Color.FromArgb(224, 245, 232) : Color.FromArgb(255, 239, 213);
            using var kalinYazi = new Font(stil.Font, FontStyle.Bold);
            stil.Font = kalinYazi;
            e.Style = stil;
            e.DefaultDraw();
            e.Handled = true;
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
            int? dersId = cmbDers.EditValue is int id && id > 0 ? id : null;
            pnlGorev.Enabled = false;
            takvim.Enabled = false;
            lblSecimBilgisi.Text = "Görev kaydediliyor…";
            try
            {
                using var yanit = await ApiBaglantisi.Istemci.PostAsJsonAsync(
                    "api/gorevler", new { baslik, tarihler, dersId });
                if (IsDisposed) return;

                if (!yanit.IsSuccessStatusCode)
                {
                    lblSecimBilgisi.Text = $"Kayıt doğrulanamadı (HTTP {(int)yanit.StatusCode}).";
                    return;
                }

                txtGorevBasligi.Text = string.Empty;
                cmbDers.EditValue = 0;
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

            // Yeni görev birden fazla günün rengini değiştirebilir.
            await TakvimiYenileAsync();
        }
    }
}
