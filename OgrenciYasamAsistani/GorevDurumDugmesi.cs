using DevExpress.XtraEditors;
using System.Net.Http;
using System.Net.Http.Json;

namespace OgrenciYasamAsistani
{
    // Ana Sayfa ve Haftalık Plan aynı işlemi kullanır.
    internal static class GorevDurumDugmesi
    {
        private static event Action<int>? DurumDegisti;

        public static void Bagla(ListBoxControl liste, SimpleButton dugme, Control bilgi, Func<Task> yenile)
        {
            bool kaydediliyor = false;
            liste.ValueMember = nameof(HaftalikGorevSatiri.GorevTarihiId);
            liste.SelectedIndexChanged += (_, _) => DugmeyiGuncelle();
            liste.DataSourceChanged += (_, _) => DugmeyiGuncelle();
            dugme.Click += DurumuDegistir;
            DurumDegisti += ListeyiYenile;
            liste.Disposed += (_, _) => DurumDegisti -= ListeyiYenile;
            DugmeyiGuncelle();

            void DugmeyiGuncelle()
            {
                var secili = liste.SelectedItem as HaftalikGorevSatiri;
                dugme.Enabled = !kaydediliyor && secili != null;
                dugme.Text = secili?.TamamlandiMi == true ? "Geri Al" : "Tamamla";
            }

            async void DurumuDegistir(object? sender, EventArgs e)
            {
                if (kaydediliyor || liste.SelectedItem is not HaftalikGorevSatiri gorev) return;

                // Yanıt gelene kadar ikinci bir tıklamayı engeller.
                kaydediliyor = true;
                dugme.Enabled = false;
                liste.Enabled = false;
                bilgi.Text = "Görev güncelleniyor…";
                try
                {
                    // Sadece seçilen tarihin durumunu tersine çevirir.
                    bool yeniDurum = !gorev.TamamlandiMi;
                    using var yanit = await ApiBaglantisi.Istemci.PutAsJsonAsync(
                        $"api/gorevler/tarihler/{gorev.GorevTarihiId}/durum",
                        new { tamamlandiMi = yeniDurum });
                    yanit.EnsureSuccessStatusCode();
                    DurumDegisti?.Invoke(gorev.GorevTarihiId);
                }
                catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException)
                {
                    if (!bilgi.IsDisposed)
                        bilgi.Text = "Görev güncellenemedi. Listeyi yeniden yükle.";
                }
                finally
                {
                    kaydediliyor = false;
                    if (!liste.IsDisposed)
                    {
                        liste.Enabled = true;
                        DugmeyiGuncelle();
                    }
                }
            }

            async void ListeyiYenile(int tarihId)
            {
                // İstek sürerken sayfa değişmişse o anda açık olan listeyi yeniler.
                if (!liste.Visible) return;
                await yenile();

                // Sıralama değişse bile aynı günün kaydı seçili kalsın.
                if (!liste.IsDisposed && liste.DataSource is List<HaftalikGorevSatiri> satirlar
                    && satirlar.Any(g => g.GorevTarihiId == tarihId))
                    liste.SelectedValue = tarihId;
            }
        }
    }
}
