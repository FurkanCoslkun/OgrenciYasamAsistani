using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using DevExpress.XtraEditors;

namespace OgrenciYasamAsistani;

// Liste yükleme, kayıt işlemleri ve sunucu hataları tüm ekranlarda ortaktır.
internal static class OkulApi
{
    public static async Task<List<T>> Liste<T>(string adres, CancellationToken iptal = default) =>
        await ApiBaglantisi.Istemci.GetFromJsonAsync<List<T>>(adres, iptal) ?? throw new JsonException();

    public static Task<List<HaftalikGorevSatiri>> GunlukGorevler(DateOnly tarih, CancellationToken iptal) =>
        Liste<HaftalikGorevSatiri>(FormattableString.Invariant($"api/gorevler/gunluk?tarih={tarih:yyyy-MM-dd}"), iptal);

    public static Task<List<HaftalikGorevSatiri>> HaftalikGorevler(DateOnly pazartesi, CancellationToken iptal) =>
        Liste<HaftalikGorevSatiri>(FormattableString.Invariant($"api/gorevler/haftalik?pazartesi={pazartesi:yyyy-MM-dd}"), iptal);

    public static async Task Kaydet(string adres, int? id, object veri)
    {
        // Düzenlemede seçilen kaydın kimliğini adrese ekleriz.
        using var yanit = id.HasValue
            ? await ApiBaglantisi.Istemci.PutAsJsonAsync($"{adres}/{id}", veri)
            : await ApiBaglantisi.Istemci.PostAsJsonAsync(adres, veri);
        await KontrolEt(yanit);
    }

    public static async Task AktifYap(int donemId)
    {
        using var yanit = await ApiBaglantisi.Istemci.PutAsync($"api/donemler/{donemId}/aktif", null);
        await KontrolEt(yanit);
    }

    public static async Task Sil(string adres)
    {
        using var yanit = await ApiBaglantisi.Istemci.DeleteAsync(adres);
        await KontrolEt(yanit);
    }

    private sealed class IslemHatasi(string mesaj, System.Net.HttpStatusCode kod)
        : HttpRequestException(mesaj, null, kod);

    public static async Task KontrolEt(HttpResponseMessage yanit)
    {
        if (yanit.IsSuccessStatusCode) return;
        if ((int)yanit.StatusCode is 400 or 409 && yanit.Content.Headers.ContentType?.MediaType == "text/plain")
        {
            var mesaj = (await yanit.Content.ReadAsStringAsync()).Trim();
            if (mesaj.Length is > 0 and <= 240)
                throw new IslemHatasi(mesaj, yanit.StatusCode);
        }
        yanit.EnsureSuccessStatusCode();
    }

    public static string HataMesaji(Exception hata) => hata switch
    {
        IslemHatasi => hata.Message,
        HttpRequestException { StatusCode: System.Net.HttpStatusCode.Unauthorized } => "Oturum süren doldu. Girişten sonra tekrar dene.",
        HttpRequestException { StatusCode: System.Net.HttpStatusCode.Forbidden } => "Bu işlem için yetkin yok.",
        HttpRequestException { StatusCode: System.Net.HttpStatusCode.NotFound } => "Kayıt bulunamadı. Listeyi yenile.",
        HttpRequestException { StatusCode: System.Net.HttpStatusCode.Conflict } => "Kayıt değişmiş olabilir. Listeyi yenile.",
        HttpRequestException { StatusCode: System.Net.HttpStatusCode.BadRequest } => "Girdiğin bilgileri ve seçtiğin tarihleri kontrol et.",
        HttpRequestException { StatusCode: not null } => "Sunucu işlemi tamamlayamadı. Biraz sonra tekrar dene.",
        OperationCanceledException => "Yanıt gecikti. Tekrar denemeden önce kayıtları kontrol et.",
        JsonException => "Sunucudan eksik veya geçersiz veri geldi. Tekrar dene.",
        _ => "Sunucuya ulaşılamadı. API’yi başlatıp tekrar dene."
    };

    public static bool Onayla(Form ekran, string ad) =>
        XtraMessageBox.Show(ekran, $"“{ad}” kaydı silinsin mi?\n\nBu işlem geri alınamaz.", "Silme onayı",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    public static async Task Calistir(Form ekran, Label bilgi, Func<Task> islem)
    {
        if (!ekran.Enabled || ekran.IsDisposed) return;
        ekran.Enabled = false; // Yanıt gelmeden aynı işlemin tekrar gönderilmesini önler.
        ekran.UseWaitCursor = true;
        bilgi.ForeColor = AnaTema.Metin;
        bilgi.Text = "İşlem sürüyor…";
        try
        {
            await islem();
        }
        catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
        {
            if (!ekran.IsDisposed)
            {
                bilgi.ForeColor = Color.Firebrick;
                bilgi.Text = HataMesaji(hata);
            }
        }
        finally
        {
            if (!ekran.IsDisposed)
            {
                ekran.UseWaitCursor = false;
                ekran.Enabled = true;
            }
        }
    }
}

public record DonemSatiri(int DonemId, string DonemAdi, bool AktifMi = false)
{
    public string Ozet => AktifMi ? $"{DonemAdi}   ·   Aktif dönem" : DonemAdi;
}

public class DersListesiSatiri
{
    public int DersId { get; set; }
    public string DersAdi { get; set; } = "";
    public int? DonemId { get; set; }
    public string? DonemAdi { get; set; }
    public int? DevamsizlikLimiti { get; set; }
    public string DersVeDonem => DonemAdi == null ? DersAdi : $"{DersAdi}  ·  {DonemAdi}";
    public string Ozet => $"{DersVeDonem}   —   " +
        (DevamsizlikLimiti is int limit ? $"Limit {limit} saat" : "Limit girilmedi");
}
