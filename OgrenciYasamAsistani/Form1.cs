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
            btnDersEkle.Enabled = false;
            Shown += Form1_Shown; // Form ilk kez göründüğünde bu metot çalışır.
            btnDersEkle.Click += DersEkle_Click;
            btnTakvim.Click += TakvimAc_Click;
        }

        private void TakvimAc_Click(object? sender, EventArgs e)
        {
            using var takvimFormu = new FrmTakvim();
            takvimFormu.ShowDialog(this); // Takvim kapanınca kullanıcı ders ekranına döner.
        }

        private async void Form1_Shown(object? sender, EventArgs e)
        {
            await DersleriYukleAsync("Dersler yüklenemedi.");
            if (!IsDisposed)
                btnDersEkle.Enabled = true;
        }

        private async Task DersleriYukleAsync(string hataMesaji)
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
                    MessageBox.Show(this, $"{hataMesaji}\n{hata.Message}");
            }
        }

        private async void DersEkle_Click(object? sender, EventArgs e)
        {
            string dersAdi = txtDersAdi.Text.Trim();
            if (dersAdi.Length == 0 || dersAdi.Length > 100)
            {
                MessageBox.Show(this, "Ders adı 1 ile 100 karakter arasında olmalı.");
                txtDersAdi.Focus();
                return;
            }

            // İstek sürerken aynı dersin art arda gönderilmesini önler.
            btnDersEkle.Enabled = false;
            txtDersAdi.Enabled = false;
            try
            {
                using var yanit = await api.PostAsJsonAsync("api/dersler", new { dersAdi });
                yanit.EnsureSuccessStatusCode();

                if (IsDisposed) return;
                txtDersAdi.Text = string.Empty;
                // Kaydedilen ders de dahil olmak üzere listeyi API'den yeniden okur.
                await DersleriYukleAsync("Ders kaydedildi ancak liste yenilenemedi.");
            }
            catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException)
            {
                if (!IsDisposed)
                    MessageBox.Show(this, $"Ders kaydı doğrulanamadı.\n{hata.Message}");
            }
            finally
            {
                if (!IsDisposed)
                {
                    txtDersAdi.Enabled = true;
                    btnDersEkle.Enabled = true;
                    txtDersAdi.Focus();
                }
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
