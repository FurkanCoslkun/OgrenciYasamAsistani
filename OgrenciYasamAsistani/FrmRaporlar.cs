using DevExpress.XtraEditors;
using DevExpress.XtraPrinting.Preview;
using DevExpress.XtraReports.UI;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace OgrenciYasamAsistani;

public sealed class FrmRaporlar : Form
{
    private readonly DateEdit tarih = new() { Width = 116, DateTime = DateTime.Today };
    private readonly SimpleButton olustur = new() { Text = "Rapor oluştur", Width = 115 };
    private readonly SimpleButton pdf = new() { Text = "PDF kaydet", Width = 105, Enabled = false };
    private readonly SimpleButton yazdir = new() { Text = "Yazdır", Width = 80, Enabled = false };
    private readonly LabelControl bilgi = new() { AutoSizeMode = LabelAutoSizeMode.None, Dock = DockStyle.Top, Height = 34 };
    private readonly DocumentViewer onizleme = new() { Dock = DockStyle.Fill };
    private HaftalikPlanRaporu? rapor;
    private CancellationTokenSource? yukleme;
    private DateOnly pazartesi;

    public FrmRaporlar()
    {
        Text = "Raporlar";
        Padding = new Padding(16);
        var tur = new ComboBoxEdit { Width = 150 };
        tur.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        tur.Properties.Items.Add("Haftalık plan");
        tur.SelectedIndex = 0;
        tarih.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
        tarih.Properties.MaxValue = new DateTime(9999, 12, 26);
        var araclar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
        araclar.Controls.AddRange(new Control[] { tur, tarih, olustur, pdf, yazdir });
        Controls.Add(onizleme);
        Controls.Add(bilgi);
        Controls.Add(araclar);

        tarih.EditValueChanged += (_, _) => HaftayiGoster();
        VisibleChanged += (_, _) => HaftayiGoster();
        olustur.Click += async (_, _) => await OlusturAsync();
        pdf.Click += (_, _) => CiktiAl(true);
        yazdir.Click += (_, _) => CiktiAl(false);
        Disposed += (_, _) => { yukleme?.Cancel(); rapor?.Dispose(); };
        HaftayiGoster();
    }

    private void HaftayiGoster()
    {
        // Hafta veya sayfa değişince eski çıktının kullanılmasını önleriz.
        yukleme?.Cancel();
        onizleme.DocumentSource = null;
        rapor?.Dispose();
        rapor = null;
        pdf.Enabled = yazdir.Enabled = false;
        var gun = DateOnly.FromDateTime(tarih.DateTime);
        pazartesi = gun.AddDays(-(((int)gun.DayOfWeek + 6) % 7));
        bilgi.Text = $"{pazartesi:dd.MM.yyyy} – {pazartesi.AddDays(6):dd.MM.yyyy}    •    Haftadan bir gün seçip raporu oluştur.";
    }

    private async Task OlusturAsync()
    {
        HaftayiGoster();
        using var istek = new CancellationTokenSource();
        yukleme = istek;
        olustur.Enabled = tarih.Enabled = false;
        bilgi.Text = "Haftalık plan yükleniyor…";
        try
        {
            // Haftalık plan ekranıyla aynı oturumu ve aynı kayıtları kullanırız.
            string gun = pazartesi.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var liste = await ApiBaglantisi.Istemci.GetFromJsonAsync<List<HaftalikGorevSatiri>>(
                $"api/gorevler/haftalik?pazartesi={gun}", istek.Token);
            if (istek.IsCancellationRequested) return;
            if (liste == null) throw new JsonException();
            rapor = new HaftalikPlanRaporu(pazartesi, liste);
            rapor.CreateDocument();
            onizleme.DocumentSource = rapor;
            pdf.Enabled = yazdir.Enabled = true;
            bilgi.Text = $"{pazartesi:dd.MM.yyyy} – {pazartesi.AddDays(6):dd.MM.yyyy}    •    " +
                (liste.Count == 0 ? "Bu hafta için görev yok." : $"{liste.Count} görev tarihi listelendi.");
        }
        catch (OperationCanceledException) when (istek.IsCancellationRequested) { }
        catch (HttpRequestException hata) when (hata.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            bilgi.Text = "Oturum süresi doldu. Tekrar giriş yap.";
        }
        catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
        {
            bilgi.Text = "Haftalık plan alınamadı. API bağlantısını kontrol edip tekrar dene.";
        }
        catch (Exception hata)
        {
            bilgi.Text = "Rapor oluşturulamadı. " + hata.Message;
        }
        finally
        {
            yukleme = null;
            if (!IsDisposed) olustur.Enabled = tarih.Enabled = true;
        }
    }

    private void CiktiAl(bool pdfKaydet)
    {
        if (rapor == null) return;
        try
        {
            if (!pdfKaydet)
            {
                using var arac = new ReportPrintTool(rapor);
                arac.PrintDialog();
                return;
            }
            using var dosya = new SaveFileDialog {
                Filter = "PDF belgesi (*.pdf)|*.pdf", FileName = $"Haftalik-Plan-{pazartesi:yyyy-MM-dd}.pdf"
            };
            if (dosya.ShowDialog(this) != DialogResult.OK) return;
            rapor.ExportToPdf(dosya.FileName);
            bilgi.Text = "PDF kaydedildi. " + dosya.FileName;
        }
        catch (Exception hata)
        {
            XtraMessageBox.Show(this, hata.Message, "Çıktı alınamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
