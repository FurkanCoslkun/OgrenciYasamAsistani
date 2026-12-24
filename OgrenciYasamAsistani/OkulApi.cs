using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using DevExpress.XtraEditors;

namespace OgrenciYasamAsistani;

// Okul ekranlarında aynı istek ve hata yönetimini kullanırız.
internal static class OkulApi
{
    public static async Task<List<T>> Liste<T>(string adres) =>
        await ApiBaglantisi.Istemci.GetFromJsonAsync<List<T>>(adres)
            ?? throw new JsonException();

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

    private static async Task KontrolEt(HttpResponseMessage yanit)
    {
        if (yanit.IsSuccessStatusCode) return;
        if (yanit.Content.Headers.ContentType?.MediaType == "text/plain" && (int)yanit.StatusCode < 500)
            throw new HttpRequestException(await yanit.Content.ReadAsStringAsync(), null, yanit.StatusCode);
        throw new HttpRequestException(yanit.StatusCode == System.Net.HttpStatusCode.NotFound
            ? "Kayıt bulunamadı. Listeyi yenile."
            : "İşlem yapılamadı. Girdiğin bilgileri ve API'yi kontrol et.", null, yanit.StatusCode);
    }

    public static bool Onayla(Form ekran, string ad) =>
        XtraMessageBox.Show(ekran, $"“{ad}” silinsin mi?", "Silme onayı",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    public static async Task Calistir(Form ekran, Label bilgi, Func<Task> islem)
    {
        if (!ekran.Enabled || ekran.IsDisposed) return;
        ekran.Enabled = false; // Yanıt gelmeden aynı işlemin tekrar gönderilmesini önler.
        bilgi.Text = "İşlem sürüyor…";
        try
        {
            await islem();
        }
        catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
        {
            if (!ekran.IsDisposed)
                bilgi.Text = hata is HttpRequestException { StatusCode: not null }
                    ? hata.Message : "API yanıtı alınamadı. Bağlantıyı kontrol edip listeyi yenile.";
        }
        finally
        {
            if (!ekran.IsDisposed) ekran.Enabled = true;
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
