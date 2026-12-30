using System.Net.Http;

namespace OgrenciYasamAsistani;

internal static class ApiBaglantisi
{
    private static readonly Uri Adres = new("http://localhost:5246/");
    private static HttpClient YeniIstemci(HttpMessageHandler izleyici) => new(izleyici)
    {
        BaseAddress = Adres, Timeout = TimeSpan.FromSeconds(20)
    };

    // Girişteki 401 yanlış şifredir. Oturum izleyicisi sadece yetkili istekleri görür.
    public static HttpClient Giris { get; } = YeniIstemci(new HttpClientHandler());
    public static ApiIzleyici Durum { get; private set; } = new(new HttpClientHandler());
    private static HttpClient? oturum;
    public static HttpClient Istemci => oturum ?? throw new HttpRequestException(
        "Oturum açılmadı.", null, System.Net.HttpStatusCode.Unauthorized);
    public static string? Eposta { get; private set; }

    public static void OturumAc(string eposta, string token)
    {
        // Önceki oturumdan geciken bir yanıt yeni oturumu etkileyemez.
        OturumuKapat();
        Durum = new ApiIzleyici(new HttpClientHandler());
        oturum = YeniIstemci(Durum);
        oturum.DefaultRequestHeaders.Authorization = new("Bearer", token);
        Eposta = eposta;
    }

    public static void OturumuKapat()
    {
        Eposta = null;
        oturum?.Dispose();
        oturum = null;
    }
}

internal sealed class ApiIzleyici(HttpMessageHandler baglanti) : DelegatingHandler(baglanti)
{
    private int bekleyen;
    private volatile bool oturumBitti;
    private volatile bool erisilemiyor;
    public bool Bekliyor => Volatile.Read(ref bekleyen) > 0;
    public bool OturumBitti => oturumBitti;
    public bool Erisilemiyor => erisilemiyor;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken iptal)
    {
        Interlocked.Increment(ref bekleyen);
        try
        {
            var yanit = await base.SendAsync(istek, iptal).ConfigureAwait(false);
            erisilemiyor = (int)yanit.StatusCode >= 500;
            if (yanit.StatusCode == System.Net.HttpStatusCode.Unauthorized && istek.Headers.Authorization != null)
                oturumBitti = true;
            return yanit;
        }
        catch (HttpRequestException) when (!iptal.IsCancellationRequested)
        {
            erisilemiyor = true;
            throw;
        }
        finally { Interlocked.Decrement(ref bekleyen); }
    }
}
