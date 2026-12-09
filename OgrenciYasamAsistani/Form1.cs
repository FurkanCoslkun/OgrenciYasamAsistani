using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace OgrenciYasamAsistani
{
    public partial class Form1 : Form
    {
        // Masaüstü uygulamasının API'ye istek göndermesini sağlar.
        private static readonly HttpClient api = new()
        {
            BaseAddress = new Uri("http://localhost:5246/")
        };

        public Form1()
        {
            InitializeComponent();
            Shown += Form1_Shown; // Form ilk kez göründüğünde bu metot çalışır.
        }

        private async void Form1_Shown(object? sender, EventArgs e)
        {
            try
            {
                // API'den dersleri ister ve gelen JSON'u C# listesine çevirir.
                var dersler = await api.GetFromJsonAsync<List<DersListesiSatiri>>("api/dersler");

                if (IsDisposed) return; // Yanıt gelmeden form kapatılmış olabilir.

                lstDersler.DisplayMember = nameof(DersListesiSatiri.DersAdi); // Gösterilecek alan.
                lstDersler.DataSource = dersler; // Listede gösterilecek kayıtlar.
            }
            catch (Exception hata) when (
                hata is HttpRequestException or OperationCanceledException or JsonException)
            {
                if (!IsDisposed)
                    MessageBox.Show(this, $"Dersler yüklenemedi.\n{hata.Message}");
            }
        }
    }

    // API'den gelen bir ders kaydının C# karşılığı.
    public class DersListesiSatiri
    {
        public int DersId { get; set; }
        public string DersAdi { get; set; } = "";
    }
}