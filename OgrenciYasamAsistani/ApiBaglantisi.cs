using System.Net.Http;

namespace OgrenciYasamAsistani
{
    internal static class ApiBaglantisi
    {
        // Ders ve takvim ekranları aynı API adresini ve bağlantıyı kullanır.
        public static HttpClient Istemci { get; } = new()
        {
            BaseAddress = new Uri("http://localhost:5246/")
        };
    }
}
