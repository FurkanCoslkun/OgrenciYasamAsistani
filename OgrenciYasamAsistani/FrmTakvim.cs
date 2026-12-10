using System.Net.Http;
using System.Net.Http.Json;

namespace OgrenciYasamAsistani
{
    public partial class FrmTakvim : Form
    {
        public FrmTakvim()
        {
            InitializeComponent();
            btnGorevEkle.Click += GorevEkle_Click;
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
        }
    }
}
